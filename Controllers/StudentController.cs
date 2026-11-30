using CampusEventRequest.Data;
using CampusEventRequest.Models;
using CampusEventRequest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using CampusEventRequest.Services;


namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = RoleNames.Student)]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly NotificationService _notificationService;

        public StudentController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            NotificationService notificationService)
        {
            _context = context;
            _userManager = userManager;
            _notificationService = notificationService;
        }

        private string CurrentUserId =>
            _userManager.GetUserId(User)!;

        // Access only the current student's requests.
        private IQueryable<EventRequest> OwnRequests()
        {
            var userId = CurrentUserId;

            return _context.EventRequests
                .Where(r => r.UserId == userId);
        }

        // ==========================================
        // STUDENT DASHBOARD
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var requests = await OwnRequests()
                .AsNoTracking()
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .OrderByDescending(r => r.SubmittedAt)
                .ToListAsync();

            return View(requests);
        }

        // ==========================================
        // READ: PERSONAL EVENT REQUESTS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> MyRequests(
            string? search,
            string? status)
        {
            var query = OwnRequests()
                .AsNoTracking()
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(r =>
                    r.EventTitle.Contains(search) ||
                    r.OrganizationName.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status) &&
                status != "All")
            {
                query = query.Where(r =>
                    r.Status == status);
            }

            ViewBag.Search = search;
            ViewBag.Status = status ?? "All";

            var requests = await query
                .OrderByDescending(r => r.SubmittedAt)
                .ToListAsync();

            return View(requests);
        }

        // ==========================================
        // CREATE: DISPLAY REQUEST FORM
        // ==========================================


            [HttpGet]
            public async Task<IActionResult> Create()
            {
                var settings = await _context.SystemSettings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s =>
                        s.SystemSettingId == 1);

                if (settings == null ||
                    !settings.AcceptEventRequests)
                {
                    TempData["Error"] =
                        settings?.SubmissionNotice ??
                        "Event submissions are temporarily unavailable.";

                    return RedirectToAction(nameof(MyRequests));
                }

                await LoadDropdowns();

                return View(new StudentRequestViewModel());
            }


        // ==========================================
        // CREATE: SAVE EVENT REQUEST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(20 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            StudentRequestViewModel model)
        {


        var settings = await _context.SystemSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s =>
                s.SystemSettingId == 1);

        if (settings == null ||
            !settings.AcceptEventRequests)
        {
            TempData["Error"] =
                settings?.SubmissionNotice ??
                "Event submissions are temporarily unavailable.";

            return RedirectToAction(nameof(MyRequests));
        }

            await ValidateRequest(model);

            var documents = await PrepareDocuments(
                model.Documents,
                required: true);

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();

                return View(model);
            }

            var request = new EventRequest
            {
                EventTitle = model.EventTitle.Trim(),

                Description = model.Description.Trim(),

                OrganizationName =
                    model.OrganizationName.Trim(),

                ContactNumber =
                    model.ContactNumber.Trim(),

                EventCategoryId = model.EventCategoryId,

                VenueId = model.VenueId,

                EventStart = model.EventStart,

                EventEnd = model.EventEnd,

                ExpectedAttendees =
                    model.ExpectedAttendees,

                SpecialRequirements =
                    model.SpecialRequirements?.Trim(),

                UserId = CurrentUserId,

                Status = "Pending",

                SubmittedAt = DateTime.Now,

                SupportingDocuments = documents
            };

            // Save the new event request.
            _context.EventRequests.Add(request);

            // Record initial request history.
            _context.RequestStatusHistories.Add(
                new RequestStatusHistory
                {
                    EventRequest = request,
                    PreviousStatus = "Not Submitted",
                    NewStatus = "Pending",
                    ChangedByUserId = CurrentUserId,
                    Remarks = "Initial request submission.",
                    ChangedAt = DateTime.Now
                });

            // Notify SAO Personnel.
            await _notificationService.NotifySAOAsync(
                request,
                "New Event Request",
                $"{request.OrganizationName} submitted a new " +
                $"event request: {request.EventTitle}.",
                "Pending"
            );

            // Save the request, documents, history and notifications.
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Your event request has been submitted successfully.";

            return RedirectToAction(nameof(MyRequests));

        }

        // ==========================================
        // READ: REQUEST DETAILS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var request = await OwnRequests()
                .AsNoTracking()
                .Include(r => r.EventCategory)
                .Include(r => r.Venue)
                .Include(r => r.RequestStatusHistories)
                .Include(r => r.SupportingDocuments)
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
        // UPDATE: DISPLAY EDIT FORM
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var request = await OwnRequests()
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.EventRequestId == id);

            if (request == null)
            {
                return NotFound();
            }

            // Only pending requests can be edited.
            if (request.Status != "Pending")
            {
                return Forbid();
            }

            await LoadDropdowns();

            return View(new StudentRequestViewModel
            {
                EventRequestId = request.EventRequestId,

                EventTitle = request.EventTitle,

                Description = request.Description,

                OrganizationName =
                    request.OrganizationName,

                ContactNumber =
                    request.ContactNumber,

                EventCategoryId =
                    request.EventCategoryId,

                VenueId = request.VenueId,

                EventStart = request.EventStart,

                EventEnd = request.EventEnd,

                ExpectedAttendees =
                    request.ExpectedAttendees,

                SpecialRequirements =
                    request.SpecialRequirements
            });
        }

        // ==========================================
        // UPDATE: SAVE EVENT REQUEST CHANGES
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(20 * 1024 * 1024)]
        public async Task<IActionResult> Edit(
            int id,
            StudentRequestViewModel model)
        {
            if (id != model.EventRequestId)
            {
                return BadRequest();
            }

            var request = await OwnRequests()
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.EventRequestId == id);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status != "Pending")
            {
                return Forbid();
            }

            await ValidateRequest(model);

            var documents = await PrepareDocuments(
                model.Documents,
                required: false);

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();

                return View(model);
            }

            // Save request changes and new documents together.
            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync();

            var affected = await OwnRequests()
                .Where(r =>
                    r.EventRequestId == id &&
                    r.Status == "Pending")
                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        r => r.EventTitle,
                        model.EventTitle.Trim())

                    .SetProperty(
                        r => r.Description,
                        model.Description.Trim())

                    .SetProperty(
                        r => r.OrganizationName,
                        model.OrganizationName.Trim())

                    .SetProperty(
                        r => r.ContactNumber,
                        model.ContactNumber.Trim())

                    .SetProperty(
                        r => r.EventCategoryId,
                        model.EventCategoryId)

                    .SetProperty(
                        r => r.VenueId,
                        model.VenueId)

                    .SetProperty(
                        r => r.EventStart,
                        model.EventStart)

                    .SetProperty(
                        r => r.EventEnd,
                        model.EventEnd)

                    .SetProperty(
                        r => r.ExpectedAttendees,
                        model.ExpectedAttendees)

                    .SetProperty(
                        r => r.SpecialRequirements,
                        model.SpecialRequirements)

                    .SetProperty(
                        r => r.UpdatedAt,
                        (DateTime?)DateTime.Now)
                );

            if (affected == 0)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "The request is unavailable or " +
                    "has already been reviewed.";

                return RedirectToAction(nameof(MyRequests));
            }

            // Count existing supporting documents.
            var existingCount =
                await _context.SupportingDocuments
                    .CountAsync(d =>
                        d.EventRequestId == id);

            var totalDocuments =
                existingCount + documents.Count;

            if (totalDocuments > 3)
            {
                ModelState.AddModelError(
                    nameof(model.Documents),
                    "A request can contain a maximum " +
                    "of three supporting documents.");
            }

            if (totalDocuments == 0)
            {
                ModelState.AddModelError(
                    nameof(model.Documents),
                    "At least one supporting document " +
                    "is required.");
            }

            if (!ModelState.IsValid)
            {
                await transaction.RollbackAsync();

                await LoadDropdowns();

                return View(model);
            }

            // Retain existing documents and add new ones.
            foreach (var document in documents)
            {
                document.EventRequestId = id;

                _context.SupportingDocuments.Add(document);
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["Success"] =
                "Event request updated successfully.";

            return RedirectToAction(nameof(MyRequests));
        }

        // ==========================================
        // DELETE: PENDING EVENT REQUESTS ONLY
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var affected = await OwnRequests()
                .Where(r =>
                    r.EventRequestId == id &&
                    r.Status == "Pending")
                .ExecuteDeleteAsync();

            if (affected == 0)
            {
                TempData["Error"] =
                    "The request cannot be deleted. " +
                    "It may have already been reviewed.";
            }
            else
            {
                TempData["Success"] =
                    "Event request deleted successfully.";
            }

            return RedirectToAction(nameof(MyRequests));
        }

        // ==========================================
        // LOAD CATEGORY AND VENUE OPTIONS
        // ==========================================

        private async Task LoadDropdowns()
        {
            var categories =
                await _context.EventCategories
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CategoryName)
                    .ToListAsync();

            var venues =
                await _context.Venues
                    .Where(v => v.IsAvailable)
                    .OrderBy(v => v.VenueName)
                    .ToListAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "EventCategoryId",
                "CategoryName");

            ViewBag.Venues = new SelectList(
                venues,
                "VenueId",
                "VenueName");
        }

        // ==========================================
        // EVENT REQUEST VALIDATION
        // ==========================================

        private async Task ValidateRequest(
            StudentRequestViewModel model)
        {
            // Validate the event title.
            if (string.IsNullOrWhiteSpace(model.EventTitle))
            {
                ModelState.AddModelError(
                    nameof(model.EventTitle),
                    "Please enter the event title.");
            }

            // Validate the event description.
            if (string.IsNullOrWhiteSpace(model.Description))
            {
                ModelState.AddModelError(
                    nameof(model.Description),
                    "Please enter the event description.");
            }

            // Validate organization information.
            if (string.IsNullOrWhiteSpace(
                model.OrganizationName))
            {
                ModelState.AddModelError(
                    nameof(model.OrganizationName),
                    "Please enter your organization name.");
            }

            // Validate contact information.
            if (string.IsNullOrWhiteSpace(
                model.ContactNumber))
            {
                ModelState.AddModelError(
                    nameof(model.ContactNumber),
                    "Please enter your contact number.");
            }

            // Event must be scheduled in the future.
            if (model.EventStart <= DateTime.Now)
            {
                ModelState.AddModelError(
                    nameof(model.EventStart),
                    "The event must be scheduled in the future.");
            }

            // End time must be after start time.
            if (model.EventEnd <= model.EventStart)
            {
                ModelState.AddModelError(
                    nameof(model.EventEnd),
                    "The end time must be after the start time.");
            }

            // Check whether the category exists.
            var categoryExists =
                await _context.EventCategories
                    .AnyAsync(c =>
                        c.EventCategoryId ==
                            model.EventCategoryId &&
                        c.IsActive);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    nameof(model.EventCategoryId),
                    "Please select an active event category.");
            }

            // Check whether the venue exists.
            var venue = await _context.Venues
                .FirstOrDefaultAsync(v =>
                    v.VenueId == model.VenueId &&
                    v.IsAvailable);

            if (venue == null)
            {
                ModelState.AddModelError(
                    nameof(model.VenueId),
                    "Please select an available venue.");
            }
            else
            {
                // Check maximum venue capacity.
                if (model.ExpectedAttendees > venue.Capacity)
                {
                    ModelState.AddModelError(
                        nameof(model.ExpectedAttendees),
                        $"The selected venue can only " +
                        $"accommodate {venue.Capacity} attendees.");
                }

                // Check conflicts with approved events.
                if (model.EventEnd > model.EventStart)
                {
                    var hasConflict =
                        await _context.EventRequests
                            .AnyAsync(r =>
                                r.EventRequestId !=
                                    model.EventRequestId &&
                                r.VenueId == model.VenueId &&
                                r.Status == "Approved" &&
                                r.EventStart < model.EventEnd &&
                                r.EventEnd > model.EventStart);

                    if (hasConflict)
                    {
                        ModelState.AddModelError(
                            nameof(model.VenueId),
                            "The selected venue already has " +
                            "an approved event during this schedule.");
                    }
                }
            }
        }

        // ==========================================
        // SUPPORTING DOCUMENT VALIDATION
        // ==========================================

        private async Task<List<SupportingDocument>>
            PrepareDocuments(
                List<IFormFile>? files,
                bool required)
        {
            var documents =
                new List<SupportingDocument>();

            files ??= new List<IFormFile>();

            const int maxFiles = 3;

            const long maxFileSize =
                5 * 1024 * 1024;

            // Require at least one supporting document.
            if (required && files.Count == 0)
            {
                ModelState.AddModelError(
                    "Documents",
                    "Please upload at least one supporting document.");

                return documents;
            }

            // Validate the number of uploaded files.
            if (files.Count > maxFiles)
            {
                ModelState.AddModelError(
                    "Documents",
                    "You can upload a maximum of three documents.");

                return documents;
            }

            foreach (var file in files)
            {
                // Validate file size.
                if (file.Length <= 0 ||
                    file.Length > maxFileSize)
                {
                    ModelState.AddModelError(
                        "Documents",
                        "Each document must not exceed 5 MB " +
                        "and cannot be empty.");

                    continue;
                }

                // Validate file extension.
                var extension =
                    Path.GetExtension(file.FileName)
                        .ToLowerInvariant();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError(
                        "Documents",
                        "Only PDF documents are accepted.");

                    continue;
                }

                // Read the uploaded PDF.
                using var stream = new MemoryStream();

                await file.CopyToAsync(stream);

                var bytes = stream.ToArray();

                // Validate the PDF signature.
                if (bytes.Length < 5 ||
                    bytes[0] != 0x25 ||
                    bytes[1] != 0x50 ||
                    bytes[2] != 0x44 ||
                    bytes[3] != 0x46 ||
                    bytes[4] != 0x2D)
                {
                    ModelState.AddModelError(
                        "Documents",
                        "One of the uploaded files " +
                        "is not a valid PDF.");

                    continue;
                }

                // Sanitize the original filename.
                var fileName = Path.GetFileName(
                    file.FileName.Replace('\\', '/'));

                if (string.IsNullOrWhiteSpace(fileName) ||
                    fileName.Length > 255 ||
                    fileName.Any(char.IsControl))
                {
                    ModelState.AddModelError(
                        "Documents",
                        "A document has an invalid filename.");

                    continue;
                }

                // Prepare the document for database storage.
                documents.Add(new SupportingDocument
                {
                    OriginalFileName = fileName,

                    ContentType = "application/pdf",

                    FileSize = file.Length,

                    FileContent = bytes,

                    UploadedByUserId = CurrentUserId,

                    UploadedAt = DateTime.Now
                });
            }

            return documents;
        }
    }
}
