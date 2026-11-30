
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRequest.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class EventCategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EventCategories
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var query = _context.EventCategories
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c =>
                    c.CategoryName.Contains(searchTerm) ||
                    (c.Description != null &&
                     c.Description.Contains(searchTerm)));
            }

            ViewBag.SearchTerm = searchTerm;

            var categories = await query
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            return View(categories);
        }

        // GET: EventCategories/Create
        public IActionResult Create()
        {
            return View(new EventCategory());
        }

        // POST: EventCategories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventCategory model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.EventCategories
                .AnyAsync(c =>
                    c.CategoryName.ToLower() ==
                    model.CategoryName.Trim().ToLower());

            if (exists)
            {
                ModelState.AddModelError(
                    nameof(model.CategoryName),
                    "This category already exists.");

                return View(model);
            }

            model.CategoryName = model.CategoryName.Trim();
            model.Description = model.Description?.Trim();
            model.IsActive = true;

            _context.EventCategories.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Event category added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: EventCategories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.EventCategories
                .FirstOrDefaultAsync(c => c.EventCategoryId == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: EventCategories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, EventCategory model)
        {
            if (id != model.EventCategoryId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            bool duplicate = await _context.EventCategories
                .AnyAsync(c =>
                    c.EventCategoryId != id &&
                    c.CategoryName.ToLower() ==
                    model.CategoryName.Trim().ToLower());

            if (duplicate)
            {
                ModelState.AddModelError(
                    nameof(model.CategoryName),
                    "Another category already uses this name.");

                return View(model);
            }

            var category = await _context.EventCategories
                .FirstOrDefaultAsync(c => c.EventCategoryId == id);

            if (category == null)
                return NotFound();

            category.CategoryName = model.CategoryName.Trim();
            category.Description = model.Description?.Trim();
            category.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Event category updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: EventCategories/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var category = await _context.EventCategories
                .FirstOrDefaultAsync(c => c.EventCategoryId == id);

            if (category == null)
                return NotFound();

            category.IsActive = !category.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = category.IsActive
                ? "Category activated successfully."
                : "Category deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
