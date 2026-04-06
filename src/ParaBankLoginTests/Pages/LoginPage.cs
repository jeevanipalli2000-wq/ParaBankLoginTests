using OpenQA.Selenium;
using ParaBankLoginTests.Models;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Page Object Model for the ParaBank Login page.
///
/// Encapsulates every selector and interaction relevant to authentication.
/// Test classes must never reference raw By locators or element strings directly —
/// all DOM knowledge lives here so a single HTML change requires only one fix.
///
/// URL: https://parabank.parasoft.com/parabank/index.htm
/// </summary>
public sealed class LoginPage : BasePage
{
    // ── Locators ──────────────────────────────────────────────────────────────
    // Named constants keep selectors in one place and make intent clear.

    private static readonly By UsernameInput     = By.Name("username");
    private static readonly By PasswordInput     = By.Name("password");
    private static readonly By LoginButton       = By.CssSelector("input[value='Log In']");
    private static readonly By ErrorMessage      = By.CssSelector("p.error");
    private static readonly By CustomerLoginPanel= By.CssSelector("div#loginPanel");
    private static readonly By LoginHeading      = By.CssSelector("div#loginPanel h2");
    private static readonly By ForgotLoginLink   = By.LinkText("Forgot login info?");
    private static readonly By RegisterLink      = By.LinkText("Register");
    private static readonly By GlobalNavBar      = By.CssSelector("ul.nav");

    public LoginPage(IWebDriver driver) : base(driver) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>
    /// Navigates to the ParaBank home / login page.
    /// Always call this at the start of a login test to guarantee a clean state.
    /// </summary>
    public void Navigate() => NavigateToBaseUrl();

    // ── Page Actions ──────────────────────────────────────────────────────────

    /// <summary>Enters text into the Username field.</summary>
    public void EnterUsername(string username)
        => FillField(UsernameInput, username);

    /// <summary>Enters text into the Password field.</summary>
    public void EnterPassword(string password)
        => FillField(PasswordInput, password);

    /// <summary>Clicks the Log In submit button.</summary>
    public void ClickLoginButton()
        => ClickElement(LoginButton);

    /// <summary>
    /// High-level composite: fills credentials and submits the login form.
    /// Prefer this method in tests; use individual Enter* methods only when
    /// a test specifically needs to verify field-level behaviour.
    /// </summary>
    public void Login(UserCredentials credentials)
    {
        EnterUsername(credentials.Username);
        EnterPassword(credentials.Password);
        ClickLoginButton();
    }

    /// <summary>
    /// Clicks the Log In button without entering any credentials.
    /// Used to test blank-field submission behaviour.
    /// </summary>
    public void SubmitEmptyForm()
        => ClickLoginButton();

    /// <summary>Clicks the "Forgot login info?" link.</summary>
    public void ClickForgotLoginLink()
        => ClickElement(ForgotLoginLink);

    /// <summary>Clicks the "Register" link.</summary>
    public void ClickRegisterLink()
        => ClickElement(RegisterLink);

    // ── State Queries ─────────────────────────────────────────────────────────

    /// <summary>
    /// Returns true if the Customer Login panel is visible on screen.
    /// Used to confirm the user is still on the login page (i.e. login failed).
    /// </summary>
    public bool IsLoginPageDisplayed()
        => IsElementDisplayed(CustomerLoginPanel);

    /// <summary>Returns the heading text inside the login panel (e.g. "Customer Login").</summary>
    public string GetLoginHeadingText()
        => GetElementText(LoginHeading);

    /// <summary>
    /// Returns the error message shown after a failed login attempt.
    /// Throws <see cref="WebDriverTimeoutException"/> if no error element appears.
    /// </summary>
    public string GetErrorMessage()
        => GetElementText(ErrorMessage);

    /// <summary>Returns true if the error paragraph element is visible.</summary>
    public bool IsErrorMessageDisplayed()
        => IsElementDisplayed(ErrorMessage);

    /// <summary>Returns true when the username input field is on screen.</summary>
    public bool IsUsernameFieldDisplayed()
        => IsElementDisplayed(UsernameInput);

    /// <summary>Returns true when the password input field is on screen.</summary>
    public bool IsPasswordFieldDisplayed()
        => IsElementDisplayed(PasswordInput);

    /// <summary>
    /// Returns the HTML type attribute of the password field.
    /// Should be "password" to confirm input masking is active.
    /// </summary>
    public string? GetPasswordFieldType()
        => GetAttribute(PasswordInput, "type");

    /// <summary>Returns the current value typed into the username field.</summary>
    public string GetUsernameFieldValue()
        => GetInputValue(UsernameInput);

    /// <summary>Returns the current page title from the browser tab.</summary>
    public string GetPageTitle()
        => Driver.Title;
}
