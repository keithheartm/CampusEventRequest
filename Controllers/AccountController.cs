
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusEventRequest.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        // Display login page
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole(RoleNames.Administrator))
                    return RedirectToAction("Dashboard", "Admin");

                if (User.IsInRole(RoleNames.SAOPersonnel))
                    return RedirectToAction("Dashboard", "SAO");

                if (User.IsInRole(RoleNames.Student))
                    return RedirectToAction("Dashboard", "Student");

                return RedirectToAction("AccessDenied");
            }

            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        // Process login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email address or password."
                );

                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(
                    user, RoleNames.Administrator))
                {
                    return RedirectToAction("Dashboard", "Admin");
                }

                if (await _userManager.IsInRoleAsync(
                    user, RoleNames.SAOPersonnel))
                {
                    return RedirectToAction("Dashboard", "SAO");
                }

                if (await _userManager.IsInRoleAsync(
                    user, RoleNames.Student))
                {
                    return RedirectToAction("Dashboard", "Student");
                }

                await _signInManager.SignOutAsync();

                return RedirectToAction("AccessDenied");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Your account is temporarily locked. Please try again later."
                );
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email address or password."
                );
            }

            return View(model);
        }

        // Log out
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }

        // Access denied page
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
