using System.ComponentModel.DataAnnotations;

namespace AJK_ClinicSystem.Models
{
    // A login account (table: Users). Every patient, doctor, and staff member has one.
    public class UserAccount
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // The password is NEVER stored as plain text, only as a hash (ACC-3).
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Foreign Key linking to the Roles lookup table (1 = Admin, 2 = Staff, 3 = Doctor, 4 = Patient)
        [Required]
        public int RoleId { get; set; }

        // Navigation property so EF Core can load the RoleName (e.g., user.Role.RoleName)
        public Role? Role { get; set; }
    }
}
