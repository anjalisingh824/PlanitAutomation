
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PlanitAutomation.Utilities
{
    public class WaitHelper
    {
        private IWebDriver driver;

        public WaitHelper(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement WaitForElement(By locator)
        {
            WebDriverWait wait = new WebDriverWait(
                driver, TimeSpan.FromSeconds(15));

            return wait.Until(d =>
            {
                IWebElement element = d.FindElement(locator);
                return element.Displayed ? element : null;
            })!;
        }
    }
}
