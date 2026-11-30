
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VenuesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Venues
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var query = _context.Venues
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(v =>
                    v.VenueName.Contains(searchTerm) ||
                    (v.Description != null &&
                     v.Description.Contains(searchTerm)));
            }

            ViewBag.SearchTerm = searchTerm;

            var venues = await query
                .OrderBy(v => v.VenueName)
                .ToListAsync();

            return View(venues);
        }

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View(new Venue());
        }

        // POST: Venues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Venue model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Venues
                .AnyAsync(v =>
                    v.VenueName.ToLower() ==
                    model.VenueName.Trim().ToLower());

            if (exists)
            {
                ModelState.AddModelError(
                    nameof(model.VenueName),
                    "This venue already exists.");

                return View(model);
            }

            model.VenueName = model.VenueName.Trim();
            model.Description = model.Description?.Trim();
            model.IsAvailable = true;

            _context.Venues.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Venue added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Venues/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var venue = await _context.Venues
                .FirstOrDefaultAsync(v => v.VenueId == id);

            if (venue == null)
                return NotFound();

            return View(venue);
        }

        // POST: Venues/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venue model)
        {
            if (id != model.VenueId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            bool duplicate = await _context.Venues
                .AnyAsync(v =>
                    v.VenueId != id &&
                    v.VenueName.ToLower() ==
                    model.VenueName.Trim().ToLower());

            if (duplicate)
            {
                ModelState.AddModelError(
                    nameof(model.VenueName),
                    "Another venue already uses this name.");

                return View(model);
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(v => v.VenueId == id);

            if (venue == null)
                return NotFound();

            venue.VenueName = model.VenueName.Trim();
            venue.Description = model.Description?.Trim();
            venue.Capacity = model.Capacity;
            venue.IsAvailable = model.IsAvailable;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Venue updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Venues/ToggleAvailability/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            var venue = await _context.Venues
                .FirstOrDefaultAsync(v => v.VenueId == id);

            if (venue == null)
                return NotFound();

            venue.IsAvailable = !venue.IsAvailable;

            await _context.SaveChangesAsync();

            TempData["Success"] = venue.IsAvailable
                ? "Venue is now available."
                : "Venue is now unavailable.";

            return RedirectToAction(nameof(Index));
        }
    }
}
