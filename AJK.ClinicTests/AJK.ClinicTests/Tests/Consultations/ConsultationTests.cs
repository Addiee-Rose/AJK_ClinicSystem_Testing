using AJK.ClinicTests.Utils;
using AJK.ClinicTests.Pages;

namespace AJK.ClinicTests.Tests.Consultations;

// F-05: Consultation Recording (TC-21 to TC-25)
[TestFixture]
[Category("regression")]
public class ConsultationTests : BaseTest
{
    private ConsultationPage _consultation = null!;

    [SetUp]
    public void CreateConsultationPage()
    {
        _consultation = new ConsultationPage(Page);
    }

    [Test, Category("smoke"), Description("TC-21: Record a consultation")]
    public async Task TC21_DoctorCanRecordConsultation()
    {
        string reason = TestData.Reason("TC-21");

        await CreateApprovedAppointmentAsync(DateHelper.Format(DateHelper.RandomMonday()), DateHelper.RandomTime(), reason);
        await LoginAsDoctorAsync();

        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.ClickAddRecordAsync(reason);
        await _consultation.SaveRecordAsync(DateHelper.Today, "Test diagnosis " + TestData.Unique(), "Test treatment notes");

        await Expect(Page.Locator(".alert-success"))
            .ToContainTextAsync("Consultation record saved. The appointment is now Completed.");
    }

    [Test, Description("TC-22: Verify status and record details")]
    public async Task TC22_RecordIsSavedAccurately_AndAppointmentIsCompleted()
    {
        string reason = TestData.Reason("TC-22");
        string diagnosis = "Diagnosis " + TestData.Unique();
        string notes = "Treatment notes " + TestData.Unique();

        await CreateApprovedAppointmentAsync(DateHelper.Format(DateHelper.RandomMonday()), DateHelper.RandomTime(), reason);
        await LoginAsDoctorAsync();

        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.ClickAddRecordAsync(reason);
        await _consultation.SaveRecordAsync(DateHelper.Today, diagnosis, notes);

        // The appointment is now Completed
        await Expect(AppointmentsPage.RowFor(reason)).ToContainTextAsync("Completed");

        // The saved record shows the same diagnosis and notes
        await _consultation.GoToListAsync();
        await _consultation.ClickDetailsAsync(diagnosis);
        var details = Page.Locator("dl");
        await Expect(details).ToContainTextAsync(diagnosis);
        await Expect(details).ToContainTextAsync(notes);
    }

    [Test, Description("TC-23: Record for a pending appointment")]
    public async Task TC23_PendingAppointmentCannotBeRecorded()
    {
        string reason = TestData.Reason("TC-23");

        await CreatePendingAppointmentAsync(DateHelper.Format(DateHelper.NextMonday()), DateHelper.RandomTime(), reason);
        await LoginAsDoctorAsync();

        await AppointmentsPage.GoToAsync();
        string appointmentId = await AppointmentsPage.GetAppointmentIdAsync(reason);

        // The Add record button is hidden for Pending appointments, so we open the form by its address
        await _consultation.GoToCreateAsync(appointmentId);

        await Expect(Page.Locator(".alert-danger"))
            .ToContainTextAsync("A consultation can only be recorded for an approved appointment.");
        await Expect(AppointmentsPage.RowFor(reason)).ToContainTextAsync("Pending");
    }

    [Test, Description("TC-24: Record without a diagnosis")]
    public async Task TC24_DiagnosisIsRequired()
    {
        string reason = TestData.Reason("TC-24");

        await CreateApprovedAppointmentAsync(DateHelper.Format(DateHelper.RandomMonday()), DateHelper.RandomTime(), reason);
        await LoginAsDoctorAsync();

        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.ClickAddRecordAsync(reason);
        await _consultation.SaveRecordAsync(DateHelper.Today, "", "Test treatment notes");

        await Expect(Page.GetByText("Diagnosis is required.")).ToBeVisibleAsync();

        // The appointment is still Approved
        await AppointmentsPage.GoToAsync();
        await Expect(AppointmentsPage.RowFor(reason)).ToContainTextAsync("Approved");
    }

    [Test, Description("TC-25: Record with a future consultation date")]
    public async Task TC25_FutureConsultationDateIsRejected()
    {
        string reason = TestData.Reason("TC-25");

        await CreateApprovedAppointmentAsync(DateHelper.Format(DateHelper.RandomMonday()), DateHelper.RandomTime(), reason);
        await LoginAsDoctorAsync();

        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.ClickAddRecordAsync(reason);
        await _consultation.SaveRecordAsync(DateHelper.Tomorrow, "Test diagnosis", "Test treatment notes");

        // The form is not accepted, so we stay on the record form
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/ConsultationRecords/Create"));

        // The appointment is still Approved
        await AppointmentsPage.GoToAsync();
        await Expect(AppointmentsPage.RowFor(reason)).ToContainTextAsync("Approved");
    }
}
