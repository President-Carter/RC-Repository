using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;

namespace GlobalLogisticsManagementSystem.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string ContactDetails { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Region { get; set; } = string.Empty;

        // Navigation Property for 1:Many relationship
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
