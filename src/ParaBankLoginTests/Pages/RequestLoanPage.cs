using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Page Object Model for the "Request Loan" product page.
/// Requires an authenticated session — navigate here after login.
///
/// URL: /parabank/requestloan.htm
/// </summary>
public sealed class RequestLoanPage : BasePage
{
    // ── Locators ──────────────────────────────────────────────────────────────
    private static readonly By RequestLoanLink  = By.LinkText("Request Loan");
    private static readonly By LoanAmountInput  = By.Id("amount");
    private static readonly By DownPaymentInput = By.Id("downPayment");
    private static readonly By FromAccountSelect= By.Id("fromAccountId");
    private static readonly By ApplyButton      = By.CssSelector("input[value='Apply Now']");
    private static readonly By ResultHeading    = By.CssSelector("div#rightPanel h1.title");
    private static readonly By LoanStatus       = By.Id("loanStatus");
    private static readonly By ResponseSection  = By.Id("loanRequestResults");
    private static readonly By ErrorMessage     = By.CssSelector("div#rightPanel p.error");

    public RequestLoanPage(IWebDriver driver) : base(driver) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Clicks the left-panel "Request Loan" link from any authenticated page.</summary>
    public void NavigateViaMenu()
        => ClickElement(RequestLoanLink);

    // ── Form Actions ──────────────────────────────────────────────────────────

    public void EnterLoanAmount(string amount)
        => FillField(LoanAmountInput, amount);

    public void EnterDownPayment(string downPayment)
        => FillField(DownPaymentInput, downPayment);

    /// <summary>Selects the first available from-account.</summary>
    public void SelectFirstFromAccount()
    {
        var element = Wait.WaitForElementVisible(FromAccountSelect);
        new SelectElement(element).SelectByIndex(0);
    }

    public void ClickApplyNow()
        => ClickElement(ApplyButton);

    /// <summary>
    /// Composite: fills amount + down payment, picks first account, applies.
    /// </summary>
    public void ApplyForLoan(string amount, string downPayment)
    {
        EnterLoanAmount(amount);
        EnterDownPayment(downPayment);
        SelectFirstFromAccount();
        ClickApplyNow();
    }

    // ── State Queries ─────────────────────────────────────────────────────────

    /// <summary>Returns the loan status text ("Approved" / "Denied") after applying.</summary>
    public string GetLoanStatus()
    {
        // Wait for the result section to appear after async processing
        Wait.WaitFor(d =>
        {
            try { return d.FindElement(LoanStatus).Displayed ? d.FindElement(LoanStatus) : null; }
            catch { return null; }
        });
        return IsElementDisplayed(LoanStatus) ? GetElementText(LoanStatus) : string.Empty;
    }

    /// <summary>Returns true when the loan application was approved.</summary>
    public bool IsLoanApproved()
        => GetLoanStatus().Equals("Approved", StringComparison.OrdinalIgnoreCase);

    /// <summary>Returns true when the loan application was denied.</summary>
    public bool IsLoanDenied()
        => GetLoanStatus().Equals("Denied", StringComparison.OrdinalIgnoreCase);

    /// <summary>Returns true when the result section appeared (regardless of outcome).</summary>
    public bool HasLoanResult()
        => IsElementDisplayed(ResponseSection) || IsElementDisplayed(LoanStatus);

    /// <summary>Returns the result heading text.</summary>
    public string GetResultHeading()
        => IsElementDisplayed(ResultHeading) ? GetElementText(ResultHeading) : string.Empty;

    /// <summary>Returns true when the Request Loan page is currently displayed.</summary>
    public bool IsPageDisplayed()
        => IsElementDisplayed(LoanAmountInput);

    /// <summary>Returns inline error text if the form shows a validation error.</summary>
    public string GetErrorMessage()
        => IsElementDisplayed(ErrorMessage) ? GetElementText(ErrorMessage) : string.Empty;
}
