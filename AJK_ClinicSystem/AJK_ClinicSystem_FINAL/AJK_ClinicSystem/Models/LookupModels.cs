using System.ComponentModel.DataAnnotations;

namespace AJK_ClinicSystem.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        [Required, StringLength(50)]
        public string RoleName { get; set; } = string.Empty;
        [StringLength(200)]
        public string? Description { get; set; }
    }

    public class StaffPosition
    {
        [Key]
        public int PositionId { get; set; }
        [Required, StringLength(100)]
        public string PositionName { get; set; } = string.Empty;
        [StringLength(200)]
        public string? Description { get; set; }
    }

    public class Specialization
    {
        [Key]
        public int SpecializationId { get; set; }
        [Required, StringLength(100)]
        public string SpecializationName { get; set; } = string.Empty;
        [StringLength(200)]
        public string? Description { get; set; }
    }

    public class Gender
    {
        [Key]
        public int GenderId { get; set; }
        [Required, StringLength(50)]
        public string GenderName { get; set; } = string.Empty;
    }

    public class AppointmentStatusLookup
    {
        [Key]
        public int StatusId { get; set; }
        [Required, StringLength(50)]
        public string StatusName { get; set; } = string.Empty;
        [StringLength(200)]
        public string? Description { get; set; }
    }
}
