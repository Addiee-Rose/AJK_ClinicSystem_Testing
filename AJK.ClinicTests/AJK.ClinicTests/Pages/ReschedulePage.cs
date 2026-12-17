using Microsoft.Playwright;

namespace AJK.ClinicTests.Pages;

public class ReschedulePage : BasePage
{
    private ILocator DateInput => Page.Locator("#AppointmentDate");
    private ILocator TimeInput => Page.Locator("#AppointmentTime");
    private ILocator SaveButton => Page.GetByRole(AriaRole.Button, new() { Name = "Save new schedule" });

    public ReschedulePage(IPage page) : base(page) { }

    public async Task SaveNewScheduleAsync(string date, string time)
    {
        await DateInput.FillAsync(date);
        await TimeInput.FillAsync(time);
        await SaveButton.ClickAsync();
    }
}
