
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PlanitAutomation.Pages;

public class ContactPage
{
    private IWebDriver driver;

    public ContactPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    // Locators
    private By contactLink = By.CssSelector("#nav-contact a");
    private By submitButton = By.CssSelector("a.btn-contact");

    private By forename = By.Id("forename");
    private By email = By.Id("email");
    private By message = By.Id("message");

    private By forenameError = By.Id("forename-err");
    private By emailError = By.Id("email-err");
    private By messageError = By.Id("message-err");

    // Open Contact page
    public void OpenContactPage()
    {
        driver.FindElement(contactLink).Click();
        Thread.Sleep(2000);
    }

    // Click Submit
    public void ClickSubmit()
    {
        driver.FindElement(submitButton).Click();
    }

    // Enter mandatory fields
    public void EnterMandatoryFields(string name)
    {
        driver.FindElement(forename).SendKeys(name);
        driver.FindElement(email).SendKeys("john@test.com");
        driver.FindElement(message).SendKeys("Testing contact form");
    }

    // Check validation errors
    public bool AreErrorsDisplayed()
    {
        return driver.FindElement(forenameError).Displayed &&
               driver.FindElement(emailError).Displayed &&
               driver.FindElement(messageError).Displayed;
    }


    // Check errors are removed
    public bool AreErrorsGone()
    {
        return driver.FindElements(forenameError).Count == 0 &&
               driver.FindElements(emailError).Count == 0 &&
               driver.FindElements(messageError).Count == 0;
    }

    public string GetSuccessMessage()
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

        return wait.Until(d =>
            d.FindElement(By.CssSelector(".alert-success")).Text.Trim());
    }
}