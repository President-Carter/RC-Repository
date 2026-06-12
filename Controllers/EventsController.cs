using EventEaseTest.Data;
using EventEaseTest.Models;
using EventEaseTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEaseTest.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Events
        public async Task<IActionResult> Index(string? searchString)
        {
            var query = _context.Events
                .Include(e => e.EventType)
                .Include(e => e.Venue)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(e => e.EventName.Contains(searchString) ||
                                         e.Description.Contains(searchString));
            }

            ViewBag.CurrentFilter = searchString;
            return View(await query.ToListAsync());
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            // Populate the dropdown lookup lists for the Razor View page to consume
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "Name");
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName");
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventId,EventName,EventDate,Description,EventTypeId,VenueId")] Event @event)
        {
            if (ModelState.IsValid)
            {
                if (@event.VenueId.HasValue)
                {
                    bool isVenueBooked = await _context.Bookings.AnyAsync(b =>
                        b.VenueId == @event.VenueId.Value &&
                        b.BookingDate.Date == @event.EventDate.Date);

                    bool isVenueTakenByEvent = await _context.Events.AnyAsync(e =>
                        e.VenueId == @event.VenueId.Value &&
                        e.EventDate.Date == @event.EventDate.Date);

                    if (isVenueBooked || isVenueTakenByEvent)
                    {
                        ModelState.AddModelError("VenueId", "Conflict Detected! This venue is already allocated to another schedule on this date.");
                        PopulateDropdowns(@event);
                        return View(@event);
                    }
                }

                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(@event);
            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool hasActiveBookings = await _context.Bookings.AnyAsync(b => b.EventId == id);

            if (hasActiveBookings)
            {
                TempData["ErrorMessage"] = "Cannot delete this event because it is linked to an active booking.";
                return RedirectToAction(nameof(Index));
            }

            var @event = await _context.Events.FindAsync(id);
            if (@event != null)
            {
                _context.Events.Remove(@event);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 1. GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events.FindAsync(id);
            if (@event == null) return NotFound();

            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "Name", @event.EventTypeId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
            return View(@event);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,EventName,EventDate,Description,EventTypeId,VenueId")] Event @event)
        {
            if (id != @event.EventId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (@event.VenueId.HasValue)
                    {
                        bool isVenueBooked = await _context.Bookings.AnyAsync(b =>
                            b.VenueId == @event.VenueId.Value &&
                            b.BookingDate.Date == @event.EventDate.Date &&
                            b.EventId != @event.EventId);

                        bool isVenueTakenByEvent = await _context.Events.AnyAsync(e =>
                            e.VenueId == @event.VenueId.Value &&
                            e.EventDate.Date == @event.EventDate.Date &&
                            e.EventId != @event.EventId);

                        if (isVenueBooked || isVenueTakenByEvent)
                        {
                            ModelState.AddModelError("VenueId", "Conflict Detected! This venue is already allocated to another schedule on this date.");
                            PopulateDropdowns(@event);
                            return View(@event);
                        }
                    }

                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Events.Any(e => e.EventId == @event.EventId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(@event);
            return View(@event);
        }

        private void PopulateDropdowns(Event @event)
        {
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "Name", @event.EventTypeId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
        }
    }
}
