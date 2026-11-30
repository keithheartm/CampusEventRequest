
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = "Student,SAOPersonnel")]
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string CurrentUserId =>
            _userManager.GetUserId(User)!;

        private IQueryable<Notification> OwnNotifications()
        {
            var userId = CurrentUserId;

            return _context.Notifications
                .Where(n => n.UserId == userId);
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string filter = "All")
        {
            var query = OwnNotifications()
                .AsNoTracking();

            ViewBag.UnreadCount = await query
                .CountAsync(n => !n.IsRead);

            if (filter == "Unread")
            {
                query = query.Where(n => !n.IsRead);
            }
            else if (filter == "Read")
            {
                query = query.Where(n => n.IsRead);
            }
            else
            {
                filter = "All";
            }

            ViewBag.Filter = filter;

            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .ThenByDescending(n => n.NotificationId)
                .ToListAsync();

            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notification = await OwnNotifications()
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == id);

            if (notification == null)
                return NotFound();

            notification.IsRead = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var notifications = await OwnNotifications()
                .Where(n => !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "All notifications marked as read.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Open(int id)
        {
            var notification = await OwnNotifications()
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == id);

            if (notification == null)
                return NotFound();

            notification.IsRead = true;

            await _context.SaveChangesAsync();

            if (User.IsInRole("SAOPersonnel"))
            {
                return RedirectToAction(
                    "Details",
                    "EventRequests",
                    new { id = notification.EventRequestId });
            }

            return RedirectToAction(
                "Details",
                "Student",
                new { id = notification.EventRequestId });
        }
    }
}
