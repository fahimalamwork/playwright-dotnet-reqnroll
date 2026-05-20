using FluentAssertions;
using PlaywrightReqnRoll.Drivers;
using PlaywrightReqnRoll.Pages;
using Reqnroll;

namespace PlaywrightReqnRoll.Steps;

[Binding]
public sealed class LoginSteps
{
    private readonly PlaywrightDriver _driver;
    private LoginPage _login = null!;

    public LoginSteps(PlaywrightDriver driver) => _driver = driver;

    [Given("I am on the login page")]
    public async Task GivenIAmOnTheLoginPage()
    {
        _login = new LoginPage(_driver.Page);
        await _login.OpenAsync();
    }

    [When("I sign in as {string} with password {string}")]
    public Task WhenISignInAsWithPassword(string user, string pass) =>
        _login.LoginAsync(user, pass);

    [Then("I see the inventory page")]
    public async Task ThenISeeTheInventoryPage()
    {
        var inventory = new InventoryPage(_driver.Page);
        (await inventory.IsLoadedAsync()).Should().BeTrue();
    }

    [Then("I see the error message {string}")]
    public async Task ThenISeeTheErrorMessage(string expected)
    {
        var actual = await _login.ErrorTextAsync();
        actual.Should().Contain(expected);
    }
}
