using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace WithHealenium.Tests
{
    public class RedditTest : IDisposable
    {
        private readonly IWebDriver driver;

        public RedditTest()
        {
            driver = HealeniumDriver.CreateDriver(enableHealenium: true);
        }

        [Fact]
        public void TitleContainsReddit()
        {
            driver.Navigate().GoToUrl("https://www.reddit.com");
            Assert.Contains("Reddit", driver.Title, StringComparison.OrdinalIgnoreCase);
        }

        public void Dispose()
        {
            try
            {
                driver?.Quit();
            }
            catch { }
            finally
            {
                driver?.Dispose();
            }
        }
    }
}
