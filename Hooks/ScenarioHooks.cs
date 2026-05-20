using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightReqnRoll.Drivers;
using Reqnroll;

namespace PlaywrightReqnRoll.Hooks;

[Binding]
public sealed class ScenarioHooks
{
    private readonly PlaywrightDriver _driver;
    private readonly ScenarioContext _scenario;

    public ScenarioHooks(PlaywrightDriver driver, ScenarioContext scenario)
    {
        _driver = driver;
        _scenario = scenario;
    }

    [BeforeScenario]
    public async Task LaunchBrowser()
    {
        await _driver.StartAsync();
    }

    [AfterScenario]
    public async Task CaptureAndTearDown()
    {
        if (_scenario.TestError is not null && _driver.Page is not null)
        {
            var path = Path.Combine(
                AppContext.BaseDirectory,
                "screenshots",
                $"{_scenario.ScenarioInfo.Title}-{DateTime.UtcNow:yyyyMMddHHmmss}.png".Replace(' ', '_'));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await _driver.Page.ScreenshotAsync(new PageScreenshotOptions { Path = path, FullPage = true });
            TestContext.AddTestAttachment(path);
        }

        await _driver.DisposeAsync();
    }
}
