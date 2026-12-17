using Microsoft.Playwright.NUnit;
using AJK.ClinicTests.Utils;
using AJK.ClinicTests.Pages;

namespace AJK.ClinicTests.Tests;

public abstract class BaseTest : PageTest
{
    protected LoginPage LoginPage = null!;
    protected AppointmentsPage AppointmentsPage = null!;

    [SetUp]
    public void CreatePages()
    {
        LoginPage = new LoginPage(Page);
        AppointmentsPage = new AppointmentsPage(Page);
    }

    // After every test, save a screenshot of the last page (the file name shows PASSED or FAILED).
    // The pictures are saved in the "screenshots" folder next to the built test project:
    // bin\Debug\net10.0\screenshots
    [TearDown]
    public async Task SaveScreenshot()
    {
        try
        {
            string result = TestContext.CurrentContext.Result.Outcome.Status.ToString().ToUpper();
            string name = TestContext.CurrentContext.Test.Name;

            foreach (char bad in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(bad, '_');
            }

            string folder = Path.Combine(AppContext.BaseDirectory, "screenshots");
            Directory.CreateDirectory(folder);

            await LoginPage.TakeScreenshotAsync(Path.Combine(folder, result + "_" + name + ".png"));
        }
        catch (Exception)
        {
            // A screenshot problem must never fail a test
        }
    }

    // ----- Logging in -----

    protected async Task LoginAsync(string email, string password)
    {
        await LoginPage.GoToAsync();
        await LoginPage.LoginAsync(email, password);
    }

    protected async Task LoginAsStaffAsync()
    {
        await LoginAsync(TestConfig.StaffEmail, TestConfig.StaffPassword);
    }

    protected async Task LoginAsDoctorAsync()
    {
        await LoginAsync(TestConfig.DoctorEmail, TestConfig.DoctorPassword);
    }

    protected async Task LoginAsTestPatientAsync()
    {
        await LoginAsync(TestConfig.PatientEmail, TestConfig.PatientPassword);
    }

    // ----- Precondition helpers -----

    // The test patient sends a request, so a Pending appointment exists. Ends logged out.
    protected async Task CreatePendingAppointmentAsync(string date, string time, string reason)
    {
        await LoginAsTestPatientAsync();

        var requestPage = new RequestAppointmentPage(Page);
        await requestPage.GoToAsync();
        await requestPage.SendRequestAsync(TestConfig.DoctorName, date, time, reason);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Your appointment request was sent");

        await LoginPage.LogoutAsync();
    }

    // Staff must already be logged in
    protected async Task ApproveAppointmentAsync(string reason)
    {
        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.ClickApproveAsync(reason);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment approved.");
    }

    // A Pending appointment that staff then approve. Ends logged out.
    protected async Task CreateApprovedAppointmentAsync(string date, string time, string reason)
    {
        await CreatePendingAppointmentAsync(date, time, reason);
        await LoginAsStaffAsync();
        await ApproveAppointmentAsync(reason);
        await LoginPage.LogoutAsync();
    }

    // Staff must already be logged in. Adds the patient through the Add Patient form.
    protected async Task CreatePatientAsync(PatientData patient)
    {
        var patientsPage = new PatientsPage(Page);
        await patientsPage.GoToCreateAsync();
        await patientsPage.CreatePatientAsync(patient);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Patient added successfully.");
    }
}
