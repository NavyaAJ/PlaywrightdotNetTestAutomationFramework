using Reqnroll;
using Wtw.Ict.PlaywrightTests.Pages;

namespace Wtw.Ict.PlaywrightTests.StepDefinitions;

[Binding]

public class IctSearchSteps
{

   private readonly IctHomePage _homePage;
   private readonly SearchResultsPage _searchResultPage;
   private const string BaseUrl = "https://www.wtwco.com";
   private const string IctPath = "/ICT";
   public IctSearchSteps(IctHomePage homePage, SearchResultsPage searchResultsPage)
   {
      _homePage = homePage;
      _searchResultPage = searchResultsPage;

   }

   [Given("I navigate to the WTW ICT homepage")]
   public async Task GivenINavigateToTheWTWICTHomePage()
   {
      var ictURL = $"{BaseUrl}{IctPath}";
      await _homePage.LaunchAsync(ictURL);
      var title = await _homePage.GetHomePageTitleAsync();

      Assert.That(await _homePage.IsHomePageLoaded(), Is.True,
      $"Home Page did not load as expected, and the current page's title is'{title}'");
   }

   [When("I change the location and language from the top-left corenr to (.*) and (.*) under the region (.*)")]
   public async Task WhenIChangeTheLocationAndLanguage(string location, string language, string region)
   {
      await _homePage.ChangeLocationAndLanguageAsync(region, location, language);
   }

   [Then("the selected location and language is updated corresponding to (.*)")]
   public async Task ThenTheSelectedLocatinAndLanguageISUpdatedTo(string locale)
   {
      Assert.That(await _homePage.VerifyLocale(locale), Is.True,
      $"Expected Location and language was not displayed in after the Location Language selection");
   }

   [When("I search for (.*)")]
   public async Task WhenISearchFor(string searchTerm)
   {
      await _homePage.SearchAsync(searchTerm);
   }

   [Then("I should be able to see results for (.*)")]
   public async Task ThenIShouldbeOnTheSearchPage(string searchTerm)
   {
      var title = await _searchResultPage.GetSearchPageTitleAsync();
      Assert.That(await _searchResultPage.IsSearchPageLoaded(), Is.True,
      $"Search Page did not load as expected, page title is '{title}'");

      var content = await _searchResultPage.VerifySearchResultPageAsync();

      Assert.That(content, Does.Contain("Results"));
      Assert.That(content, Does.Contain(searchTerm));
   }

   [Then("the results should be sorted by (.*)")]
   public async Task ThenTheResultsShouldBeSortedByDate(string sortOption)
   {
      await _searchResultPage.SortByDateAsync(sortOption);
      Assert.That(await _searchResultPage.IsSortedByAsync(sortOption),
            Is.True,
            $"Sort by '{sortOption}' was not applied.");
   }

   [When("I filter the content type by (.*)")]
   public async Task ThenIFilterContentTypeBy(string filterOption)
   {
      await _searchResultPage.FilterByContentTypeAsync(filterOption);
      Assert.That(await _searchResultPage.IsFilterAppliedAsync(filterOption),
            Is.True,
            "Filter was not applied correctly.");
   }

   [Then("each (.*) should display a link starting with WTW website base URL and (.*)")]
   public async Task EachArticleShoulDisplayLinkStartingWithWTWWebsiteBaseUrl(string contentType, string locale)
   {
      var expectedUrlPrefix = $"{BaseUrl}/{locale}/";
      Assert.That(await _searchResultPage.AreSearchResultLinksValidAsync(expectedUrlPrefix),
               Is.True,
               $"One or more {contentType} Links did not start with {expectedUrlPrefix}");
   }

}