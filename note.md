# Quick Reference Notes (C#, Selenium, Healenium, Docker, Testing, CI)

Purpose: concise bullets on the concepts and functions you may want as quick reference while developing tests or preparing for technical discussions. No interview questions — just compact topic points.

---

## C# / .NET Essentials
- Language: C# features: classes, structs, interfaces, enums, generics, delegates, events, properties, extension methods.
- Async/await with Task and Task<T> for asynchronous operations.
- IDisposable + using pattern and IAsyncDisposable: resource cleanup.
- LINQ for querying/transforming collections (methods like Select, Where, GroupBy, Any, FirstOrDefault).
- Exception handling: try/catch/finally; create specific exceptions for clarity and use `throw` vs `throw ex` appropriately.
- Dependency Injection: constructor injection, IoC containers; prefer abstractions for testing.
- Logging: ILogger<T> pattern with scopes and structured logging.
- Unit testing: xUnit, MSTest, NUnit; test attributes, setup/teardown, fixtures, collection and test ordering.
- NuGet package management and versioning; global.json to pin SDK versions.

## Test Automation Foundations
- Test pyramid: unit tests at base, integration tests, end-to-end / UI tests at top.
- Test isolation: mock external systems, use fakes/stubs for deterministic tests.
- Test data management: fixtures, seed data, test data builders, avoid hard-coded data where possible.
- Idempotence and independence: tests should pass in any order.
- Flaky tests: capture screenshots, logs, retries (sparingly), and improve stability by eliminating timing assumptions.

## Selenium WebDriver (C# bindings)
- Key types: IWebDriver, IWebElement, By, IOptions, INavigation, ITakesScreenshot, ITargetLocator, IJavaScriptExecutor.
- Browser-specific options (ChromeOptions/FirefoxOptions) to set preferences, args, headless mode.
- RemoteWebDriver: connect to Selenium Grid or proxy; pass capabilities/ChromeOptions.
- FindElements vs FindElement: handle NoSuchElementException vs empty collection.
- Wait strategies: implicit waits (driver.Manage().Timeouts().ImplicitWait), explicit waits (WebDriverWait), fluent waits.
- Locators: id, name, className, tagName, linkText, partialLinkText, cssSelector, xpath — prefer CSS over XPath when possible for readability/performance.
- Actions & interactions: click, send keys, move to element, drag and drop, double-click, keyboard events.
- Frames, windows and alerts: SwitchTo().Frame, SwitchTo().Window, SwitchTo().Alert.
- JavaScript execution: IJavaScriptExecutor for operations not exposed in WebDriver.
- Screenshots: ITakesScreenshot for capturing images on failures.

## Locator Strategy & Robustness
- Prefer stable IDs or data-* attributes for selectors.
- Use relative selectors and avoid brittle absolute XPath paths.
- Consider element attributes and hierarchy (multiple attributes combined) to find robust selectors.
- Avoid hard waits (Thread.Sleep) — rely on explicit waits for conditions (visibility, clickable, presence).

## Page Objects & Design Patterns
- Page Object Model (POM): encapsulate page element locators and actions in page classes.
- Component objects for reusable parts shared across pages.
- Use a separate `DriverFactory`/`HealeniumDriver` to centralize driver creation/configs.
- Keep assertions in test layer, not page objects.
- SOLID principles: SRP for page objects and tests.

## Healenium (Self-healing) Overview
- Healenium is a proxying and locator-healing solution that intercepts WebDriver calls, registers locators and resolves element changes.
- Two major pieces: Healenium server (stores and provides alternative locators) and a client/proxy that captures and registers locators.
- Typical usage: run Healenium server + Selenium grid and configure tests to interact through Healenium proxy or set Healenium capability.
- Healing flow: register locator on success -> when an element is not found the server attempts to find a similar element using previously known locators and heuristics.
- Data storage options: in-memory or persistent store (DB/Healenium options).
- Consider privacy and limitations: dynamic or personalized content can make healing less deterministic.
- For C# users: rely on compatibility via capabilities or a client wrapper if available; often behavior is language-agnostic when proxying via Grid.

## Docker and Selenium Grid / Compose
- Compose services: Selenium (standalone or grid), Healenium server, optional test server (nginx), other dependencies (DBs, proxies).
- Port mapping: grid hub default 4444; Healenium may expose 7878 or other ports.
- Use `docker-compose.yml` for multi-container stacks; define networks and depends_on for start order.
- For headless environments: ensure the browser image supports Xvfb or headless modes.
- Container stability: verify volumes, shm_size for Chrome, and Chrome/driver versions.

## CI/CD and Test Orchestration
- GitHub Actions CI: steps to start Docker Compose, wait for services, run `dotnet test`, teardown.
- Secrets: store credentials in repository secrets and inject them at runtime. Do not commit secrets.
- Parallelization: run test classes in parallel or use grid nodes and sessions for concurrency — watch resource usage.
- Test reporting: collect test results, coverage, and publish artifacts (JUnit XML, HTML reports).

## Debugging, Logging & Observability
- Capture logs: WebDriver logs, container logs (docker logs), Healenium server logs, browser console logs if needed.
- Screenshots on failure: attach to CI artifacts or logs for debugging.
- Video or session recording (via additional tools) for hard-to-debug UI tests.
- Use a LoggingWebDriver wrapper to standardize event logs, timings, and failure context.

## Test Design Best Practices
- Small, focused tests: test a single behavior per test case.
- Setup/teardown: use test frameworks’ lifecycle hooks for initialization/cleanup.
- Avoid end-to-end for everything: focus E2E on critical paths.
- Flaky test mitigations: explicit waits, stable locators, retry logic with backoff, test data isolation.
- Stable test environment: use fixtures to seed data or a local test server where possible (avoid testing against production sites when possible).

## Performance & Scale
- Optimize tests by sharing setup, reducing network overhead, and using smaller images for CI.
- Record timings for slow steps and refactor accordingly.
- Parallel test execution with Grid/containers to reduce runtime.

## Security & Credentials
- Use environment variables or secrets manager to pass credentials to tests.
- Avoid storing secrets in repo or logs.
- Use minimal privileges for test accounts.

## Useful Commands & Reminders
- Restore/build/test (dotnet): `dotnet restore`, `dotnet build`, `dotnet test ./tests/withHealenium.Tests`.
- Docker compose: `docker-compose up -d` and `docker-compose down`.
- Driver mismatch: if local Chrome fails, update `Selenium.WebDriver.ChromeDriver` to match the installed Chrome.
- `SELENIUM_URL` environment variable: toggles test switching between local ChromeDriver and remote Grid.

## Miscellaneous Topics & Patterns
- Retry patterns and idempotency for flaky or intermittent failures.
- Monitoring for metrics and test health (test run durations, pass rate trends).
- Accessibility checks as a part of E2E checks where relevant.
- Test data anonymity and GDPR compliance when working with real user data.

---

Keep this note local as a handy reference; expand specific sections into longer docs as needed for the project.
