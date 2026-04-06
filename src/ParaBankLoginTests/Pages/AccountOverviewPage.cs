using OpenQA.Selenium;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Page Object Model for the Account Overview (Dashboard) page.
/// This page is displayed after a successful login.
///
/// Login tests use this page only to verify that the correct post-login state
/// was reached — not to test account-management features.
///
/// URL fragment: /parabank/overview.htm
/// </summary>
public sealed class AccountOverviewPage : BasePage
{
    // ── Locators ──────────────────────────────────────────────────────────────

    private static readonly By AccountsHeading  = By.CssSelector("div#rightPanel h1.title");
    private static readonly By WelcomeParagraph = By.CssSelector("div#rightPanel p.smallText");
    private static readonly By LogoutLink       = By.LinkText("Log Out");
    private static readonly By AccountTable     = By.Id("accountTable");
    private static readonly By LeftPanelName    = By.CssSelector("div#leftPanel p.smallText b");

    public AccountOverviewPage(IWebDriver driver) : base(driver) { }

    // ── State Queries ─────────────────────────────────────────────────────────

    /// <summary>
    /// Returns true when the "Log Out" link is present, indicating the user
    /// is authenticated and on the dashboard.
    /// </summary>
    public bool IsUserLoggedIn()
        => IsElementDisplayed(LogoutLink);

    /// <summary>Returns the page heading text (e.g. "Accounts Overview").</summary>
    public string GetAccountsHeading()
    {
        Wait.WaitForUrlContains("overview");
        return GetElementText(AccountsHeading);
    }

    /// <summary>Returns the welcome message shown at the top of the right panel.</summary>
    public string GetWelcomeMessage()
        => GetElementText(WelcomeParagraph);

    /// <summary>Returns true if the accounts summary table is rendered.</summary>
    public bool IsAccountTableDisplayed()
        => IsElementDisplayed(AccountTable);

    /// <summary>Returns the name of the currently logged-in user from the left panel.</summary>
    public string GetLoggedInUserName()
        => GetElementText(LeftPanelName);

    // ── Actions ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Clicks "Log Out" and waits for the browser to return to the login page.
    /// </summary>
    public void Logout()
    {
        ClickElement(LogoutLink);
        Wait.WaitForUrlContains("index");
    }
}
