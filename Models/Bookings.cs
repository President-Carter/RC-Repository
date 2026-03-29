using System.ComponentModel.DataAnnotations;

namespace EventEasePlanner.Models
{
    public class Bookings
    {
        [Key]
        [Display(Name = "Booking ID")]
        public int BookingId { get; set; }
        [Display(Name = "Customer ID")]
        public int CustomerId { get; set; }
        [Display(Name = "Venue ID")]
        public int VenueId { get; set; }
        [Display(Name = "Event ID")]
        public int EventId { get; set; }
        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; }

        // Navigation properties
        public Customer Customer { get; set; } = null!;
        public Venue Venue { get; set; } = null!;
        public Event Event { get; set; } = null!;
    }
}
