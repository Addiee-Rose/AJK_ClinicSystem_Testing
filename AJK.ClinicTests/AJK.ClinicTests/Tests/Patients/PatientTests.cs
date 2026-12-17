using AJK.ClinicTests.Utils;
using AJK.ClinicTests.Pages;

namespace AJK.ClinicTests.Tests.Patients;

// F-02: Patient Information Management (TC-06 to TC-10)
[TestFixture]
[Category("regression")]
public class PatientTests : BaseTest
{
    private PatientsPage _patients = null!;

    [SetUp]
    public void CreatePatientsPage()
    {
        _patients = new PatientsPage(Page);
    }

    [Test, Category("smoke"), Description("TC-06: Edit a patient's information")]
    public async Task TC06_StaffCanEditPatientInformation()
    {
        PatientData patient = TestData.NewPatient("TC-06 Patient");
        string newName = "Maria Test Updated " + TestData.Unique();

        await LoginAsStaffAsync();
        await CreatePatientAsync(patient);

        await _patients.ClickEditAsync(patient.FullName);
        await _patients.SaveEditAsync(newName, "1995-06-20", "Female", "09181234567", "Lahug, Cebu City");

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Patient updated successfully.");

        // The details page shows the new values
        await _patients.ClickDetailsAsync(newName);
        var details = Page.Locator("dl");
        await Expect(details).ToContainTextAsync(newName);
        await Expect(details).ToContainTextAsync("1995-06-20");
        await Expect(details).ToContainTextAsync("Female");
        await Expect(details).ToContainTextAsync("09181234567");
        await Expect(details).ToContainTextAsync("Lahug, Cebu City");
    }

    // TC-07 and TC-08 are the two sides of the contact number boundary (6 and 7 characters).
    // The rows come from Utils/ContactNumberTestData.cs, and each row keeps its own test case ID.
    [TestCaseSource(typeof(ContactNumberTestData), nameof(ContactNumberTestData.BoundaryCases))]
    public async Task ContactNumber_LengthBoundary(string newContactNumber, bool shouldBeAccepted)
    {
        PatientData patient = TestData.NewPatient("TC-07-08 Patient");

        await LoginAsStaffAsync();
        await CreatePatientAsync(patient);

        await _patients.ClickEditAsync(patient.FullName);
        await _patients.SaveEditAsync(patient.FullName, patient.BirthDate, patient.Gender, newContactNumber, patient.Address);

        if (shouldBeAccepted)
        {
            // TC-08: 7 characters is accepted and saved
            await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Patient updated successfully.");

            var row = _patients.RowFor(patient.FullName);
            await Expect(row).ToContainTextAsync(newContactNumber);
            await Expect(row).Not.ToContainTextAsync(patient.ContactNumber);
        }
        else
        {
            // TC-07: 6 characters is rejected and the old number stays
            await Expect(Page.GetByText("Enter a valid contact number (7 to 15 digits).")).ToBeVisibleAsync();

            await _patients.GoToAsync();
            var row = _patients.RowFor(patient.FullName);
            await Expect(row).ToContainTextAsync(patient.ContactNumber);
            await Expect(row).Not.ToContainTextAsync(newContactNumber);
        }
    }

    [Test, Description("TC-09: Delete a patient with no active appointments")]
    public async Task TC09_PatientWithoutAppointmentsCanBeDeleted()
    {
        PatientData patient = TestData.NewPatient("TC-09 Patient");

        await LoginAsStaffAsync();
        await CreatePatientAsync(patient);

        await _patients.DeletePatientAsync(patient.FullName);

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Patient deleted.");
        await Expect(_patients.RowFor(patient.FullName)).ToHaveCountAsync(0);
    }

    [Test, Description("TC-10: Delete a patient with an active appointment")]
    public async Task TC10_PatientWithActiveAppointmentCannotBeDeleted()
    {
        PatientData patient = TestData.NewPatient("TC-10 Patient");
        string reason = TestData.Reason("TC-10");

        // Precondition: the new patient has a Pending appointment
        await LoginAsStaffAsync();
        await CreatePatientAsync(patient);
        await LoginPage.LogoutAsync();

        await LoginAsync(patient.Email, patient.Password);
        var requestPage = new RequestAppointmentPage(Page);
        await requestPage.GoToAsync();
        await requestPage.SendRequestAsync(TestConfig.DoctorName, DateHelper.Format(DateHelper.NextMonday()), DateHelper.RandomTime(), reason);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Your appointment request was sent");
        await LoginPage.LogoutAsync();

        // Steps: staff tries to delete the patient
        await LoginAsStaffAsync();
        await _patients.GoToAsync();
        await _patients.DeletePatientAsync(patient.FullName);

        await Expect(Page.Locator(".alert-danger"))
            .ToContainTextAsync("This patient still has appointments. Cancel them first before deleting the patient.");
        await Expect(_patients.RowFor(patient.FullName)).ToHaveCountAsync(1);

        // Clean up: cancel the appointment, then delete the test patient
        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.CancelAppointmentAsync(reason);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment cancelled.");
        await _patients.GoToAsync();
        await _patients.DeletePatientAsync(patient.FullName);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Patient deleted.");
    }
}
