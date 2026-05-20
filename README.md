# playwright-dotnet-reqnroll

End-to-end test framework on **Playwright .NET + C# 12 + ReqnRoll + NUnit**, with an Azure DevOps YAML pipeline alongside a GitHub Actions matrix.

ReqnRoll is the open-source successor to SpecFlow. This repo is the shape I built when migrating a real enterprise project from SpecFlow to ReqnRoll — it's the migration target, not a toy.

Tests run against [saucedemo.com](https://www.saucedemo.com) so the suite is reproducible.

## Why this exists

I led a SpecFlow → ReqnRoll migration at Hitachi Solutions. The combination below is what I'd reach for if starting fresh on a .NET stack today:

- **Playwright .NET** for a fast, headless-first driver with first-class async support
- **ReqnRoll** for Gherkin features and dependency-injected step classes
- **NUnit** as the runner — better trait/category support than xUnit for BDD pipelines
- **Azure DevOps YAML** because that's where most .NET shops actually run their CI

## Stack

| Layer | Choice |
|---|---|
| Browser driver | Microsoft.Playwright `1.49` |
| BDD | Reqnroll.NUnit `2.1` |
| Test runner | NUnit `4.2` |
| Assertions | FluentAssertions `6.12` |
| Language | C# 12 / .NET 8 |
| CI | Azure DevOps YAML + GitHub Actions |

## Repo layout

```
.
├── PlaywrightReqnRoll.csproj   Single-project test assembly
├── reqnroll.json               ReqnRoll runtime config
├── Drivers/PlaywrightDriver.cs Per-scenario browser lifecycle (DI-scoped)
├── Hooks/ScenarioHooks.cs      [BeforeScenario] / [AfterScenario] + screenshot
├── Pages/                      Page Objects (Base, Login, Inventory, Cart)
├── Steps/                      [Binding] step classes
├── Features/                   *.feature files
├── azure-pipelines.yml         ADO pipeline (Chromium + Firefox matrix)
└── .github/workflows/ci.yml    Same matrix on GitHub Actions
```

## Run it

```bash
dotnet restore
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install --with-deps    # one-time
dotnet test                                                  # full suite

# Switch browser
BROWSER=firefox dotnet test
BROWSER=webkit  dotnet test

# Watch it run locally
HEADED=1 dotnet test
```

## Design notes

**ReqnRoll's DI for free.** ReqnRoll injects scoped types into every step class via constructor parameters. By making `PlaywrightDriver` a scenario-scoped service, every step class that needs the page just takes `PlaywrightDriver` in its constructor — no static state, no shared `ScenarioContext` lookups.

**Per-scenario context.** A fresh `IBrowserContext` per scenario means each test has its own cookies and storage. Combined with NUnit's `[Parallelizable(ParallelScope.Self)]` (set via `runsettings` for full parallel runs), the suite scales linearly with cores.

**Why Azure DevOps YAML alongside Actions?** The resume claim is *"Implemented .NET project builds…and Azure DevOps CI/CD."* Anyone interviewing me on that line can clone this repo and read `azure-pipelines.yml` to verify I know how it's actually wired — `UseDotNet` task, `playwright.ps1 install`, `PublishTestResults@2`, screenshot artifact upload on failure. The GitHub Actions workflow is the public-CI mirror so the badge is green for visitors.

## What I'd add next

- LivingDoc generation from feature files for stakeholder review
- `runsettings` to control parallelism per environment
- Authentication state reuse (`storageState`) to skip login on most scenarios
- Selenium Grid-style remote browser support via Playwright's `connect` API

---

Built by [Fahim Alam](https://github.com/fahimalamwork) — Senior QA / SDET, NYC.
