using Microsoft.Playwright;

namespace AJK.ClinicTests.Pages;

public class LoginPage : BasePage
{
    private ILocator EmailInput => Page.Locator("#Email");
    private ILocator PasswordInput => Page.Locator("#Password");
    private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    private ILocator LogoutButton => Page.GetByRole(AriaRole.Button, new() { Name = "Logout" });

    public LoginPage(IPage page) : base(page) { }

    public async Task GoToAsync()
    {
        await GoToPathAsync("/Account/Login");
    }

    public async Task LoginAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task LogoutAsync()
    {
        await LogoutButton.ClickAsync();
    }
}
