using System.ComponentModel.DataAnnotations;

namespace AJK_ClinicSystem.Models
{
    public class ClinicStaff
    {
        [Key]
        public int StaffId { get; set; }

        public int UserId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Position is required.")]
        [Display(Name = "Position")]
        public int PositionId { get; set; }

        public StaffPosition? Position { get; set; }
        public UserAccount? User { get; set; }
    }
}
