
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using CampusEventRequest.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = "Administrator,SAOPersonnel")]
    public class EventRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        private readonly NotificationService _notificationService;

        private readonly ILogger<EventRequestsController> _logger;

        public EventRequestsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            NotificationService notificationService,
            ILogger<EventRequestsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _notificationService = notificationService;
            _logger = logger;
        }

        // ==========================================
        // VIEW ALL EVENT REQUESTS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            string? statusFilter)
        {
            var query = _context.EventRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .AsQueryable();

            // Search event title, organization or applicant.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(r =>
                    r.EventTitle.Contains(searchTerm) ||
                    r.OrganizationName.Contains(searchTerm) ||
                    (r.User != null &&
                    (r.User.FirstName + " " + r.User.LastName)
                        .Contains(searchTerm)));
            }

            // Filter event requests by status.
            if (statusFilter == "Pending" ||
                statusFilter == "Approved" ||
                statusFilter == "Rejected")
            {
                query = query.Where(r =>
                    r.Status == statusFilter);
            }
            else
            {
                statusFilter = "All";
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.StatusFilter = statusFilter;

            var requests = await query
                .OrderByDescending(r => r.SubmittedAt)
                .ThenByDescending(r => r.EventRequestId)
                .ToListAsync();

            return View(requests);
        }

        // ==========================================
        // VIEW EVENT REQUEST DETAILS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var request = await _context.EventRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .Include(r => r.SupportingDocuments)
                .Include(r => r.RequestStatusHistories)
                    .ThenInclude(h => h.ChangedByUser)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r =>
                    r.EventRequestId == id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        // ==========================================
        // APPROVE OR REJECT EVENT REQUEST
        // ==========================================

        [HttpPost]
        [Authorize(Roles = "SAOPersonnel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            string status,
            string? remarks)
        {
            // Validate the requested decision.
            if (status != "Approved" &&
                status != "Rejected")
            {
                TempData["Error"] =
                    "Please select a valid decision.";

                return RedirectToAction(
                    nameof(Details), new { id });
            }

            remarks = remarks?.Trim();

            // Rejection requires an explanation.
            if (status == "Rejected" &&
                string.IsNullOrWhiteSpace(remarks))
            {
                TempData["Error"] =
                    "Please provide a reason for rejecting the request.";

                return RedirectToAction(
                    nameof(Details), new { id });
            }

            if (remarks != null && remarks.Length > 1000)
            {
                TempData["Error"] =
                    "Remarks cannot exceed 1,000 characters.";

                return RedirectToAction(
                    nameof(Details), new { id });
            }

            // Retrieve the currently logged-in SAO officer.
            var reviewer = await _userManager
                .GetUserAsync(User);

            if (reviewer == null)
            {
                return Unauthorized();
            }

            try
            {
                // Save all related changes in one transaction.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var request = await _context.EventRequests
                    .Include(r => r.Venue)
                    .Include(r => r.EventCategory)
                    .FirstOrDefaultAsync(r =>
                        r.EventRequestId == id);

                if (request == null)
                {
                    return NotFound();
                }

                // Prevent repeated decisions.
                if (request.Status != "Pending")
                {
                    TempData["Error"] =
                        "This event request has already been reviewed.";

                    return RedirectToAction(
                        nameof(Details), new { id });
                }

                // ==========================================
                // APPROVAL VALIDATION
                // ==========================================

                if (status == "Approved")
                {
                    // Check supporting documents.
                    var hasDocuments =
                        await _context.SupportingDocuments
                            .AnyAsync(d =>
                                d.EventRequestId == id);

                    if (!hasDocuments)
                    {
                        TempData["Error"] =
                            "This request has no supporting documents.";

                        return RedirectToAction(
                            nameof(Details), new { id });
                    }

                    // Check applicant information.
                    if (string.IsNullOrWhiteSpace(
                            request.OrganizationName) ||
                        string.IsNullOrWhiteSpace(
                            request.ContactNumber))
                    {
                        TempData["Error"] =
                            "The applicant information is incomplete.";

                        return RedirectToAction(
                            nameof(Details), new { id });
                    }

                    // Check event schedule.
                    if (request.EventStart <= DateTime.Now ||
                        request.EventEnd <= request.EventStart)
                    {
                        TempData["Error"] =
                            "The proposed event schedule is no longer valid.";

                        return RedirectToAction(
                            nameof(Details), new { id });
                    }

                    // Check event category.
                    if (request.EventCategory == null ||
                        !request.EventCategory.IsActive)
                    {
                        TempData["Error"] =
                            "The selected event category is inactive.";

                        return RedirectToAction(
                            nameof(Details), new { id });
                    }

                    // Check venue availability.
                    if (request.Venue == null ||
                        !request.Venue.IsAvailable)
                    {
                        TempData["Error"] =
                            "The selected venue is unavailable.";

                        return RedirectToAction(
                            nameof(Details), new { id });
                    }

                    // Check venue capacity.
                    if (request.ExpectedAttendees <= 0 ||
                        request.ExpectedAttendees >
                        request.Venue.Capacity)
                    {
                        TempData["Error"] =
                            "The expected number of attendees is invalid " +
                            "or exceeds the venue capacity.";

                        return RedirectToAction(
                            nameof(Details), new { id });
                    }

                    // Prevent conflicting approved events.
                    var hasConflict =
                        await _context.EventRequests
                            .AnyAsync(r =>
                                r.EventRequestId != id &&
                                r.VenueId == request.VenueId &&
                                r.Status == "Approved" &&
                                r.EventStart < request.EventEnd &&
                                r.EventEnd > request.EventStart);

                    if (hasConflict)
                    {
                        TempData["Error"] =
                            "The venue already has an approved event " +
                            "during the proposed schedule.";

                        return RedirectToAction(
                            nameof(Details), new { id });
                    }
                }

                // ==========================================
                // UPDATE EVENT REQUEST
                // ==========================================

                var previousStatus = request.Status;
                var changedAt = DateTime.Now;

                if (string.IsNullOrWhiteSpace(remarks))
                {
                    remarks =
                        "Your event request has been approved " +
                        "by the Student Affairs Office.";
                }

                request.Status = status;
                request.AdminRemarks = remarks;
                request.UpdatedAt = changedAt;

                // ==========================================
                // RECORD REQUEST STATUS HISTORY
                // ==========================================

                var history = new RequestStatusHistory
                {
                    EventRequestId = request.EventRequestId,

                    PreviousStatus = previousStatus,

                    NewStatus = status,

                    Remarks = remarks,

                    ChangedByUserId = reviewer.Id,

                    ChangedAt = changedAt
                };

                _context.RequestStatusHistories.Add(history);

                // ==========================================
                // SEND STUDENT NOTIFICATION
                // ==========================================

                string notificationTitle;
                string notificationMessage;

                if (status == "Approved")
                {
                    notificationTitle =
                        "Event Request Approved";

                    notificationMessage =
                        $"Good day! Your event request " +
                        $"\"{request.EventTitle}\" has been approved " +
                        $"by the Student Affairs Office. " +
                        $"Please view your request details " +
                        $"for additional information.";
                }
                else
                {
                    notificationTitle =
                        "Event Request Rejected";

                    notificationMessage =
                        $"Your event request " +
                        $"\"{request.EventTitle}\" has been rejected " +
                        $"by the Student Affairs Office. " +
                        $"Please view your request details " +
                        $"for the reason and feedback.";
                }

                _notificationService.NotifyUser(
                    request.UserId,
                    request.EventRequestId,
                    notificationTitle,
                    notificationMessage,
                    status
                );

                // ==========================================
                // SAVE ALL DATABASE CHANGES
                // ==========================================

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                _logger.LogInformation(
                    "Event request {RequestId} changed from " +
                    "{PreviousStatus} to {NewStatus} by {ReviewerId}. " +
                    "Student notification saved.",
                    request.EventRequestId,
                    previousStatus,
                    status,
                    reviewer.Id
                );

                TempData["Success"] =
                    $"Event request successfully " +
                    $"{status.ToLowerInvariant()}. " +
                    "The student has been notified.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error while updating event request {RequestId}.",
                    id
                );

                TempData["Error"] =
                    "Unable to save the event decision. " +
                    "Please try again.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }
            catch (System.Data.Common.DbException ex)
            {
                _logger.LogError(
                    ex,
                    "Database transaction error for event request {RequestId}.",
                    id
                );

                TempData["Error"] =
                    "A database error occurred. " +
                    "Please refresh the request and try again.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }
        }
    }
}
