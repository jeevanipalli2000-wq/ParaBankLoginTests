using OpenQA.Selenium;
using ParaBankLoginTests.Models;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Page Object Model for the ParaBank Customer Registration page.
///
/// Key behaviours modelled:
///   • Full form fill (all required fields)
///   • Mismatch-password scenario
///   • Duplicate-username error detection
///   • Success detection after registration
///   • Internal-server-error detection — ParaBank's demo database occasionally
///     returns HTTP 500 when a username already exists.  Tests should generate
///     unique usernames (via TestDataHelper.UniqueUser) and then call
///     <see cref="IsInternalServerError"/> to surface the problem clearly rather
///     than failing with a cryptic timeout.
///
/// URL: /parabank/register.htm
/// </summary>
public sealed class RegistrationPage : BasePage
{
    // ── Locators ──────────────────────────────────────────────────────────────

    private static readonly By FirstNameInput    = By.Id("customer.firstName");
    private static readonly By LastNameInput     = By.Id("customer.lastName");
    private static readonly By AddressInput      = By.Id("customer.address.street");
    private static readonly By CityInput         = By.Id("customer.address.city");
    private static readonly By StateInput        = By.Id("customer.address.state");
    private static readonly By ZipCodeInput      = By.Id("customer.address.zipCode");
    private static readonly By PhoneInput        = By.Id("customer.phoneNumber");
    private static readonly By SsnInput          = By.Id("customer.ssn");
    private static readonly By UsernameInput     = By.Id("customer.username");
    private static readonly By PasswordInput     = By.Id("customer.password");
    private static readonly By ConfirmPassInput  = By.Id("repeatedPassword");
    private static readonly By RegisterButton    = By.CssSelector("input[value='Register']");

    // Result / feedback selectors
    private static readonly By SuccessHeading    = By.CssSelector("div#rightPanel h1.title");
    private static readonly By SuccessParagraph  = By.CssSelector("div#rightPanel p");
    private static readonly By ErrorSpans        = By.CssSelector("span.error");
    private static readonly By UsernameError     = By.Id("customer.username.errors");
    private static readonly By PasswordError     = By.Id("customer.password.errors");
    private static readonly By FirstNameError    = By.Id("customer.firstName.errors");
    private static readonly By LastNameError     = By.Id("customer.lastName.errors");
    private static readonly By PageHeading       = By.CssSelector("div#rightPanel h1.title");

    public RegistrationPage(IWebDriver driver) : base(driver) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    public void Navigate()
    {
        NavigateToBaseUrl();
        ClickElement(By.LinkText("Register"));
    }

    // ── Form Interactions ─────────────────────────────────────────────────────

    public void EnterFirstName(string value)     => FillField(FirstNameInput, value);
    public void EnterLastName(string value)      => FillField(LastNameInput, value);
    public void EnterAddress(string value)       => FillField(AddressInput, value);
    public void EnterCity(string value)          => FillField(CityInput, value);
    public void EnterState(string value)         => FillField(StateInput, value);
    public void EnterZipCode(string value)       => FillField(ZipCodeInput, value);
    public void EnterPhone(string value)         => FillField(PhoneInput, value);
    public void EnterSsn(string value)           => FillField(SsnInput, value);
    public void EnterUsername(string value)      => FillField(UsernameInput, value);
    public void EnterPassword(string value)      => FillField(PasswordInput, value);
    public void EnterConfirmPassword(string value) => FillField(ConfirmPassInput, value);

    public void ClickRegister() => ClickElement(RegisterButton);

    /// <summary>
    /// Fills all registration fields from a <see cref="RegistrationData"/> record
    /// and submits the form.  Password and ConfirmPassword are set to the same value.
    /// </summary>
    public void RegisterUser(RegistrationData data)
    {
        EnterFirstName(data.FirstName);
        EnterLastName(data.LastName);
        EnterAddress(data.Address);
        EnterCity(data.City);
        EnterState(data.State);
        EnterZipCode(data.ZipCode);
        EnterPhone(data.Phone);
        EnterSsn(data.Ssn);
        EnterUsername(data.Username);
        EnterPassword(data.Password);
        EnterConfirmPassword(data.Password);
        ClickRegister();
    }

    /// <summary>
    /// Registers with an intentionally mismatched confirm-password to trigger validation.
    /// </summary>
    public void RegisterWithMismatchedPassword(RegistrationData data, string wrongConfirm)
    {
        EnterFirstName(data.FirstName);
        EnterLastName(data.LastName);
        EnterAddress(data.Address);
        EnterCity(data.City);
        EnterState(data.State);
        EnterZipCode(data.ZipCode);
        EnterPhone(data.Phone);
        EnterSsn(data.Ssn);
        EnterUsername(data.Username);
        EnterPassword(data.Password);
        EnterConfirmPassword(wrongConfirm);
        ClickRegister();
    }

    // ── State Queries ─────────────────────────────────────────────────────────

    /// <summary>Returns true when the registration form is visible.</summary>
    public bool IsOnRegisterPage()
        => IsElementDisplayed(FirstNameInput);

    /// <summary>Returns the page heading text.</summary>
    public string GetPageHeading()
        => GetElementText(PageHeading);

    /// <summary>
    /// Returns true when registration succeeds.
    /// ParaBank shows "Welcome [Name]" heading on success.
    /// </summary>
    public bool IsRegistrationSuccessful()
    {
        if (!IsElementDisplayed(SuccessHeading)) return false;
        var heading = GetElementText(SuccessHeading);
        return heading.Contains("Welcome", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Returns the success paragraph text shown after registration.</summary>
    public string GetSuccessMessage()
        => IsElementDisplayed(SuccessParagraph)
            ? GetElementText(SuccessParagraph)
            : string.Empty;

    /// <summary>Returns true if any inline field-level error span is visible.</summary>
    public bool AreValidationErrorsDisplayed()
        => IsElementDisplayed(ErrorSpans);

    /// <summary>Returns all visible error messages as a single concatenated string for assertions.</summary>
    public string GetAllErrorMessages()
    {
        try
        {
            var elements = Driver.FindElements(ErrorSpans);
            var visible  = elements.Where(e => e.Displayed).Select(e => e.Text.Trim());
            return string.Join(" | ", visible);
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>Returns the username-specific error text (e.g. "This username already exists").</summary>
    public string GetUsernameError()
        => IsElementDisplayed(UsernameError) ? GetElementText(UsernameError) : string.Empty;

    /// <summary>Returns the password error text (e.g. "Passwords did not match").</summary>
    public string GetPasswordError()
        => IsElementDisplayed(PasswordError) ? GetElementText(PasswordError) : string.Empty;

    /// <summary>
    /// Detects the ParaBank demo "Internal Error" 500 page.
    /// Call this after <see cref="RegisterUser"/> when using a duplicate username.
    /// When detected, tests should fail with a descriptive message rather than timing out.
    /// </summary>
    public bool IsInternalServerError()
        => Driver.PageSource.Contains("An internal error has occurred",
               StringComparison.OrdinalIgnoreCase)
           || Driver.PageSource.Contains("500",
               StringComparison.OrdinalIgnoreCase)
           || Driver.Title.Contains("Error", StringComparison.OrdinalIgnoreCase);
}
