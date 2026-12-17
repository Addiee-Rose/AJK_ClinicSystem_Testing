using Microsoft.Playwright;

namespace AJK.ClinicTests.Pages;

public class ConsultationPage : BasePage
{
    private ILocator DateInput => Page.Locator("#ConsultationDate");
    private ILocator DiagnosisInput => Page.Locator("#Diagnosis");
    private ILocator TreatmentNotesInput => Page.Locator("#TreatmentNotes");
    private ILocator SaveButton => Page.GetByRole(AriaRole.Button, new() { Name = "Save record" });

    public ConsultationPage(IPage page) : base(page) { }

    public async Task GoToListAsync()
    {
        await GoToPathAsync("/ConsultationRecords");
    }

    public async Task GoToCreateAsync(string appointmentId)
    {
        await GoToPathAsync("/ConsultationRecords/Create?appointmentId=" + appointmentId);
    }

    // Fills the consultation form and saves it
    public async Task SaveRecordAsync(string consultationDate, string diagnosis, string treatmentNotes)
    {
        await DateInput.FillAsync(consultationDate);
        await DiagnosisInput.FillAsync(diagnosis);
        await TreatmentNotesInput.FillAsync(treatmentNotes);
        await SaveButton.ClickAsync();
    }

    // In the records list, opens the record that has this diagnosis
    public async Task ClickDetailsAsync(string diagnosis)
    {
        await Page.Locator("tr").Filter(new() { HasText = diagnosis }).GetByTitle("Details").ClickAsync();
    }
}
