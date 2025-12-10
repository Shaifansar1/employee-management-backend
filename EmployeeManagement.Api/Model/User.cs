using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Model
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // optional fields
        [MaxLength(100)]
        public string? Role { get; set; } // e.g., "Admin" or "User
    }
}
