using Microsoft.Playwright;

namespace AutomationExercise.UiTests.Components;

public sealed class StorefrontHeader(IPage page)
{
    public ILocator HomeLink => page.GetByRole(AriaRole.Link, new() { Name = "Home" });
    public ILocator ProductsLink => page.GetByRole(AriaRole.Link, new() { Name = "Products" });
    public ILocator CartLink => page.GetByRole(AriaRole.Link, new() { Name = "Cart" });
    public ILocator SignupLoginLink => page.GetByRole(AriaRole.Link, new() { Name = "Signup / Login" });
    public ILocator ContactUsLink => page.GetByRole(AriaRole.Link, new() { Name = "Contact us" });
}
