using OpenQA.Selenium;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Page Object Model for the "Forgot Login Info" page.
/// Referenced by TC-L-013 to verify that the link on the Login page
/// navigates to the correct destination.
///
/// URL fragment: /parabank/lookup.htm
/// </summary>
public sealed class ForgotLoginPage : BasePage
{
    // ── Locators ──────────────────────────────────────────────────────────────

    private static readonly By PageHeading    = By.CssSelector("div#rightPanel h1.title");
    private static readonly By FirstNameInput = By.Id("firstName");

    public ForgotLoginPage(IWebDriver driver) : base(driver) { }

    // ── State Queries ─────────────────────────────────────────────────────────

    /// <summary>Returns true when the First Name input is present on the page.</summary>
    public bool IsOnForgotLoginPage()
        => IsElementDisplayed(FirstNameInput);

    /// <summary>Returns the page heading text.</summary>
    public string GetPageHeading()
        => GetElementText(PageHeading);
}
