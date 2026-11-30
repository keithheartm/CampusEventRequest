
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = "Administrator,SAOPersonnel,Student")]
    public class DocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DocumentsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var query = _context.SupportingDocuments
                .AsNoTracking()
                .AsQueryable();

            // Students can only download their own documents.
            if (!User.IsInRole(RoleNames.Administrator) &&
                !User.IsInRole(RoleNames.SAOPersonnel))
            {
                query = query.Where(d =>
                    d.EventRequest!.UserId == userId);
            }

            var document = await query
                .FirstOrDefaultAsync(d =>
                    d.SupportingDocumentId == id);

            if (document == null)
                return NotFound();

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Cache-Control"] = "no-store";

            return File(
                document.FileContent,
                "application/pdf",
                document.OriginalFileName
            );
        }
    }
}
