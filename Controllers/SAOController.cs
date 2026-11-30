
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = RoleNames.SAOPersonnel)]
    public class SAOController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SAOController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var requests = await _context.EventRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .OrderByDescending(r => r.SubmittedAt)
                .ToListAsync();

            return View(requests);
        }
    }
}
