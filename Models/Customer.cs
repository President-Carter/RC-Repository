using System.ComponentModel.DataAnnotations;

namespace EventEasePlanner.Models
{
    public class Customer
    {
        [Key]
        [Display(Name = "Customer ID")]
        public int CustomerId { get; set; }
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; } = "";
        [Display(Name = "Customer Email")]
        public string CustomerEmail { get; set; } = "";
        [Display(Name = "Customer Phone No.")]
        public string CustomerPhone { get; set; } = "";

        // Navigation properties
        public ICollection<Bookings> Bookings { get; set; } = new List<Bookings>();
    }
}
