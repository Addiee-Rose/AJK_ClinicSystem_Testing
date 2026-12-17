using AJK.ClinicTests.Utils;
using AJK.ClinicTests.Pages;

namespace AJK.ClinicTests.Tests.Rescheduling;

[TestFixture]
[Category("regression")]
public class RescheduleTests : BaseTest
{
    [Test, Category("smoke"), Description("TC-01: Reschedule a pending appointment")]
    public async Task TC01_StaffCanReschedulePendingAppointment()
    {
        string reason = "TC-01 test " + Guid.NewGuid().ToString("N")[..8];
        string oldDate = DateHelper.NextMonday().ToString("yyyy-MM-dd");
        string newDate = DateHelper.NextMonday(1).ToString("yyyy-MM-dd");

        await CreatePendingAppointmentAsync(oldDate, "09:00", reason);
        await LoginAsStaffAsync();

        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.ClickRescheduleAsync(reason);
        await new ReschedulePage(Page).SaveNewScheduleAsync(newDate, "10:00");

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment rescheduled.");
        var row = AppointmentsPage.RowFor(reason);
        await Expect(row).ToContainTextAsync(newDate);
        await Expect(row).ToContainTextAsync("10:00");
        await Expect(row).ToContainTextAsync("Pending");
        await Expect(row).Not.ToContainTextAsync(oldDate);
    }

    [Test, Description("TC-02: Reschedule an approved appointment")]
    public async Task TC02_StaffCanRescheduleApprovedAppointment()
    {
        string reason = "TC-02 test " + Guid.NewGuid().ToString("N")[..8];
        DateTime firstMonday = DateHelper.RandomMonday();
        string oldDate = DateHelper.Format(firstMonday);
        string newDate = DateHelper.Format(firstMonday.AddDays(7));
        string oldTime = DateHelper.RandomTime();
        string newTime = DateHelper.RandomTime();

        await CreatePendingAppointmentAsync(oldDate, oldTime, reason);
        await LoginAsStaffAsync();
        await ApproveAppointmentAsync(reason);

        await AppointmentsPage.ClickRescheduleAsync(reason);
        await new ReschedulePage(Page).SaveNewScheduleAsync(newDate, newTime);

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment rescheduled.");
        var row = AppointmentsPage.RowFor(reason);
        await Expect(row).ToContainTextAsync(newDate);
        await Expect(row).ToContainTextAsync(newTime);
        await Expect(row).ToContainTextAsync("Approved");
        await Expect(row).Not.ToContainTextAsync(oldDate);
    }

    [Test, Description("TC-03: Reschedule to a day the doctor is unavailable")]
    public async Task TC03_RescheduleToUnavailableDayIsRejected()
    {
        string reason = "TC-03 test " + Guid.NewGuid().ToString("N")[..8];
        string oldDate = DateHelper.NextMonday().ToString("yyyy-MM-dd");
        string oldTime = DateHelper.RandomTime();
        string tuesday = DateHelper.NextDay(DayOfWeek.Tuesday).ToString("yyyy-MM-dd");

        await CreatePendingAppointmentAsync(oldDate, oldTime, reason);
        await LoginAsStaffAsync();

        await AppointmentsPage.GoToAsync();
        await AppointmentsPage.ClickRescheduleAsync(reason);
        await new ReschedulePage(Page).SaveNewScheduleAsync(tuesday, "10:00");

        // The error is shown on the reschedule form
        await Expect(Page.Locator(".validation-summary-errors"))
            .ToContainTextAsync("The doctor is not available on");

        // The appointment keeps its old date and time
        await AppointmentsPage.GoToAsync();
        var row = AppointmentsPage.RowFor(reason);
        await Expect(row).ToContainTextAsync(oldDate);
        await Expect(row).ToContainTextAsync(oldTime);
        await Expect(row).Not.ToContainTextAsync(tuesday);
    }

    [Test, Description("TC-04: Reschedule to an already approved slot")]
    public async Task TC04_RescheduleToApprovedSlotIsRejected()
    {
        string reasonA = "TC-04 first " + Guid.NewGuid().ToString("N")[..8];
        string reasonB = "TC-04 second " + Guid.NewGuid().ToString("N")[..8];
        string date = DateHelper.Format(DateHelper.RandomMonday());
        string timeA = DateHelper.RandomTime();
        string timeB = DateHelper.AddMinutes(timeA, 30);

        await CreatePendingAppointmentAsync(date, timeA, reasonA);
        await CreatePendingAppointmentAsync(date, timeB, reasonB);

        await LoginAsStaffAsync();
        await ApproveAppointmentAsync(reasonA);
        await ApproveAppointmentAsync(reasonB);

        // Try to move the second appointment onto the first one's time
        await AppointmentsPage.ClickRescheduleAsync(reasonB);
        await new ReschedulePage(Page).SaveNewScheduleAsync(date, timeA);

        await Expect(Page.Locator(".validation-summary-errors"))
            .ToContainTextAsync("already has an approved appointment");

        // The second appointment is unchanged
        await AppointmentsPage.GoToAsync();
        var rowB = AppointmentsPage.RowFor(reasonB);
        await Expect(rowB).ToContainTextAsync(timeB);
        await Expect(rowB).Not.ToContainTextAsync(timeA);
    }

    [Test, Description("TC-05: Reschedule a cancelled appointment")]
    public async Task TC05_RescheduleCancelledAppointmentIsRejected()
    {
        string reason = "TC-05 test " + Guid.NewGuid().ToString("N")[..8];
        string date = DateHelper.NextMonday().ToString("yyyy-MM-dd");
        string time = DateHelper.RandomTime();

        await CreatePendingAppointmentAsync(date, time, reason);
        await LoginAsStaffAsync();

        await AppointmentsPage.GoToAsync();
        string appointmentId = await AppointmentsPage.GetAppointmentIdAsync(reason);
        await AppointmentsPage.CancelAppointmentAsync(reason);
        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("Appointment cancelled.");

        // The Reschedule button is hidden for cancelled appointments, so we open the page by its address
        await AppointmentsPage.GoToRescheduleAsync(appointmentId);

        await Expect(Page.Locator(".alert-danger"))
            .ToContainTextAsync("Only pending or approved appointments can be rescheduled.");

        var row = AppointmentsPage.RowFor(reason);
        await Expect(row).ToContainTextAsync("Cancelled");
        await Expect(row).ToContainTextAsync(date);
        await Expect(row).ToContainTextAsync(time);
    }
}
