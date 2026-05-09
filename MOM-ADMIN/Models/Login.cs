using System.ComponentModel.DataAnnotations;

namespace Minutes_Of_Meetings.Models
{
    public class Login
    {
        [Key]
        public int LoginId { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
        
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Password must be between 4 and 100 characters")]
        public string? UserPassword { get; set; }
    }
}