using AJK.ClinicTests.Utils;

namespace AJK.ClinicTests.Tests.Appointments;

// F-04: Appointment Approval and Cancellation (TC-16 to TC-20)
[TestFixture]
[Category("regression")]
public class ApprovalCancellationTests : BaseTest
{
    [Test, Category("smoke"), Description("TC-16: Approve a pending appointment")]
    public async Task TC16_StaffCanApprovePendingAppointment()
    {
        string reason = TestData.Reason("TC-16");

        await CreatePendingAppointmentAsync(DateHelper.Format(DateHelper.RandomMonday()), DateHelper.RandomTime(), reason);
        await LoginAsStaffAsync();

        await ApproveAppointmentAsync(reason);

        var row = AppointmentsPage.RowFor(reason);
        await Expect(row).ToContainTextAsync("Approved");
        await Expect(row).Not.ToContainTextAsync("Pending");
    }

    [Test, Description("TC-17: Approve a conflicting appointment")]
    public async Task TC17_ConflictingAppointmentCannotBeApproved()
    {
        string reasonA = TestData.Reason("TC-17 first");
        string reasonB = TestData.Reason("TC-17 second");
        string date = DateHelper.Format(DateHelper.RandomMonday());
        string time = DateHelper.RandomTime();

        // Two Pending requests for the same doctor, date, and time
        await CreatePendingAppointmentAsync(date, time, reasonA);
        await CreatePendingAppointmentAsync(date, time, reasonB);

        await LoginAsStaffAsync();
        await ApproveAppointmentAsync(reasonA);

        // Steps: try to approve the second one
        await AppointmentsPage.ClickApproveAsync(reasonB);

        await Expect(Page.Locator(".alert-danger"))
            .ToContainTextAsync("The doctor already has an approved appointment at that date and time.");

        await Expect(AppointmentsPage.RowFor(reasonA)).ToContainTextAsync("Approved");
        var rowB = AppointmentsPage.RowFor(reasonB);
        await Expect(rowB).ToContainTextAsync("Pending");
        await Expect(rowB).Not.ToContainTextAsync("Approved");
    }

    [Test, Description("TC-18: Cancel a pending appointment")]
    public async Task TC18_StaffCanCancelPendingAppointment()
    {
        string reason = TestData.Reason("TC-18");

        await CreatePendingAppointmentAsync(DateHelper.Format(DateHelper.NextMonday()), DateHelper.RandomTime(), reason);
        await LoginAsStaffAsync();

        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.CancelAppointmentAsync(reason);

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment cancelled.");
        await Expect(AppointmentsPage.RowFor(reason)).ToContainTextAsync("Cancelled");
    }

    [Test, Description("TC-19: Cancel an approved appointment")]
    public async Task TC19_StaffCanCancelApprovedAppointment()
    {
        string reason = TestData.Reason("TC-19");

        await CreatePendingAppointmentAsync(DateHelper.Format(DateHelper.RandomMonday()), DateHelper.RandomTime(), reason);
        await LoginAsStaffAsync();
        await ApproveAppointmentAsync(reason);

        await AppointmentsPage.CancelAppointmentAsync(reason);

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment cancelled.");
        await Expect(AppointmentsPage.RowFor(reason)).ToContainTextAsync("Cancelled");
    }

    [Test, Description("TC-20: Cancel an already cancelled appointment")]
    public async Task TC20_CancelledAppointmentCannotBeCancelledAgain()
    {
        string reason = TestData.Reason("TC-20");

        // Precondition: a Cancelled appointment exists
        await CreatePendingAppointmentAsync(DateHelper.Format(DateHelper.NextMonday()), DateHelper.RandomTime(), reason);
        await LoginAsStaffAsync();
        await AppointmentsPage.GoToAsync();
        string appointmentId = await AppointmentsPage.GetAppointmentIdAsync(reason);
        await AppointmentsPage.CancelAppointmentAsync(reason);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment cancelled.");

        // Steps: open the cancel page by its address and confirm
        await AppointmentsPage.GoToCancelAsync(appointmentId);
        await AppointmentsPage.ConfirmCancelAsync();

        await Expect(Page.Locator(".alert-danger"))
            .ToContainTextAsync("Only pending or approved appointments can be cancelled.");
        await Expect(AppointmentsPage.RowFor(reason)).ToContainTextAsync("Cancelled");
    }
}
