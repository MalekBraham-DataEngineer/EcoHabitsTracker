using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EcoTracker.ViewModels
{
    public class EcoActionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Impact level is required")]
        [Range(1, 3, ErrorMessage = "Impact level must be between 1 and 3")]
        public byte ImpactLevel { get; set; }

        [Required(ErrorMessage = "Action date is required")]
        [DataType(DataType.Date)]
        public DateTime ActionDate { get; set; }

        public IFormFile? ProofImage { get; set; }
        public IFormFile? Receipt { get; set; }
    }
}
