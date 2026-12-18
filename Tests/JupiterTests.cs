
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using PlanitAutomation.Pages;
using PlanitAutomation.Base;
using PlanitAutomation.Utilities;

namespace PlanitAutomation;

public class JupiterTests : BaseTest
{
    private ContactPage contactPage = null!;
    private string name = "John";


    [SetUp]
    public void SetupPages()
    {
        contactPage = new ContactPage(driver);
    }

    [Test]
    [Order(1)]
    public void VerifyMandatoryFieldValidation()
    {
        contactPage.OpenContactPage();

        contactPage.ClickSubmit();

        Assert.That(contactPage.AreErrorsDisplayed(), Is.True);

        contactPage.EnterMandatoryFields(name);

        Assert.That(contactPage.AreErrorsGone(), Is.True);

        Thread.Sleep(2000);
    }

    [Test]
    [Order(2)]
    [Repeat(5)]
    public void VerifySuccessfulSubmission()
    {
        contactPage.OpenContactPage();

        contactPage.EnterMandatoryFields(name);

        contactPage.ClickSubmit();

        WaitHelper wait = new WaitHelper(driver);
        wait.WaitForElement(By.CssSelector(".alert-success"));


        Assert.That(contactPage.GetSuccessMessage(),
        Is.EqualTo($"Thanks {name}, we appreciate your feedback."));
    }


    [Test]
    [Order(3)]
    public void VerifyCart()
    {
        ShopPage shop = new ShopPage(driver);
        CartPage cart = new CartPage(driver);

        shop.OpenShopPage();
        shop.BuyProducts();

        Assert.That(cart.GetPrice("Stuffed Frog"), Is.EqualTo(10.99m));
        Assert.That(cart.GetPrice("Fluffy Bunny"), Is.EqualTo(9.99m));
        Assert.That(cart.GetPrice("Valentine Bear"), Is.EqualTo(14.99m));

        Assert.That(cart.GetSubtotal("Stuffed Frog"), Is.EqualTo(2 * 10.99m));
        Assert.That(cart.GetSubtotal("Fluffy Bunny"), Is.EqualTo(5 * 9.99m));
        Assert.That(cart.GetSubtotal("Valentine Bear"), Is.EqualTo(3 * 14.99m));

        decimal total = cart.GetSubtotal("Stuffed Frog")
                      + cart.GetSubtotal("Fluffy Bunny")
                      + cart.GetSubtotal("Valentine Bear");

        Assert.That(cart.GetTotal(), Is.EqualTo(total));
    }

}
