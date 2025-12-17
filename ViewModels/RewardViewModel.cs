using System.ComponentModel.DataAnnotations;

namespace EcoTracker.ViewModels
{
    public class RewardViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Point cost is required")]
        [Range(1, 10000, ErrorMessage = "Point cost must be between 1 and 10000")]
        public int PointCost { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, 1000, ErrorMessage = "Stock quantity must be between 0 and 1000")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Reward type is required")]
        [StringLength(100, ErrorMessage = "Reward type cannot exceed 100 characters")]
        public string RewardType { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Terms cannot exceed 500 characters")]
        public string TermsConditions { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }

        // Partner info (display only)
        public int PartnerId { get; set; }
        public string PartnerName { get; set; } = string.Empty;
        public string PartnerEmail { get; set; } = string.Empty;

        // Statistics
        public int RedemptionsCount { get; set; }
        public bool CanRedeem { get; set; }
        public int UserPoints { get; set; }
    }
}
