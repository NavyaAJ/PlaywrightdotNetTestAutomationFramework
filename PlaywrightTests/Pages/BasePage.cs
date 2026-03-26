
using Microsoft.Playwright;


namespace PlaywrightTests.Pages;

public class BasePage
{
    private readonly IPage _page;

    public BasePage(IPage page)
    {
        _page = page;
    }
    protected async Task WaitForVisibleAsync(ILocator locator, int timeout = 60000)
    {
        await locator.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeout
        });
    }
}