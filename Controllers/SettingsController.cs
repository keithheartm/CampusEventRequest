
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
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public SettingsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ==========================================
        // GENERAL SETTINGS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var settings = await _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.SystemSettingId == 1);

            if (settings == null)
                return NotFound();

            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            SystemSetting model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var settings = await _context.SystemSettings
                .FirstOrDefaultAsync(s =>
                    s.SystemSettingId == 1);

            if (settings == null)
                return NotFound();

            settings.InstitutionName =
                model.InstitutionName.Trim();

            settings.OfficeName =
                model.OfficeName.Trim();

            settings.SystemName =
                model.SystemName.Trim();

            settings.AcceptEventRequests =
                model.AcceptEventRequests;

            settings.SubmissionNotice =
                model.SubmissionNotice?.Trim();

            settings.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "System settings updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // ADMINISTRATOR PROFILE
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            return View(new AdministratorProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? ""
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(
            AdministratorProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            model.Email = user.Email ?? "";

            ModelState.Remove(nameof(model.Email));

            if (!ModelState.IsValid)
                return View(model);

            user.FirstName = model.FirstName.Trim();

            user.LastName = model.LastName.Trim();

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] =
                "Administrator profile updated successfully.";

            return RedirectToAction(nameof(Profile));
        }

        // ==========================================
        // CHANGE PASSWORD
        // ==========================================

        [HttpGet]
        public IActionResult Security()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Security(
            ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] =
                "Your password has been changed successfully.";

            return RedirectToAction(nameof(Security));
        }
    }
}
