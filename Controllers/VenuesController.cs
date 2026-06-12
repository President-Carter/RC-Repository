using EventEaseTest.Data;
using EventEaseTest.Models;
using EventEaseTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEaseTest.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBlobStorageService _blobStorageService;
        private const string ContainerName = "venue-images";

        public VenuesController(ApplicationDbContext context, IBlobStorageService blobStorageService)
        {
            _context = context;
            _blobStorageService = blobStorageService;
        }

        public async Task<IActionResult> Index(string? searchString, DateTime? filterDate)
        {
            var query = _context.Venues.AsQueryable();
            var targetDate = filterDate ?? DateTime.Today;

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(v => v.VenueName.Contains(searchString) || v.Location.Contains(searchString));
            }

            var bookedVenueIds = await _context.Bookings
                .Where(b => b.BookingDate.Date == targetDate.Date)
                .Select(b => b.VenueId)
                .ToListAsync();

            ViewBag.BookedVenueIds = bookedVenueIds;
            ViewBag.FilterDate = targetDate.ToString("yyyy-MM-dd");
            ViewBag.CurrentFilter = searchString;

            return View(await query.ToListAsync());
        }

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueId,VenueName,Location,Capacity")] Venue venue, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    try
                    {
                        string uploadedUrl = await _blobStorageService.UploadFileAsync(imageFile, ContainerName);
                        venue.ImagePath = uploadedUrl;
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError(string.Empty, $"Cloud image upload failed: {ex.Message}");
                        return View(venue);
                    }
                }

                _context.Add(venue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();

            return View(venue);
        }

        // POST: Venues/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueId,VenueName,Location,Capacity,ImagePath")] Venue venue, IFormFile? newImageFile)
        {
            if (id != venue.VenueId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (newImageFile != null && newImageFile.Length > 0)
                    {
                        if (!string.IsNullOrEmpty(venue.ImagePath))
                        {
                            await _blobStorageService.DeleteFileAsync(venue.ImagePath, ContainerName);
                        }

                        string newUploadedUrl = await _blobStorageService.UploadFileAsync(newImageFile, ContainerName);
                        venue.ImagePath = newUploadedUrl;
                    }

                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Venues.Any(e => e.VenueId == venue.VenueId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // POST: Venues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool hasActiveBookings = await _context.Bookings.AnyAsync(b => b.VenueId == id);

            if (hasActiveBookings)
            {
                TempData["ErrorMessage"] = "Operation Aborted! Cannot delete this venue because it is linked to an active booking.";
                return RedirectToAction(nameof(Index));
            }

            var venue = await _context.Venues.FindAsync(id);
            if (venue != null)
            {
                if (!string.IsNullOrEmpty(venue.ImagePath))
                {
                    await _blobStorageService.DeleteFileAsync(venue.ImagePath, ContainerName);
                }

                _context.Venues.Remove(venue);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
