using Microsoft.Playwright;

namespace AJK.ClinicTests.Pages;

public class RequestAppointmentPage : BasePage
{
    private ILocator DoctorDropdown => Page.Locator("#DoctorId");
    private ILocator DoctorOptions => Page.Locator("#DoctorId option");
    private ILocator DateInput => Page.Locator("#AppointmentDate");
    private ILocator TimeInput => Page.Locator("#AppointmentTime");
    private ILocator ReasonInput => Page.Locator("#Reason");
    private ILocator SendButton => Page.GetByRole(AriaRole.Button, new() { Name = "Send request" });

    public RequestAppointmentPage(IPage page) : base(page) { }

    public async Task GoToAsync()
    {
        await GoToPathAsync("/Appointments/Create");
    }

    public async Task SendRequestAsync(string doctorName, string date, string time, string reason)
    {
        // Find the dropdown option that contains the doctor's name
        var option = DoctorOptions.Filter(new() { HasText = doctorName });
        string? doctorValue = await option.First.GetAttributeAsync("value");

        await DoctorDropdown.SelectOptionAsync(doctorValue!);
        await DateInput.FillAsync(date);
        await TimeInput.FillAsync(time);
        await ReasonInput.FillAsync(reason);
        await SendButton.ClickAsync();
    }
}
