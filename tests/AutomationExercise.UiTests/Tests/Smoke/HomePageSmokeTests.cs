using AutomationExercise.UiTests.Fixtures;
using AutomationExercise.UiTests.Pages;

namespace AutomationExercise.UiTests.Tests.Smoke;

[TestFixture]
public sealed class HomePageSmokeTests : UiTestBase
{
    [Test]
    [Category("Smoke")]
    public async Task HomePage_ShowsStorefrontIntroduction()
    {
        var homePage = new HomePage(Page, Configuration.BaseUrl);

        await homePage.OpenAsync();

        Assert.That(await homePage.IsLoadedAsync(), Is.True,
            "The home page introduction should be visible.");
    }
}
