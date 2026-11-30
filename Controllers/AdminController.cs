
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
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Retrieve request statistics
            var dashboard = new AdminDashboardViewModel
            {
                TotalRequests = await _context.EventRequests.CountAsync(),

                PendingRequests = await _context.EventRequests
                    .CountAsync(r => r.Status == "Pending"),

                ApprovedRequests = await _context.EventRequests
                    .CountAsync(r => r.Status == "Approved"),

                RejectedRequests = await _context.EventRequests
                    .CountAsync(r => r.Status == "Rejected")
            };

            // Count registered student accounts
            var students = await _userManager
                .GetUsersInRoleAsync("Student");

            dashboard.TotalStudents = students.Count;

            // Retrieve the five most recent event requests
            dashboard.RecentRequests = await _context.EventRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .OrderByDescending(r => r.SubmittedAt)
                .Take(5)
                .Select(r => new RecentEventRequestViewModel
                {
                    EventRequestId = r.EventRequestId,
                    EventTitle = r.EventTitle,

                    StudentName = r.User != null
                        ? r.User.FirstName + " " + r.User.LastName
                        : "Unknown Student",

                    CategoryName = r.EventCategory != null
                        ? r.EventCategory.CategoryName
                        : "Uncategorized",

                    VenueName = r.Venue != null
                        ? r.Venue.VenueName
                        : "Unassigned",

                    Status = r.Status,
                    SubmittedAt = r.SubmittedAt
                })
                .ToListAsync();

            return View(dashboard);
        }
    }
}
