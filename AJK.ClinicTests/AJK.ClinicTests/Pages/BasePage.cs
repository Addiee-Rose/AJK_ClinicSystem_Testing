using Microsoft.Playwright;
using AJK.ClinicTests.Utils;

namespace AJK.ClinicTests.Pages;

// Every page class inherits from this one
public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
        Page.SetDefaultTimeout(TestConfig.DefaultTimeout);
    }

    public string GetCurrentUrl()
    {
        return Page.Url;
    }

    public async Task GoToPathAsync(string path)
    {
        await Page.GotoAsync(TestConfig.BaseUrl + path);
    }

    public async Task TakeScreenshotAsync(string path)
    {
        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            FullPage = true,
            Path = path
        });
    }
}
