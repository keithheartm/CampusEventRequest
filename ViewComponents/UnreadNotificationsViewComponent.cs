
using CampusEventRequest.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusEventRequest.ViewComponents
{
    [ViewComponent(Name = "UnreadNotifications")]
    public class UnreadNotificationsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public UnreadNotificationsViewComponent(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return View("Default", 0);
            }

            var count = await _context.Notifications
                .AsNoTracking()
                .CountAsync(n =>
                    n.UserId == userId &&
                    !n.IsRead);

            return View("Default", count);
        }
    }
}
