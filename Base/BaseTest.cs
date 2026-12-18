
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PlanitAutomation.Base
{
    public class BaseTest
    {
        protected IWebDriver driver = null!;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();

            if (Environment.GetEnvironmentVariable("CI") == "true")
            {
                options.AddArgument("--headless");
                options.AddArgument("--window-size=1920,1080");
            }

            driver = new ChromeDriver(options);

            if (Environment.GetEnvironmentVariable("CI") != "true")
            {
                driver.Manage().Window.Maximize();
            }

            driver.Navigate().GoToUrl(
                "https://jupiter.cloud.planittesting.com");
        }

        [TearDown]
        public void TearDown()
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }
}
