using AutomationExercise.UiTests.Components;
using Microsoft.Playwright;

namespace AutomationExercise.UiTests.Pages;

public sealed class HomePage(IPage page, string baseUrl)
{
    private ILocator Introduction => page.GetByText(
        "Full-Fledged practice website for Automation Engineers",
        new() { Exact = false });

    public StorefrontHeader Header { get; } = new(page);

    public async Task OpenAsync() => await page.GotoAsync(baseUrl);

    public async Task<bool> IsLoadedAsync() => await Introduction.IsVisibleAsync();
}
