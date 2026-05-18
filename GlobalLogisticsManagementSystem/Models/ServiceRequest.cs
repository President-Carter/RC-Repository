using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLogisticsManagementSystem.Models
{
    public class ServiceRequest
    {
        [Key]
        public int ServiceRequestId { get; set; }

        [Required]
        public int ContractId { get; set; }

        [ForeignKey(nameof(ContractId))]
        public Contract? Contract { get; set; }

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostInZar { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostInUsd { get; set; }

        [Required, StringLength(50)]
        public string Status { get; set; } = "Pending";
    }
}
