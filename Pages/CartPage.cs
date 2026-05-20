using Microsoft.Playwright;

namespace PlaywrightReqnRoll.Pages;

public sealed class CartPage : BasePage
{
    public CartPage(IPage page) : base(page) { }

    public Task<bool> HasItemAsync(string name) =>
        Page.Locator(".cart_item", new() { HasTextString = name }).CountAsync().ContinueWith(t => t.Result > 0);
}
