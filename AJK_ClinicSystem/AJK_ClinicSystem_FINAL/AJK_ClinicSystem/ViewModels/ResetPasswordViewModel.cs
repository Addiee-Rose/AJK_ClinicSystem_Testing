using System.ComponentModel.DataAnnotations;

namespace AJK_ClinicSystem.ViewModels
{
    public class ResetPasswordViewModel
    {
        public int UserId { get; set; }

        public string? Email { get; set; }      // for display only

        [Required(ErrorMessage = "Please type the new password.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm the new password.")]
        [Compare("NewPassword", ErrorMessage = "The passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
