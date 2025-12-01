using System;
using OpenQA.Selenium;
using Xunit;

namespace WithHealenium.Tests
{
    public class HealeniumHealingTest : IDisposable
    {
        private readonly IWebDriver driver;

        public HealeniumHealingTest()
        {
            // Use the helper which will choose remote or local depending on env
            driver = HealeniumDriver.CreateDriver(enableHealenium: true);
        }

        [Fact]
        public void ExampleComTitleAndElementTest()
        {
            // Example.com is small and stable. We assert the title, and locate an h1 element.
            driver.Navigate().GoToUrl("https://example.com");
            Assert.Contains("Example Domain", driver.Title, StringComparison.OrdinalIgnoreCase);

            // A simple element test
            var h1 = driver.FindElement(By.TagName("h1"));
            Assert.Equal("Example Domain", h1.Text);
        }

        [Fact]
        public void SimulatedHealingFallbackTest()
        {
            // This is a simulated healing scenario: we look for an element using an incorrect locator, then fall back.
            driver.Navigate().GoToUrl("https://example.com");

            try
            {
                // Deliberately wrong locator - should throw NoSuchElementException
                driver.FindElement(By.Id("non-existent-id"));
                Assert.True(false, "Element unexpectedly found with wrong locator");
            }
            catch (NoSuchElementException)
            {
                // In a running Healenium setup, Healenium would try to heal and find the element remotely.
                // For demonstration we try a known correct locator as a fallback to proceed.
                var fallback = driver.FindElement(By.TagName("h1"));
                Assert.Equal("Example Domain", fallback.Text);
            }
        }

        public void Dispose()
        {
            try { driver?.Quit(); } catch { }
            finally { driver?.Dispose(); }
        }
    }
}
