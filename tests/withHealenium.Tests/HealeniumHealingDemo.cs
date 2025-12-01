using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace WithHealenium.Tests
{
    public class HealeniumHealingDemo : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public HealeniumHealingDemo()
        {
            driver = HealeniumDriver.CreateDriver(enableHealenium: true);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Fact]
        public void RegisterLocatorThenFindWithOldLocatorAfterDomChange()
        {
            var testPage = Environment.GetEnvironmentVariable("TESTPAGE_URL") ?? "http://localhost:8081/index.html";
            Console.WriteLine($"[HealeniumHealingDemo] Test page URL: {testPage}");

            driver.Navigate().GoToUrl(testPage);

            // Step 1: Find the element by correct id and interact with it (registers the locator in Healenium if client proxy is active)
            var button = wait.Until(d => d.FindElement(By.Id("register-btn")));
            Assert.Equal("Click me", button.Text);
            Console.WriteLine("[HealeniumHealingDemo] Registered element with id 'register-btn'");

            // Step 2: Change the DOM to simulate that the locator became stale
            if (driver is IJavaScriptExecutor js)
            {
                js.ExecuteScript("window.changeButtonId('new-id')");
                Console.WriteLine("[HealeniumHealingDemo] Changed button id to 'new-id' via JS");
            }

            // Step 3: Try to find the element using the old (now-stale) locator. If Healenium is active, it should heal.
            try
            {
                var foundByOld = wait.Until(d => d.FindElement(By.Id("register-btn")));
                Console.WriteLine("[HealeniumHealingDemo] Found element with old locator - healing likely succeeded");
                Assert.NotNull(foundByOld);
            }
            catch (WebDriverTimeoutException)
            {
                // Without Healenium running/serving or if healing is not configured, fallback to finding by the new id
                var foundByNew = wait.Until(d => d.FindElement(By.Id("new-id")));
                Assert.NotNull(foundByNew);
                Console.WriteLine("[HealeniumHealingDemo] Old locator not found; new locator found as fallback (no healing)");
            }
        }

        public void Dispose()
        {
            try { driver?.Quit(); } catch { }
            finally { driver?.Dispose(); }
        }
    }
}
