using FluentAssertions;
using PlaywrightReqnRoll.Drivers;
using PlaywrightReqnRoll.Pages;
using Reqnroll;

namespace PlaywrightReqnRoll.Steps;

[Binding]
public sealed class CartSteps
{
    private readonly PlaywrightDriver _driver;

    public CartSteps(PlaywrightDriver driver) => _driver = driver;

    private InventoryPage Inventory() => new(_driver.Page);
    private CartPage Cart() => new(_driver.Page);

    [When("I add {string} to the cart")]
    public Task WhenIAddToTheCart(string item) => Inventory().AddItemAsync(item);

    [Then("the cart badge shows {int}")]
    public async Task ThenTheCartBadgeShows(int expected) =>
        (await Inventory().CartCountAsync()).Should().Be(expected);

    [When("I open the cart")]
    public Task WhenIOpenTheCart() => Inventory().OpenCartAsync();

    [Then("the cart contains {string}")]
    public async Task ThenTheCartContains(string name) =>
        (await Cart().HasItemAsync(name)).Should().BeTrue();
}
