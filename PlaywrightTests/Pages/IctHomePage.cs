using Microsoft.Playwright;

namespace Wtw.Ict.PlaywrightTests.Pages;

public class IctHomePage : BasePage
{
    private readonly IPage _page;

    public IctHomePage(IPage page) : base(page)
    {
        _page = page;
    }

    //Locator Propertiess
    private ILocator HomeLogoLink => _page.GetByRole(AriaRole.Link,
            new() { Name = "Willis Towers Watson; Click to navigate to the homepage" });
    private ILocator AcceptCookiesButton => _page.GetByRole(AriaRole.Button,
             new() { Name = "Accept All Cookies" });
    private ILocator RegionLanguageButton => _page.Locator(
        "button[data-menu='country-selector--is-visible']:visible").First;
    private ILocator GetRegion(string region) => _page.Locator($"button[data-cdlabel='{region}']");

    private ILocator GetLocationAndLanguage(string country, string language) =>
     _page.Locator($"xpath=//tr[td[contains(normalize-space(.), '{country}')]]" +
        $"//a[contains(@class,'country-selector__languages') and contains(normalize-space(.), '{language}')]");
    private ILocator SearchIcon => _page.Locator("button[data-menu='search-menu-is-visible']");

    private ILocator SearchTitle => _page.GetByText("What can we help you find?");
    private ILocator SearchInput => _page.GetByRole(AriaRole.Combobox,
             new() { Name = "Search box" });
    private ILocator SearchButton => _page.Locator("a[aria-label='Search']");


    public async Task LaunchAsync(string url)
    {
        await _page.GotoAsync(url, new()
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 60_000
        });
        await AcceptCookieIfPresentAsync();
    }
    private async Task AcceptCookieIfPresentAsync()
    {
        if (await AcceptCookiesButton.IsVisibleAsync())
        {
            await AcceptCookiesButton.ClickAsync();
        }
    }

    public async Task<bool> IsHomePageLoaded()
    {
        await WaitForVisibleAsync(HomeLogoLink);
        return await HomeLogoLink.IsVisibleAsync();
    }

    public async Task<string> GetHomePageTitleAsync()
    {
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        return await _page.TitleAsync();
    }

    public async Task ChangeLocationAndLanguageAsync(string region, string location, string language)
    {
        if (!await RegionLanguageButton.IsVisibleAsync())
            throw new InvalidOperationException("Location /Language Selection was not visisble.");

        await RegionLanguageButton.ClickAsync();

        var regionOption = GetRegion(region);
        if (await regionOption.First.CountAsync() == 0)
            throw new InvalidOperationException($"Region not found in UI: '{region}'");

        await regionOption.First.ClickAsync();

        var locationLanguageLink = GetLocationAndLanguage(location, language);
        if (await locationLanguageLink.CountAsync() == 0)
            throw new InvalidOperationException($"Location/Language not found in the UI:'{location}/{language}'");

        await locationLanguageLink.First.ClickAsync();
    }

    public async Task<bool> VerifyLocale(string locale)
    {
        var fullText = await RegionLanguageButton.InnerTextAsync();
        var localeParts = locale.ToUpper().Split('-');
        return fullText.Contains(localeParts[0]) && fullText.Contains(localeParts[1]);

    }
    public async Task SearchAsync(string searchTerm)
    {
        //Seach button appears clickablebefore the page is fully loaded,
        //so waiting for the DOM to complete loading before clicking.

        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
  
        await WaitForVisibleAsync(SearchIcon);
        await SearchIcon.First.ClickAsync();

        await WaitForVisibleAsync(SearchInput);
        await SearchInput.FillAsync(searchTerm);

        await WaitForVisibleAsync(SearchButton);
        await SearchButton.ClickAsync();

    }
}