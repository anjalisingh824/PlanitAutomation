
using OpenQA.Selenium;

namespace PlanitAutomation.Pages;

public class ShopPage
{
    private IWebDriver driver;

    public ShopPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public void OpenShopPage()
    {
        driver.FindElement(By.CssSelector("#nav-shop a")).Click();
        Thread.Sleep(2000);
    }
    public void BuyProducts()
    {

        for (int i = 0; i < 2; i++)
            driver.FindElement(By.CssSelector("#product-2 .btn")).Click();
        Thread.Sleep(500);

        for (int i = 0; i < 5; i++)
            driver.FindElement(By.CssSelector("#product-4 .btn")).Click();
        Thread.Sleep(500);

        for (int i = 0; i < 3; i++)
            driver.FindElement(By.CssSelector("#product-7 .btn")).Click();
        Thread.Sleep(500);

        driver.FindElement(By.CssSelector("#nav-cart a")).Click();
        Thread.Sleep(2000);
    }

}
