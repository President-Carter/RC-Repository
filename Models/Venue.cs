using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEasePlanner.Models
{
    public class Venue
    {
        [Key]
        [Display(Name = "Venue ID")]
        public int VenueId { get; set; }

        [Display(Name = "Venue Name")]
        public string VenueName { get; set; } = "";

        public string Location { get; set; } = "";

        public int Capacity { get; set; }

        [Display(Name = "Image")]
        public string ImagePath { get; set; } = "";

        // Not mapped
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        public ICollection<Bookings> Bookings { get; set; } = new List<Bookings>();
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
