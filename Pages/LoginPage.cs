using Microsoft.Playwright;

namespace PlaywrightReqnRoll.Pages;

public sealed class LoginPage : BasePage
{
    private ILocator Username => Page.Locator("[data-test='username']");
    private ILocator Password => Page.Locator("[data-test='password']");
    private ILocator Submit   => Page.Locator("[data-test='login-button']");
    private ILocator Error    => Page.Locator("[data-test='error']");

    public LoginPage(IPage page) : base(page) { }

    public Task OpenAsync() => GotoAsync("/");

    public async Task LoginAsync(string user, string pass)
    {
        if (!string.IsNullOrEmpty(user)) await Username.FillAsync(user);
        if (!string.IsNullOrEmpty(pass)) await Password.FillAsync(pass);
        await Submit.ClickAsync();
    }

    public Task<string> ErrorTextAsync() => Error.InnerTextAsync();
}
