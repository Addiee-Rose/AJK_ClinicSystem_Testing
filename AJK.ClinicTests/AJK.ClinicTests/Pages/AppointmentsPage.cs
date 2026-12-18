using Microsoft.Playwright;

namespace AJK.ClinicTests.Pages;

public class AppointmentsPage : BasePage
{
    private ILocator ConfirmCancelButton => Page.GetByRole(AriaRole.Button, new() { Name = "Yes, cancel it" });

    public AppointmentsPage(IPage page) : base(page) { }

    public async Task GoToAsync()
    {
        await GoToPathAsync("/Appointments");
    }

    // Finds the table row that contains the given reason text
    public ILocator RowFor(string reason)
    {
        return Page.Locator("tr").Filter(new() { HasText = reason });
    }

    public async Task ClickApproveAsync(string reason)
    {
        await RowFor(reason).GetByRole(AriaRole.Button, new() { Name = "Approve" }).ClickAsync();
    }

    public async Task ClickRescheduleAsync(string reason)
    {
        await RowFor(reason).GetByRole(AriaRole.Link, new() { Name = "Reschedule" }).ClickAsync();
    }

    // Doctor only: the "Record Consultation" button shows on Approved appointments
    public async Task ClickAddRecordAsync(string reason)
    {
        await RowFor(reason).GetByRole(AriaRole.Link, new() { Name = "Record Consultation" }).ClickAsync();
    }

    // Opens the cancel page of the row and confirms
    public async Task CancelAppointmentAsync(string reason)
    {
        await RowFor(reason).GetByRole(AriaRole.Link, new() { Name = "Cancel" }).ClickAsync();
        await ConfirmCancelAsync();
    }

    public async Task GoToCancelAsync(string appointmentId)
    {
        await GoToPathAsync("/Appointments/Cancel/" + appointmentId);
    }

    public async Task ConfirmCancelAsync()
    {
        await ConfirmCancelButton.ClickAsync();
    }

    // The Details link ends with the appointment id, for example /Appointments/Details/15
    public async Task<string> GetAppointmentIdAsync(string reason)
    {
        string? href = await RowFor(reason).GetByTitle("Details").GetAttributeAsync("href");
        return href!.Split('/').Last();
    }

    public async Task GoToRescheduleAsync(string appointmentId)
    {
        await GoToPathAsync("/Appointments/Reschedule/" + appointmentId);
    }
}