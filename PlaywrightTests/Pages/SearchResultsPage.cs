
using System.Diagnostics;
using Microsoft.Playwright;


namespace Wtw.Ict.PlaywrightTests.Pages;

public class SearchResultsPage : BasePage
{
    private readonly IPage _page;

    public SearchResultsPage(IPage page) : base(page)
    {
        _page = page;
    }


    //Locator Propertiess
    private ILocator SearchPageContainer => _page.Locator("section.search-wrapper");
    private ILocator SearchResult => _page.Locator(".CoveoQuerySummary");
    private ILocator SelectedSortOption(string sortName) =>
        _page.Locator($".CoveoSort[data-caption='{sortName}'] span[role='radio'][aria-checked='true']");

    private ILocator SortOption(string sortName) => _page.Locator($".CoveoSort[data-caption='{sortName}']");
    private ILocator FillterBy(string filterName) =>
       _page.Locator($".coveo-facet-value-checkbox[role='button'][aria-label*='Inclusion filter on {filterName}']");
    private ILocator AppliedFiltered(string filterName) =>
       _page.Locator($"div.coveo-facet-breadcrumb-value[aria-label*='{filterName}']");

    private ILocator SearchResultLinks => _page.Locator("a.CoveoResultLink[href]");

    public async Task<bool> IsSearchPageLoaded()
    {
        await WaitForVisibleAsync(SearchPageContainer);
        return await SearchPageContainer.IsVisibleAsync();
    }
    public async Task<string> GetSearchPageTitleAsync()
    {
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        return await _page.TitleAsync();
    }

    public async Task<string> VerifySearchResultPageAsync()
    {
        await WaitForVisibleAsync(SearchResult);
        return await SearchResult.InnerTextAsync();
    }

    public async Task SortByDateAsync(string sortOption)
    {
        // Skip if already sorted by given sortName(eg: Date)
        if (await IsSortedByAsync(sortOption))
            return;

        // Apply the requested sort option
        await SortOption(sortOption).ClickAsync();
        await WaitForVisibleAsync(SelectedSortOption(sortOption));
    }

    public async Task<bool> IsSortedByAsync(string sortOption)
    {
        return await SelectedSortOption(sortOption).IsVisibleAsync();
    }

    public async Task FilterByContentTypeAsync(string filterOption)
    {
        await FillterBy(filterOption).ClickAsync();
        //wait for apllied filter to be visible
        await WaitForVisibleAsync(AppliedFiltered(filterOption));
    }

    public async Task<bool> IsFilterAppliedAsync(string filterOption)
    {
        return await AppliedFiltered(filterOption).IsVisibleAsync();
    }

    public async Task<bool> AreSearchResultLinksValidAsync(string expectedPrefix)
    {
        //get list of all search result's links and
        //iterate through each to match the url prefix,case insensitvely
        var hrefs = await SearchResultLinks.EvaluateAllAsync<string[]>(
            "elements=> elements.map(e=>e.href)"
        );
        foreach (var href in hrefs)
        {

            if (string.IsNullOrEmpty(href) ||
               !href.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
            {

                return false;
            }
        }
        return true;
    }
}
