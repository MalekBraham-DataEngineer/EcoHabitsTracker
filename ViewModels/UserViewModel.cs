using System.ComponentModel.DataAnnotations;

namespace EcoTracker.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty; // Initialized

        [Required(ErrorMessage = "First name is required")]
        [StringLength(100, ErrorMessage = "First name cannot exceed 100 characters")]
        public string FirstName { get; set; } = string.Empty; // Initialized

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(100, ErrorMessage = "Last name cannot exceed 100 characters")]
        public string LastName { get; set; } = string.Empty; // Initialized

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty; // Initialized

        [Required(ErrorMessage = "Confirm password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty; // Initialized

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? Phone { get; set; } // Made Nullable (Optional)

        [Required(ErrorMessage = "Role is required")]
        [Range(1, 3, ErrorMessage = "Invalid role")]
        public byte Role { get; set; } = 1; // Default to Civilian

        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public string RoleName => Role switch
        {
            1 => "Civilian",
            2 => "Partner",
            3 => "Admin",
            _ => "Unknown"
        };
    }

    public class UserLoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty; // Initialized

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty; // Initialized

        public bool RememberMe { get; set; }
    }

    public class UserProfileViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty; // Initialized

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty; // Initialized

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty; // Initialized

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; } // Made Nullable (Optional)

        public int TotalPoints { get; set; }
        public int EcoActionsCount { get; set; }
        public int ApprovedActions { get; set; }
        public int RedemptionsCount { get; set; }
    }
}