using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace WithHealenium.Tests
{
    public class SearchTest : IDisposable
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public SearchTest()
        {
            driver = HealeniumDriver.CreateDriver();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        [Fact]
        public void SearchQueryText_ShouldShowResults()
        {
            var query = "How quality can be improved";

            // Using DuckDuckGo to avoid automated-browsing blocking and keep tests lightweight.
            driver.Navigate().GoToUrl("https://duckduckgo.com/");

            // Locate search box and enter query
            var searchBox = wait.Until(d => d.FindElement(By.Name("q")));
            searchBox.Clear();
            searchBox.SendKeys(query);
            searchBox.SendKeys(Keys.Enter);

            // Wait for the title to contain the query (DuckDuckGo includes query in title)
            wait.Until(d => d.Title.ToLower().Contains(query.ToLower()));

            Assert.Contains(query, driver.Title, StringComparison.OrdinalIgnoreCase);

            // Ensure at least one result link exists; result class can be different across search engines, duckduckgo uses 'result__a' as selector nowadays
            var result = wait.Until(d => d.FindElement(By.CssSelector("a.result__a")));
            Assert.NotNull(result);
            Assert.True(result.Displayed);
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
