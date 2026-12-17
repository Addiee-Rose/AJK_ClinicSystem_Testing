namespace AJK_ClinicSystem.Models
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Staff = "Staff";
        public const string Doctor = "Doctor";
        public const string Patient = "Patient";

        public const int AdminId = 1;
        public const int StaffId = 2;
        public const int DoctorId = 3;
        public const int PatientId = 4;
    }

    public static class AppointmentStatus
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";

        public const int PendingId = 1;
        public const int ApprovedId = 2;
        public const int CompletedId = 3;
        public const int CancelledId = 4;
    }
}
