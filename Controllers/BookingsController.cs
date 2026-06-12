using EventEaseTest.Data;
using EventEaseTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEaseTest.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings (Advanced Multi-Criteria Filtering with Status Analytics)
        public async Task<IActionResult> Index(
            int? bookingIdSearch,
            string? eventNameSearch,
            int? eventTypeId,
            int? venueId,
            DateTime? startDate,
            DateTime? endDate,
            bool availableOnly = false)
        {
            // Fetch all bookings for structural data binding
            var baseBookingsQuery = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Event)
                    .ThenInclude(e => e!.EventType)
                .Include(b => b.Venue)
                .AsQueryable();

            // Map filters 
            if (bookingIdSearch.HasValue) baseBookingsQuery = baseBookingsQuery.Where(b => b.BookingId == bookingIdSearch.Value);
            if (!string.IsNullOrEmpty(eventNameSearch)) baseBookingsQuery = baseBookingsQuery.Where(b => b.Event!.EventName.Contains(eventNameSearch));
            if (eventTypeId.HasValue) baseBookingsQuery = baseBookingsQuery.Where(b => b.Event!.EventTypeId == eventTypeId.Value);
            if (venueId.HasValue) baseBookingsQuery = baseBookingsQuery.Where(b => b.VenueId == venueId.Value);
            if (startDate.HasValue) baseBookingsQuery = baseBookingsQuery.Where(b => b.BookingDate >= startDate.Value);
            if (endDate.HasValue) baseBookingsQuery = baseBookingsQuery.Where(b => b.BookingDate <= endDate.Value);

            // Extract conflict records within the selected date window
            var targetDate = startDate ?? DateTime.Today;
            var allActiveBookingsOnDate = await _context.Bookings
                .Where(b => b.BookingDate.Date == targetDate.Date)
                .Select(b => b.VenueId)
                .Distinct()
                .ToListAsync();

            // Implement Availability Filter
            if (availableOnly)
            {
                baseBookingsQuery = baseBookingsQuery.Where(b => !allActiveBookingsOnDate.Contains(b.VenueId));
            }

            // Package UI Bag items
            ViewBag.EventTypes = new SelectList(await _context.EventTypes.ToListAsync(), "EventTypeId", "Name", eventTypeId);
            ViewBag.Venues = new SelectList(await _context.Venues.ToListAsync(), "VenueId", "VenueName", venueId);
            ViewBag.AvailableOnly = availableOnly;
            ViewBag.TargetQueryDate = targetDate.ToString("yyyy-MM-dd");
            ViewBag.ConflictedVenueIds = allActiveBookingsOnDate;

            return View(await baseBookingsQuery.ToListAsync());
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName");
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName");
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName");
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,CustomerId,VenueId,EventId,BookingDate")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                // Prevent double bookings for the same venue on the same date
                bool isDoubleBooked = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    b.BookingDate.Date == booking.BookingDate.Date);

                if (isDoubleBooked)
                {
                    ModelState.AddModelError(string.Empty, "This venue is already booked for the selected date.");
                    PopulateDropdowns(booking);
                    return View(booking);
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(booking);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns(Booking booking)
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName", booking.CustomerId);
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName", booking.CustomerId);
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,CustomerId,VenueId,EventId,BookingDate")] Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            if (ModelState.IsValid)
            {
                // Fetch the selected event profile to cross-verify its master deadline date
                var targetEvent = await _context.Events.FindAsync(booking.EventId);
                if (targetEvent != null)
                {
                    // Block booking if the proposed reservation date is later than the event itself
                    if (booking.BookingDate.Date > targetEvent.EventDate.Date)
                    {
                        ModelState.AddModelError("BookingDate", $"Invalid Schedule! The booking date cannot be later than the event date itself ({targetEvent.EventDate:yyyy-MM-dd}).");
                        PopulateDropdowns(booking);
                        return View(booking);
                    }
                }

                // Ensure the venue is not double-booked on this date by someone else
                bool isDoubleBooked = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    b.BookingDate.Date == booking.BookingDate.Date &&
                    b.BookingId != booking.BookingId);

                if (isDoubleBooked)
                {
                    ModelState.AddModelError("VenueId", "Conflict Detected! This venue is already allocated on this date.");
                    PopulateDropdowns(booking);
                    return View(booking);
                }

                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Bookings.Any(e => e.BookingId == booking.BookingId)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns(booking);
            return View(booking);
        }
    }
}
