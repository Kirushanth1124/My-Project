using System.ComponentModel.DataAnnotations;

namespace Car_Rental_Management.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }  // Primary key

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        // Optional: Role column
        public string Role { get; set; } = "Staff";
    }
}
