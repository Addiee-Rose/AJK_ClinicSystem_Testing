using Microsoft.Playwright;
using AJK.ClinicTests.Utils;

namespace AJK.ClinicTests.Pages;

public class PatientsPage : BasePage
{
    private ILocator EmailInput => Page.Locator("#Email");
    private ILocator PasswordInput => Page.Locator("#Password");
    private ILocator ConfirmPasswordInput => Page.Locator("#ConfirmPassword");
    private ILocator FullNameInput => Page.Locator("#FullName");
    private ILocator BirthDateInput => Page.Locator("#BirthDate");
    private ILocator GenderDropdown => Page.Locator("#GenderId");
    private ILocator ContactNumberInput => Page.Locator("#ContactNumber");
    private ILocator AddressInput => Page.Locator("#Address");
    private ILocator SavePatientButton => Page.GetByRole(AriaRole.Button, new() { Name = "Save patient" });
    private ILocator SaveChangesButton => Page.GetByRole(AriaRole.Button, new() { Name = "Save changes" });
    private ILocator ConfirmDeleteButton => Page.GetByRole(AriaRole.Button, new() { Name = "Yes, delete" });

    public PatientsPage(IPage page) : base(page) { }

    public async Task GoToAsync()
    {
        await GoToPathAsync("/Patients");
    }

    public async Task GoToCreateAsync()
    {
        await GoToPathAsync("/Patients/Create");
    }

    // Finds the table row that contains the given patient name
    public ILocator RowFor(string fullName)
    {
        return Page.Locator("tr").Filter(new() { HasText = fullName });
    }

    // Fills the "Add Patient" form and saves it
    public async Task CreatePatientAsync(PatientData patient)
    {
        await EmailInput.FillAsync(patient.Email);
        await PasswordInput.FillAsync(patient.Password);
        await ConfirmPasswordInput.FillAsync(patient.Password);
        await FullNameInput.FillAsync(patient.FullName);
        await BirthDateInput.FillAsync(patient.BirthDate);
        await GenderDropdown.SelectOptionAsync(patient.Gender);
        await ContactNumberInput.FillAsync(patient.ContactNumber);
        await AddressInput.FillAsync(patient.Address);
        await SavePatientButton.ClickAsync();
    }

    public async Task ClickEditAsync(string fullName)
    {
        await RowFor(fullName).GetByTitle("Edit").ClickAsync();
    }

    public async Task ClickDetailsAsync(string fullName)
    {
        await RowFor(fullName).GetByTitle("Details").ClickAsync();
    }

    // Fills the "Edit patient" form and saves it
    public async Task SaveEditAsync(string fullName, string birthDate, string gender, string contactNumber, string address)
    {
        await FullNameInput.FillAsync(fullName);
        await BirthDateInput.FillAsync(birthDate);
        await GenderDropdown.SelectOptionAsync(gender);
        await ContactNumberInput.FillAsync(contactNumber);
        await AddressInput.FillAsync(address);
        await SaveChangesButton.ClickAsync();
    }

    // Opens the delete page of the row and confirms
    public async Task DeletePatientAsync(string fullName)
    {
        await RowFor(fullName).GetByTitle("Delete").ClickAsync();
        await ConfirmDeleteButton.ClickAsync();
    }
}
