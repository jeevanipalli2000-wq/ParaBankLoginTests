using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Page Object Model for the "Open New Account" product page.
/// Requires an authenticated session — navigate here after login.
///
/// URL: /parabank/openaccount.htm
/// </summary>
public sealed class OpenNewAccountPage : BasePage
{
    // ── Account type option values as used by the select element ──────────────
    public const string AccountTypeChecking = "0";
    public const string AccountTypeSavings  = "1";

    // ── Locators ──────────────────────────────────────────────────────────────
    private static readonly By OpenAccountLink  = By.LinkText("Open New Account");
    private static readonly By AccountTypeSelect= By.Id("type");
    private static readonly By FromAccountSelect= By.Id("fromAccountId");
    private static readonly By OpenButton       = By.CssSelector("input[value='Open New Account']");
    private static readonly By ResultHeading    = By.CssSelector("div#rightPanel h1.title");
    private static readonly By NewAccountId     = By.Id("newAccountId");
    private static readonly By RightPanel       = By.Id("rightPanel");

    public OpenNewAccountPage(IWebDriver driver) : base(driver) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Clicks the left-panel "Open New Account" link from any authenticated page.</summary>
    public void NavigateViaMenu()
        => ClickElement(OpenAccountLink);

    // ── Form Actions ──────────────────────────────────────────────────────────

    /// <summary>
    /// Selects the account type by option value.
    /// Use <see cref="AccountTypeChecking"/> or <see cref="AccountTypeSavings"/>.
    /// </summary>
    public void SelectAccountType(string typeValue)
    {
        var element  = Wait.WaitForElementVisible(AccountTypeSelect);
        var select   = new SelectElement(element);
        select.SelectByValue(typeValue);
    }

    /// <summary>Selects the first available from-account once the dropdown is populated.</summary>
    public void SelectFirstFromAccount()
    {
        // The from-account dropdown is populated asynchronously after the type changes
        Wait.WaitFor(d =>
        {
            try
            {
                var el  = d.FindElement(FromAccountSelect);
                var sel = new SelectElement(el);
                return sel.Options.Count > 0 ? el : null;
            }
            catch { return null; }
        });

        var element = Wait.WaitForElementVisible(FromAccountSelect);
        new SelectElement(element).SelectByIndex(0);
    }

    /// <summary>Clicks the "Open New Account" submit button.</summary>
    public void ClickOpenAccount()
        => ClickElement(OpenButton);

    /// <summary>
    /// Composite: selects account type, picks first from-account, submits.
    /// </summary>
    public void OpenAccount(string accountType = AccountTypeChecking)
    {
        SelectAccountType(accountType);
        SelectFirstFromAccount();
        ClickOpenAccount();
    }

    // ── State Queries ─────────────────────────────────────────────────────────

    /// <summary>Returns true when the "Congratulations" success heading is shown.</summary>
    public bool IsAccountOpenedSuccessfully()
    {
        if (!IsElementDisplayed(ResultHeading)) return false;
        return GetElementText(ResultHeading)
            .Contains("Congratulations", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Returns the heading shown after the open-account action.</summary>
    public string GetResultHeading()
        => IsElementDisplayed(ResultHeading) ? GetElementText(ResultHeading) : string.Empty;

    /// <summary>Returns the newly assigned account number, or empty string on failure.</summary>
    public string GetNewAccountId()
        => IsElementDisplayed(NewAccountId) ? GetElementText(NewAccountId) : string.Empty;

    /// <summary>Returns true when the Open New Account page is currently displayed.</summary>
    public bool IsPageDisplayed()
        => IsElementDisplayed(AccountTypeSelect);
}
