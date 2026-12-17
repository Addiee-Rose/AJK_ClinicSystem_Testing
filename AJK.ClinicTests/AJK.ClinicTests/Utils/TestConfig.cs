namespace AJK.ClinicTests.Utils;

public static class TestConfig
{
    private static string Get(string name, string fallback = "")
    {
        return Environment.GetEnvironmentVariable(name) ?? fallback;
    }

    public static string BaseUrl => Get("CLINIC_BASE_URL", "http://localhost:5067");

    // Test accounts (set as environment variables, never write passwords in the code)
    public static string StaffEmail => Get("CLINIC_STAFF_EMAIL");
    public static string StaffPassword => Get("CLINIC_STAFF_PASSWORD");
    public static string PatientEmail => Get("CLINIC_PATIENT_EMAIL");
    public static string PatientPassword => Get("CLINIC_PATIENT_PASSWORD");
    public static string DoctorEmail => Get("CLINIC_DOCTOR_EMAIL");
    public static string DoctorPassword => Get("CLINIC_DOCTOR_PASSWORD");

    // The test doctor: available on Mondays only, 09:00 to 12:00 (not on Tuesdays)
    public static string DoctorName => Get("CLINIC_DOCTOR_NAME");
    public static string DoctorStartTime => Get("CLINIC_DOCTOR_START", "09:00");
    public static string DoctorEndTime => Get("CLINIC_DOCTOR_END", "12:00");

    // How long Playwright waits for a button or field before failing (milliseconds)
    public static int DefaultTimeout => 15_000;
}
