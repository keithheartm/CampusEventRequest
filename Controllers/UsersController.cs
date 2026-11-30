
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using CampusEventRequest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = RoleNames.Administrator)]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        private static readonly string[] AllowedRoles =
        {
            RoleNames.Student,
            RoleNames.SAOPersonnel,
            RoleNames.Administrator
        };

        public UsersController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // READ: Display registered users.
        public async Task<IActionResult> Index(string? search)
        {
            var query = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u =>
                    u.FirstName.Contains(search) ||
                    u.LastName.Contains(search) ||
                    u.Email!.Contains(search));
            }

            var users = await query
                .OrderBy(u => u.FirstName)
                .ToListAsync();

            var model = new List<UserManagementViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new UserManagementViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email ?? "",
                    Role = roles.FirstOrDefault() ?? "Unassigned"
                });
            }

            ViewBag.Search = search;

            return View(model);
        }

        // CREATE: Display add user form.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserManagementViewModel());
        }

        // CREATE: Save new user.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            UserManagementViewModel model)
        {
            ValidateRole(model.Role);

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(
                    nameof(model.Password),
                    "Password is required."
                );
            }

            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                UserName = model.Email.Trim(),
                EmailConfirmed = true
            };

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var result = await _userManager.CreateAsync(
                user, model.Password!);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user, model.Role);

            if (!roleResult.Succeeded)
            {
                AddErrors(roleResult);
                return View(model);
            }

            await transaction.CommitAsync();

            TempData["Success"] = "User created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // UPDATE: Display edit user form.
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // Protect administrator accounts.
            if (await _userManager.IsInRoleAsync(
                user, RoleNames.Administrator))
            {
                return Forbid();
            }

            var roles = await _userManager.GetRolesAsync(user);

            return View(new UserManagementViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? "",
                Role = roles.FirstOrDefault() ?? RoleNames.Student
            });
        }

        // UPDATE: Save user changes.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id, UserManagementViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (await _userManager.IsInRoleAsync(
                user, RoleNames.Administrator))
            {
                return Forbid();
            }

            ValidateRole(model.Role);

            if (!ModelState.IsValid)
                return View(model);

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.Email = model.Email.Trim();
            user.UserName = model.Email.Trim();

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            var rolesToRemove = currentRoles
                .Where(r => r != model.Role)
                .ToArray();

            if (rolesToRemove.Length > 0)
            {
                var removeResult =
                    await _userManager.RemoveFromRolesAsync(
                        user, rolesToRemove);

                if (!removeResult.Succeeded)
                {
                    AddErrors(removeResult);
                    return View(model);
                }
            }

            if (!currentRoles.Contains(model.Role))
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user, model.Role);

                if (!roleResult.Succeeded)
                {
                    AddErrors(roleResult);
                    return View(model);
                }
            }

            // Reset password only when a new password is entered.
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var token = await _userManager
                    .GeneratePasswordResetTokenAsync(user);

                var passwordResult =
                    await _userManager.ResetPasswordAsync(
                        user, token, model.Password);

                if (!passwordResult.Succeeded)
                {
                    AddErrors(passwordResult);
                    return View(model);
                }
            }

            var stampResult =
                await _userManager.UpdateSecurityStampAsync(user);

            if (!stampResult.Succeeded)
            {
                AddErrors(stampResult);
                return View(model);
            }

            await transaction.CommitAsync();

            TempData["Success"] = "User updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // DELETE: Remove eligible users.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (await _userManager.IsInRoleAsync(
                user, RoleNames.Administrator))
            {
                TempData["Error"] =
                    "Administrator accounts cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            var hasRequests = await _context.EventRequests
                .AnyAsync(r => r.UserId == id);

            if (hasRequests)
            {
                TempData["Error"] =
                    "This user has existing event requests and cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    TempData["Success"] =
                        "User deleted successfully.";
                }
                else
                {
                    TempData["Error"] = string.Join(
                        "; ",
                        result.Errors.Select(e => e.Description));
                }
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "This account is linked to existing records and cannot be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private void ValidateRole(string role)
        {
            if (!AllowedRoles.Contains(role))
            {
                ModelState.AddModelError(
                    "Role", "Please select a valid role.");
            }
            else if (role == RoleNames.Administrator)
            {
                ModelState.AddModelError(
                    "Role",
                    "Only the initial setup can create administrator accounts.");
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty, error.Description);
            }
        }
    }
}
