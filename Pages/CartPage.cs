
using OpenQA.Selenium;
using System;

namespace PlanitAutomation.Pages
{
    public class CartPage
    {
        private IWebDriver driver;

        private readonly By frogPrice = By.XPath("//tr[td[contains(.,'Stuffed Frog')]]/td[2]");
        private readonly By bunnyPrice = By.XPath("//tr[td[contains(.,'Fluffy Bunny')]]/td[2]");
        private readonly By bearPrice = By.XPath("//tr[td[contains(.,'Valentine Bear')]]/td[2]");

        private readonly By frogSubtotal = By.XPath("//tr[td[contains(.,'Stuffed Frog')]]/td[4]");
        private readonly By bunnySubtotal = By.XPath("//tr[td[contains(.,'Fluffy Bunny')]]/td[4]");
        private readonly By bearSubtotal = By.XPath("//tr[td[contains(.,'Valentine Bear')]]/td[4]");

        private readonly By total = By.CssSelector(".total");

        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public decimal GetPrice(string product)
        {
            if (product == "Stuffed Frog")
                return GetValue(frogPrice);

            if (product == "Fluffy Bunny")
                return GetValue(bunnyPrice);

            return GetValue(bearPrice);
        }

        public decimal GetSubtotal(string product)
        {
            if (product == "Stuffed Frog")
                return GetValue(frogSubtotal);

            if (product == "Fluffy Bunny")
                return GetValue(bunnySubtotal);

            return GetValue(bearSubtotal);
        }

        public decimal GetTotal()
        {
            return GetValue(total);
        }

        private decimal GetValue(By locator)
        {
            string value = driver.FindElement(locator).Text;
            value = value.Replace("$", "").Replace("Total:", "").Trim();

            return decimal.Parse(value);
        }
    }
}
