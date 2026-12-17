namespace AJK.ClinicTests.Utils;

// Data rows for the contact number boundary test (TC-07 and TC-08)
public static class ContactNumberTestData
{
    public static IEnumerable<TestCaseData> BoundaryCases()
    {
        yield return new TestCaseData("091812", false)
            .SetName("TC07_ContactNumber_With6Characters_IsRejected")
            .SetDescription("TC-07: Edit with a 6-character contact number");

        yield return new TestCaseData("0918123", true)
            .SetName("TC08_ContactNumber_With7Characters_IsAccepted")
            .SetDescription("TC-08: Edit with a 7-character contact number");
    }
}
