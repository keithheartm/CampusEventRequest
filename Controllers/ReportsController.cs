
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = "Administrator,SAOPersonnel")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<EventRequest> GetReportQuery(
            string? status,
            DateTime? from,
            DateTime? to)
        {
            var query = _context.EventRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status) &&
                status != "All")
            {
                query = query.Where(r => r.Status == status);
            }

            if (from.HasValue)
            {
                query = query.Where(
                    r => r.SubmittedAt >= from.Value.Date);
            }

            if (to.HasValue)
            {
                query = query.Where(
                    r => r.SubmittedAt.Date <= to.Value.Date);
            }

            return query.OrderByDescending(r => r.SubmittedAt);
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? status,
            DateTime? from,
            DateTime? to)
        {
            if (!ModelState.IsValid ||
                (from.HasValue && to.HasValue &&
                 from.Value.Date > to.Value.Date))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please enter a valid date range.");

                return View(new List<EventRequest>());
            }

            ViewBag.Status = status ?? "All";
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");

            var requests = await GetReportQuery(status, from, to)
                .ToListAsync();

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Export(
            string? status,
            DateTime? from,
            DateTime? to)
        {
            if (!ModelState.IsValid ||
                (from.HasValue && to.HasValue &&
                 from.Value.Date > to.Value.Date))
            {
                return BadRequest("Invalid date range.");
            }

            var requests = await GetReportQuery(status, from, to)
                .ToListAsync();

            var csv = new StringBuilder();

            csv.AppendLine(
                "Request ID,Event Title,Applicant,Category," +
                "Venue,Event Date,Submission Date,Status,Remarks");

            foreach (var request in requests)
            {
                var applicant = request.User != null
                    ? request.User.FirstName + " " +
                      request.User.LastName
                    : "Unknown";

                csv.AppendLine(string.Join(",", new[]
                {
                    Csv(request.EventRequestId.ToString()),
                    Csv(request.EventTitle),
                    Csv(applicant),
                    Csv(request.EventCategory?.CategoryName),
                    Csv(request.Venue?.VenueName),
                    Csv(request.EventStart.ToString("yyyy-MM-dd")),
                    Csv(request.SubmittedAt.ToString("yyyy-MM-dd")),
                    Csv(request.Status),
                    Csv(request.AdminRemarks)
                }));
            }

            var encoding = new UTF8Encoding(true);

            var bytes = encoding.GetPreamble()
                .Concat(encoding.GetBytes(csv.ToString()))
                .ToArray();

            return File(
                bytes,
                "text/csv; charset=utf-8",
                $"CampusEventReport-{DateTime.Now:yyyyMMdd}.csv"
            );
        }

        private static string Csv(string? value)
        {
            value ??= "";

            // Protect spreadsheets from formula injection.
            var trimmed = value.TrimStart();

            if (trimmed.Length > 0 &&
                "=+-@".Contains(trimmed[0]))
            {
                value = "'" + value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
