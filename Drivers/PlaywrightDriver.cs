using Microsoft.Playwright;

namespace PlaywrightReqnRoll.Drivers;

/// <summary>
/// Per-scenario Playwright lifecycle. One <see cref="IPlaywright"/> instance per
/// scenario, a fresh <see cref="IBrowserContext"/> so cookies and storage never leak.
/// </summary>
public sealed class PlaywrightDriver : IAsyncDisposable
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    public IBrowserContext Context { get; private set; } = null!;
    public IPage Page { get; private set; } = null!;

    public string BaseUrl { get; } =
        Environment.GetEnvironmentVariable("BASE_URL") ?? "https://www.saucedemo.com";

    public async Task StartAsync()
    {
        _playwright = await Playwright.CreateAsync();

        var browserName = Environment.GetEnvironmentVariable("BROWSER")?.ToLowerInvariant() ?? "chromium";
        var headless = (Environment.GetEnvironmentVariable("HEADED") ?? "0") != "1";

        _browser = browserName switch
        {
            "firefox" => await _playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions { Headless = headless }),
            "webkit"  => await _playwright.Webkit.LaunchAsync(new BrowserTypeLaunchOptions { Headless = headless }),
            _         => await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = headless }),
        };

        Context = await _browser.NewContextAsync(new BrowserNewContextOptions { BaseURL = BaseUrl });
        Page = await Context.NewPageAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (Context is not null) await Context.CloseAsync();
        if (_browser is not null) await _browser.CloseAsync();
        _playwright?.Dispose();
    }
}
