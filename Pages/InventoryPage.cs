using Microsoft.Playwright;

namespace PlaywrightReqnRoll.Pages;

public sealed class InventoryPage : BasePage
{
    private ILocator Title     => Page.Locator(".title");
    private ILocator CartLink  => Page.Locator(".shopping_cart_link");
    private ILocator CartBadge => Page.Locator(".shopping_cart_badge");

    public InventoryPage(IPage page) : base(page) { }

    public async Task<bool> IsLoadedAsync() => (await Title.InnerTextAsync()) == "Products";

    public Task AddItemAsync(string itemName)
    {
        var id = itemName.ToLowerInvariant().Replace(' ', '-');
        return Page.Locator($"[data-test='add-to-cart-{id}']").ClickAsync();
    }

    public async Task<int> CartCountAsync()
    {
        if (await CartBadge.CountAsync() == 0) return 0;
        return int.Parse(await CartBadge.InnerTextAsync());
    }

    public Task OpenCartAsync() => CartLink.ClickAsync();
}
