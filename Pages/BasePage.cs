using Microsoft.Playwright;

namespace PlaywrightReqnRoll.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page) => Page = page;

    public Task GotoAsync(string path = "/") => Page.GotoAsync(path);
    public Task<string> TitleAsync() => Page.TitleAsync();
}
