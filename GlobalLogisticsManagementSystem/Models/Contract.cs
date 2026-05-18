using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalLogisticsManagementSystem.Models
{
    public class Contract
    {
        [Key]
        public int ContractId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [ForeignKey(nameof(ClientId))]
        public Client? Client { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; } = ContractStatus.Draft;

        [Required, StringLength(50)]
        public string ServiceLevel { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string SignedAgreementFileName { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string SignedAgreementFilePath { get; set; } = string.Empty;

        // Navigation Property for 1:Many relationship
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}
