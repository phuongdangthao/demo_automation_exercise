namespace AutomationExercise.UiTests.Configuration;

public enum SupportedBrowser
{
    Chrome,
    Edge
}

public sealed record BrowserConfiguration(
    SupportedBrowser Browser,
    bool Headless,
    string BaseUrl)
{
    public const int ViewportWidth = 1920;
    public const int ViewportHeight = 1080;

    public static BrowserConfiguration FromEnvironment()
    {
        var browserValue = Environment.GetEnvironmentVariable("APP_BROWSER");
        var browser = browserValue?.Trim().ToLowerInvariant() switch
        {
            null or "" or "chrome" => SupportedBrowser.Chrome,
            "edge" => SupportedBrowser.Edge,
            var unsupported => throw new InvalidOperationException(
                $"Unsupported APP_BROWSER '{unsupported}'. Use 'chrome' or 'edge'.")
        };

        var headlessValue = Environment.GetEnvironmentVariable("APP_HEADLESS");
        var headless = headlessValue?.Trim().ToLowerInvariant() switch
        {
            null or "" or "true" => true,
            "false" => false,
            var unsupported => throw new InvalidOperationException(
                $"Unsupported APP_HEADLESS '{unsupported}'. Use 'true' or 'false'.")
        };

        var baseUrl = Environment.GetEnvironmentVariable("APP_BASE_URL")
            ?? "https://automationexercise.com";

        return new BrowserConfiguration(browser, headless, baseUrl.TrimEnd('/'));
    }

    public string BrowserChannel => Browser switch
    {
        SupportedBrowser.Chrome => "chrome",
        SupportedBrowser.Edge => "msedge",
        _ => throw new ArgumentOutOfRangeException(nameof(Browser), Browser, null)
    };
}
