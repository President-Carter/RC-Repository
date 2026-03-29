using System.ComponentModel.DataAnnotations;

namespace EventEasePlanner.Models
{
    public class Event
    {
        [Key]
        [Display(Name = "Event ID")]
        public int EventId { get; set; }
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = "";
        public string Description { get; set; } = "";
        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; }
        [Display(Name = "Venue ID")]
        public int VenueId { get; set; }

        // Navigation properties
        public Venue Venue { get; set; } = null!;
        public ICollection<Bookings> Bookings { get; set; } = new List<Bookings>();
    }
}
