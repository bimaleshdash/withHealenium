# withHealenium

A minimal .NET 8 (C#) workspace demonstrating Selenium + Healenium self-healing capabilities.

This sample contains a simple xUnit test that navigates to https://www.reddit.com using a remote Selenium WebDriver and includes a Healenium capability to enable self-healing behavior.

## What's included

- `tests/withHealenium.Tests` - xUnit test project with a sample test (`RedditTest`) that checks the page title contains "Reddit".
- `docker-compose.yml` - starts a Selenium standalone Chrome container and a Healenium container.

## Prerequisites

- Docker / Docker Compose
- .NET 8 SDK

## How to run

1. Start Docker Compose:

```bash
docker-compose up -d
```

2. Run tests (optionally set `SELENIUM_URL` to the hub URL):

```bash
export SELENIUM_URL=http://localhost:4444/wd/hub
dotnet test ./tests/withHealenium.Tests -v minimal
```

3. Teardown:

```bash
docker-compose down
```

## Healenium notes

Healenium provides self-healing locator functionality by acting as a proxy (or integration point) between the test code and the Selenium Grid. In this sample, the test uses a capability (`healenium: true`). Depending on the Healenium server version, additional configuration may be required. If you need to use a specific Healenium client or SDK in C#, add the package and update the test accordingly.

## GitHub Actions (optional)

A basic CI workflow can be added to launch `docker-compose up -d` and run `dotnet test`. The workspace includes a sample workflow file under `.github/workflows` (optional).

## Tips

- If your Healenium server is on a different host/port, set `HEALENIUM_HOST` and `SELENIUM_URL` accordingly.
- For local debugging, the `Selenium.WebDriver.ChromeDriver` package is included so you can run tests against your local Chrome.
 
## Demo tests included

- `RedditTest` - Original sample test which navigates to Reddit and checks the page title.
- `HealeniumHealingTest` - Demonstrates Remote/local driver creation and a small simulated healing fallback. The test will:
	- Use the `HEALENIUM_URL` (via `SELENIUM_URL`) for remote driver when available 
	- Demonstrate a simulated failing locator and fallback to a correct locator

- `SearchTest` - Runs a DuckDuckGo search for the phrase "How quality can be improved" and verifies the page title contains the query and at least one result link.

To run only the demo tests use:
```bash
dotnet test ./tests/withHealenium.Tests -v minimal --filter FullyQualifiedName~WithHealenium.Tests.HealeniumHealingTest
```

To run only the SearchTest (searches for "How quality can be improved") use:
```bash
dotnet test ./tests/withHealenium.Tests -v minimal --filter FullyQualifiedName~WithHealenium.Tests.SearchTest
```

### Demo page and Healenium healing demo

To run the Healenium register/heal demo we provided, start the static test server (it's included in docker-compose) and then run the test using the grid/Healenium (or locally with ChromeDriver):

Start docker services:
```bash
docker-compose up -d
```

Run the healing demo test:
```bash
export SELENIUM_URL=http://localhost:4444/wd/hub
export TESTPAGE_URL=http://localhost:8081/index.html
dotnet test ./tests/withHealenium.Tests -v minimal --filter FullyQualifiedName~WithHealenium.Tests.HealeniumHealingDemo
```

Notes:
- `HealeniumHealingDemo` attempts to register a locator by finding the element and then renaming the DOM id via JavaScript. If Healenium is running and correctly configured, the second lookup using the old locator should be healed by the server and succeed; otherwise the test will fall back to the new id.

If you want to intentionally test Healenium healing, ensure Healenium+Selenium Grid is up and `SELENIUM_URL` points at the grid hub, then run the tests above.

## Troubleshooting and notes
- If Cocoa's ChromeDriver isn't compatible with your installed Chrome version, either update the `Selenium.WebDriver.ChromeDriver` package version or use a remote Selenium Grid with compatible Chrome.
- If `dotnet test` reports `command not found`, ensure .NET 8 SDK is installed and `dotnet` is in your PATH. On macOS you can install it from https://dotnet.microsoft.com.

