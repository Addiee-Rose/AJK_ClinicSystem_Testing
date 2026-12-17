using AJK.ClinicTests.Utils;
using AJK.ClinicTests.Pages;

namespace AJK.ClinicTests.Tests.Appointments;

// F-03: Appointment Request (TC-11 to TC-15)
[TestFixture]
[Category("regression")]
public class AppointmentRequestTests : BaseTest
{
    private RequestAppointmentPage _request = null!;

    [SetUp]
    public void CreateRequestPage()
    {
        _request = new RequestAppointmentPage(Page);
    }

    [Test, Category("smoke"), Description("TC-11: Request a valid appointment")]
    public async Task TC11_PatientCanRequestValidAppointment()
    {
        string reason = TestData.Reason("TC-11");
        string date = DateHelper.Format(DateHelper.NextMonday());
        string time = DateHelper.RandomTime();

        await LoginAsTestPatientAsync();
        await _request.GoToAsync();
        await _request.SendRequestAsync(TestConfig.DoctorName, date, time, reason);

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Your appointment request was sent");

        // The saved appointment is Pending and matches what was submitted
        var row = AppointmentsPage.RowFor(reason);
        await Expect(row).ToContainTextAsync(date);
        await Expect(row).ToContainTextAsync(time);
        await Expect(row).ToContainTextAsync(TestConfig.DoctorName);
        await Expect(row).ToContainTextAsync("Pending");
    }

    [Test, Description("TC-12: Request an appointment on a past date")]
    public async Task TC12_PastDateIsRejected()
    {
        string reason = TestData.Reason("TC-12");

        await LoginAsTestPatientAsync();
        await _request.GoToAsync();
        await _request.SendRequestAsync(TestConfig.DoctorName, DateHelper.Yesterday, DateHelper.RandomTime(), reason);

        // The form is not accepted, so we stay on the request page
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/Appointments/Create"));

        await AppointmentsPage.GoToAsync();
        await Expect(AppointmentsPage.RowFor(reason)).ToHaveCountAsync(0);
    }

    [Test, Description("TC-13: Request on a day the doctor is unavailable")]
    public async Task TC13_UnavailableDayIsRejected()
    {
        string reason = TestData.Reason("TC-13");
        string tuesday = DateHelper.Format(DateHelper.NextDay(DayOfWeek.Tuesday));

        await LoginAsTestPatientAsync();
        await _request.GoToAsync();
        await _request.SendRequestAsync(TestConfig.DoctorName, tuesday, DateHelper.RandomTime(), reason);

        await Expect(Page.Locator(".validation-summary-errors"))
            .ToContainTextAsync("The doctor is not available on");

        await AppointmentsPage.GoToAsync();
        await Expect(AppointmentsPage.RowFor(reason)).ToHaveCountAsync(0);
    }

    [Test, Description("TC-14: Request at the doctor's end time")]
    public async Task TC14_EndTimeIsRejected()
    {
        string reason = TestData.Reason("TC-14");
        string date = DateHelper.Format(DateHelper.NextMonday());

        await LoginAsTestPatientAsync();
        await _request.GoToAsync();
        await _request.SendRequestAsync(TestConfig.DoctorName, date, TestConfig.DoctorEndTime, reason);

        await Expect(Page.Locator(".validation-summary-errors"))
            .ToContainTextAsync("Please choose a time between");

        await AppointmentsPage.GoToAsync();
        await Expect(AppointmentsPage.RowFor(reason)).ToHaveCountAsync(0);
    }

    [Test, Description("TC-15: Request at the doctor's start time")]
    public async Task TC15_StartTimeIsAccepted()
    {
        string reason = TestData.Reason("TC-15");
        string date = DateHelper.Format(DateHelper.NextMonday());

        await LoginAsTestPatientAsync();
        await _request.GoToAsync();
        await _request.SendRequestAsync(TestConfig.DoctorName, date, TestConfig.DoctorStartTime, reason);

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Your appointment request was sent");

        var row = AppointmentsPage.RowFor(reason);
        await Expect(row).ToContainTextAsync(TestConfig.DoctorStartTime);
        await Expect(row).ToContainTextAsync("Pending");
    }
}
