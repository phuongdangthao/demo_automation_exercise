using AutomationExercise.UiTests.Configuration;
using Microsoft.Playwright;

namespace AutomationExercise.UiTests.Fixtures;

public abstract class UiTestBase
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;

    protected IPage Page { get; private set; } = null!;
    protected BrowserConfiguration Configuration { get; private set; } = null!;

    [SetUp]
    public async Task SetUpAsync()
    {
        Configuration = BrowserConfiguration.FromEnvironment();
        _playwright = await Playwright.CreateAsync();

        var browserType = _playwright.Chromium;
        _browser = await browserType.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Channel = Configuration.BrowserChannel,
            Headless = Configuration.Headless
        });

        _context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = BrowserConfiguration.ViewportWidth,
                Height = BrowserConfiguration.ViewportHeight
            }
        });

        Page = await _context.NewPageAsync();
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        if (_context is not null)
        {
            await _context.CloseAsync();
        }

        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}
