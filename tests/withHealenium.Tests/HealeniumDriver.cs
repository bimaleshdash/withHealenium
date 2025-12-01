using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;

namespace WithHealenium.Tests
{
    public static class HealeniumDriver
    {
        /// <summary>
        /// Create a WebDriver instance. If SELENIUM_URL env var is set, try RemoteWebDriver (Selenium Grid / Healenium proxy).
        /// Otherwise falls back to local ChromeDriver.
        /// </summary>
        public static IWebDriver CreateDriver(bool enableHealenium = true)
        {
            var seleniumUrl = Environment.GetEnvironmentVariable("SELENIUM_URL");

            if (!string.IsNullOrWhiteSpace(seleniumUrl))
            {
                var options = new ChromeOptions();

                if (enableHealenium)
                {
                    // Generic capability to indicate Healenium usage — adjust to match any team-specific client or server requirements
                    options.AddAdditionalCapability("healenium", true, true);
                }

                var remoteUri = new Uri(seleniumUrl);
                try
                {
                    var remote = new RemoteWebDriver(remoteUri, options.ToCapabilities(), TimeSpan.FromSeconds(60));
                    Console.WriteLine($"Using RemoteWebDriver at {seleniumUrl}");
                    return new LoggingWebDriver(remote);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"RemoteWebDriver failed to connect at {seleniumUrl}, falling back to local driver. Error: {ex.Message}");
                }
            }

            // Fallback local driver
            Console.WriteLine("Using local ChromeDriver");
            return new LoggingWebDriver(new ChromeDriver());
        }
    }

    // A simple wrapper that logs calls to FindElement/FindElements and delegates all other calls to the inner driver.
    internal class LoggingWebDriver : IWebDriver, IJavaScriptExecutor, ITakesScreenshot
    {
        private readonly IWebDriver _inner;

        public LoggingWebDriver(IWebDriver inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public string Url { get => _inner.Url; set => _inner.Url = value; }
        public string Title => _inner.Title;
        public string PageSource => _inner.PageSource;
        public string CurrentWindowHandle => _inner.CurrentWindowHandle;
        public ReadOnlyCollection<string> WindowHandles => _inner.WindowHandles;

        public void Close() => _inner.Close();
        public void Dispose() => _inner.Dispose();
        public IWebElement FindElement(By by)
        {
            Console.WriteLine($"[LoggingWebDriver] FindElement by: {by}");
            return _inner.FindElement(by);
        }

        public ReadOnlyCollection<IWebElement> FindElements(By by)
        {
            Console.WriteLine($"[LoggingWebDriver] FindElements by: {by}");
            return _inner.FindElements(by);
        }

        public IOptions Manage() => _inner.Manage();
        public INavigation Navigate() => _inner.Navigate();
        public void Quit() => _inner.Quit();
        public ITargetLocator SwitchTo() => _inner.SwitchTo();

        // IJavaScriptExecutor
        public object ExecuteScript(string script, params object[] args)
        {
            if (_inner is IJavaScriptExecutor js)
            {
                Console.WriteLine($"[LoggingWebDriver] ExecuteScript: {script}");
                return js.ExecuteScript(script, args);
            }
            throw new NotSupportedException("Inner driver does not support JavaScript execution");
        }

        public object ExecuteAsyncScript(string script, params object[] args)
        {
            if (_inner is IJavaScriptExecutor js)
            {
                Console.WriteLine($"[LoggingWebDriver] ExecuteAsyncScript: {script}");
                return js.ExecuteAsyncScript(script, args);
            }
            throw new NotSupportedException("Inner driver does not support JavaScript execution");
        }

        // ITakesScreenshot
        public Screenshot GetScreenshot()
        {
            if (_inner is ITakesScreenshot ss)
            {
                return ss.GetScreenshot();
            }
            throw new NotSupportedException("Inner driver does not support screenshots");
        }
    }
}
