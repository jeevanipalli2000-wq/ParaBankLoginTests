using OpenQA.Selenium;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Page Object Model for the Registration page.
/// Used in TC-L-014 to confirm the "Register" link on the Login page
/// navigates to the correct destination.
///
/// URL fragment: /parabank/register.htm
/// </summary>
public sealed class RegisterPage : BasePage
{
    private static readonly By FirstNameInput = By.Id("customer.firstName");
    private static readonly By PageHeading    = By.CssSelector("div#rightPanel h1.title");

    public RegisterPage(IWebDriver driver) : base(driver) { }

    public bool IsOnRegisterPage()
        => IsElementDisplayed(FirstNameInput);

    public string GetPageHeading()
        => GetElementText(PageHeading);
}
