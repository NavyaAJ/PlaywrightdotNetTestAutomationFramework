using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;
using Reqnroll;

namespace Wtw.Ict.PlaywrightTests.Hooks;

[Binding]
public class Hooks
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;
    private IPage? _page;
    private readonly ScenarioContext _scenarioContext;
    private static ExtentReports? _extent;
    private ExtentTest? _feature;
    private ExtentTest? _scenario;

    public Hooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }
    [BeforeTestRun]
    public static void SetupExtent()
    {

        string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Reports");
        if (!Directory.Exists(reportPath))
            Directory.CreateDirectory(reportPath);

        var reporter = new ExtentSparkReporter($"{reportPath}/extent-report.html");
        _extent = new ExtentReports();
        _extent.AttachReporter(reporter);

    }
    [BeforeScenario]
    public async Task InitialisePlaywright(ScenarioContext scenarioContext)
    {
        // Initialize Extent Report nodes for test reporting
        _feature = _extent?.CreateTest(scenarioContext.ScenarioInfo.Title);
        _scenario = _feature?.CreateNode(scenarioContext.ScenarioInfo.Title);

        // Initialise playwright
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            Channel = "chrome" /// Use system Chrome browser. Remove this line to use Playwright's bundled Chromium instead
        });
        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = 1280,
                Height = 720
            }
        });
        _page = await _context.NewPageAsync();

        // Make IPage available for dependency injection in step definitions
        _scenarioContext.ScenarioContainer.RegisterInstanceAs<IPage>(_page);
    }

    [AfterStep]
    public void AfterStep(ScenarioContext scenarioContext)
    {
        var stepInfo = scenarioContext.StepContext.StepInfo;
        var stepText = $"{stepInfo.StepDefinitionType} {stepInfo.Text}";

        if (scenarioContext.TestError == null)
        {
            _scenario?.Pass(stepText);
        }
        else
        {
            _scenario?.Fail($"{stepText}\nError: {scenarioContext.TestError.Message}");
        }
    }


    [AfterScenario]
    public async Task TearDown(ScenarioContext scenarioContext)
    {
        if (scenarioContext.TestError == null)
            _scenario?.Pass("Test passed");
        else
            _scenario?.Fail(scenarioContext.TestError.Message);
        try
        {
            if (_page != null)
                await _page.CloseAsync();
            if (_context != null)
                await _context.CloseAsync();

            if (_browser != null)
                await _browser.CloseAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Teardown error: {ex}");
        }
        finally
        {
            if (_playwright is IAsyncDisposable asyncDisposable)
                await asyncDisposable.DisposeAsync();
            else
                _playwright?.Dispose();

            _page = null;
            _context = null;
            _browser = null;
            _playwright = null;
        }
        Console.WriteLine("AfterScenario teardown finished");
    }
    [AfterTestRun]
    public static void FlushExtent()
    {
        _extent?.Flush();
    }
}