using System.ComponentModel.DataAnnotations;

namespace EcoTracker.ViewModels
{
    public class RedemptionViewModel
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int RewardId { get; set; }

        [Required]
        [Range(1, 10000)]
        public int PointsUsed { get; set; }

        [Required]
        [Range(1, 3)]
        public byte Status { get; set; }

        public DateTime RedeemedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        [StringLength(50)]
        public string? RedemptionCode { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation properties for display
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string RewardTitle { get; set; } = string.Empty;
        public string PartnerName { get; set; } = string.Empty;

        public string StatusName => Status switch
        {
            1 => "Pending",
            2 => "Completed",
            3 => "Cancelled",
            _ => "Unknown"
        };
    }
}