namespace AJK.ClinicTests.Utils;

public static class TestData
{
    // A short random text, such as "3fa91c0d", so every test uses its own data
    public static string Unique()
    {
        return Guid.NewGuid().ToString("N")[..8];
    }

    // Reason text that identifies the appointment of one test run, such as "TC-11 test 3fa91c0d"
    public static string Reason(string testCaseId)
    {
        return testCaseId + " test " + Unique();
    }

    // Builds the details of a new test patient (the password is made up for each run)
    public static PatientData NewPatient(string label)
    {
        string id = Unique();

        return new PatientData
        {
            Email = "tc" + id + "@clinic.test",
            Password = "Tc!" + Guid.NewGuid().ToString("N")[..10],
            FullName = label + " " + id,
            BirthDate = "2000-01-15",
            Gender = "Male",
            ContactNumber = "09171234567",
            Address = "Test Street, Cebu City"
        };
    }
}
