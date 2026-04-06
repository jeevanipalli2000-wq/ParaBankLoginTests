using FluentAssertions;
using NUnit.Framework;
using ParaBankLoginTests.Helpers;
using ParaBankLoginTests.Models;
using ParaBankLoginTests.Utilities;

namespace ParaBankLoginTests.Tests;

/// <summary>
/// Test Suite  : Flow 1 — Login
/// Application : https://parabank.parasoft.com
/// Framework   : Selenium WebDriver 4 + NUnit 4 + FluentAssertions
///
/// ┌─────────┬────────────────────────────────────────────────────────┬──────────────┐
/// │ Test ID │ Scenario                                               │ Category     │
/// ├─────────┼────────────────────────────────────────────────────────┼──────────────┤
/// │ TC-L-001│ Valid credentials → successful login redirect          │ Positive     │
/// │ TC-L-002│ Valid login → account dashboard elements visible       │ Positive     │
/// │ TC-L-003│ Wrong username + wrong password → error shown          │ Negative     │
/// │ TC-L-004│ Correct username + wrong password → error shown        │ Negative     │
/// │ TC-L-005│ Wrong username + correct password → error shown        │ Negative     │
/// │ TC-L-006│ UPPERCASE credentials → login fails (case-sensitive)   │ Negative     │
/// │ TC-L-007│ Both fields blank → stays on login page                │ Boundary     │
/// │ TC-L-008│ Blank password only → stays on login page              │ Boundary     │
/// │ TC-L-009│ Blank username only → stays on login page              │ Boundary     │
/// │ TC-L-010│ Password field type = "password" (input is masked)     │ UI/Security  │
/// │ TC-L-011│ SQL injection payload → app responds gracefully        │ Security     │
/// │ TC-L-012│ XSS payload in username → no script execution          │ Security     │
/// │ TC-L-013│ "Forgot login info?" link → navigates correctly        │ Navigation   │
/// │ TC-L-014│ "Register" link → navigates to registration page       │ Navigation   │
/// │ TC-L-015│ Login → Logout → returns to login page (E2E)           │ E2E          │
/// └─────────┴────────────────────────────────────────────────────────┴──────────────┘
/// </summary>
[TestFixture]
[Category("LoginFlow")]
[Parallelizable(ParallelScope.None)]   // Sequential: per-test driver avoids port conflicts
public sealed class LoginTests : BaseTest
{
    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 1 — POSITIVE TESTS
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Smoke")]
    [Description("TC-L-001: Logging in with valid credentials should redirect the user to the dashboard.")]
    public void TC_L_001_ValidCredentials_ShouldLoginSuccessfully()
    {
        // Arrange
        var credentials = TestDataHelper.ValidUser();
        ExtentReportManager.LogInfo($"Attempting login with username: {credentials.Username}");

        // Act
        LoginPage.Navigate();
        LoginPage.Login(credentials);

        // Assert
        var isLoggedIn = AccountOverviewPage.IsUserLoggedIn();

        ExtentReportManager.LogInfo($"Log Out link visible after login: {isLoggedIn}");

        isLoggedIn.Should().BeTrue(
            because: "a successful login should display the authenticated navigation with a Log Out link");
    }

    [Test]
    [Category("Regression")]
    [Description("TC-L-002: After a valid login the dashboard heading and accounts table should be rendered.")]
    public void TC_L_002_ValidLogin_ShouldDisplayAccountsDashboard()
    {
        // Arrange
        var credentials = TestDataHelper.ValidUser();

        // Act
        LoginPage.Navigate();
        LoginPage.Login(credentials);

        // Assert
        var heading = AccountOverviewPage.GetAccountsHeading();
        var isTableVisible = AccountOverviewPage.IsAccountTableDisplayed();

        ExtentReportManager.LogInfo($"Accounts heading: '{heading}'");
        ExtentReportManager.LogInfo($"Account table visible: {isTableVisible}");

        heading.Should().NotBeNullOrWhiteSpace(
            because: "the dashboard must display a visible heading after login");

        isTableVisible.Should().BeTrue(
            because: "the accounts overview table should be rendered on the dashboard");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 2 — NEGATIVE TESTS (Data-Driven)
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Regression")]
    [TestCaseSource(typeof(TestDataHelper), nameof(TestDataHelper.InvalidCredentialCombinations))]
    [Description("TC-L-003 to TC-L-005: Any invalid credential combination should show an error message.")]
    public void TC_L_003_To_005_InvalidCredentials_ShouldDisplayErrorMessage(UserCredentials credentials)
    {
        // Arrange
        ExtentReportManager.LogInfo($"Testing with username: '{credentials.Username}', password: '{credentials.Password}'");

        // Act
        LoginPage.Navigate();
        LoginPage.Login(credentials);

        // Assert
        var isErrorVisible = LoginPage.IsErrorMessageDisplayed();
        var errorText      = isErrorVisible ? LoginPage.GetErrorMessage() : string.Empty;

        ExtentReportManager.LogInfo($"Error displayed: {isErrorVisible} | Message: '{errorText}'");

        isErrorVisible.Should().BeTrue(
            because: "invalid credentials should produce a visible error message");

        errorText.Should().NotBeNullOrWhiteSpace(
            because: "the error message text must not be empty");
    }

    [Test]
    [Category("Regression")]
    [Description("TC-L-006: Credentials entered in UPPER-CASE should fail — login is case-sensitive.")]
    public void TC_L_006_UpperCaseCredentials_ShouldFailLogin()
    {
        // Arrange
        var credentials = TestDataHelper.UpperCaseCredentials();
        ExtentReportManager.LogInfo($"Testing UPPER-CASE credentials: '{credentials.Username}'");

        // Act
        LoginPage.Navigate();
        LoginPage.Login(credentials);

        // Assert — either an error is shown OR we are still on the login page
        var isStillOnLoginPage = LoginPage.IsLoginPageDisplayed();
        var isErrorShown       = LoginPage.IsErrorMessageDisplayed();

        ExtentReportManager.LogInfo($"Remained on login page: {isStillOnLoginPage} | Error shown: {isErrorShown}");

        (isStillOnLoginPage || isErrorShown).Should().BeTrue(
            because: "authentication must be case-sensitive; UPPER-CASE credentials should not succeed");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 3 — BOUNDARY / BLANK FIELD TESTS
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Regression")]
    [TestCaseSource(typeof(TestDataHelper), nameof(TestDataHelper.BlankFieldCombinations))]
    [Description("TC-L-007 to TC-L-009: Submitting with blank fields should keep the user on the login page.")]
    public void TC_L_007_To_009_BlankFields_ShouldNotProceedToLogin(UserCredentials credentials)
    {
        // Arrange
        ExtentReportManager.LogInfo(
            $"Testing blank-field scenario: username='{credentials.Username}' password='{credentials.Password}'");

        // Act
        LoginPage.Navigate();
        LoginPage.Login(credentials);

        // Assert — user must remain on login page (error shown or page unchanged)
        var isLoginPageStillShown = LoginPage.IsLoginPageDisplayed();
        var isErrorDisplayed      = LoginPage.IsErrorMessageDisplayed();

        ExtentReportManager.LogInfo($"Login page still shown: {isLoginPageStillShown} | Error: {isErrorDisplayed}");

        (isLoginPageStillShown || isErrorDisplayed).Should().BeTrue(
            because: "submitting with blank fields must not advance the user past the login page");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 4 — UI & SECURITY TESTS
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("UI")]
    [Description("TC-L-010: The password input field must have type='password' so input is masked in the browser.")]
    public void TC_L_010_PasswordField_ShouldBeMasked()
    {
        // Act
        LoginPage.Navigate();
        var fieldType = LoginPage.GetPasswordFieldType();

        ExtentReportManager.LogInfo($"Password field type attribute: '{fieldType}'");

        // Assert
        fieldType.Should().Be("password",
            because: "the password input must be of type='password' to prevent visual exposure of credentials");
    }

    [Test]
    [Category("Security")]
    [Description("TC-L-011: A SQL injection payload in both fields must not bypass authentication.")]
    public void TC_L_011_SqlInjection_ShouldNotBypassAuthentication()
    {
        // Arrange
        var credentials = TestDataHelper.SqlInjectionCredentials();
        ExtentReportManager.LogInfo($"SQL injection payload: '{credentials.Username}'");

        // Act
        LoginPage.Navigate();
        LoginPage.Login(credentials);

        // Assert — must NOT be logged in
        var isLoggedIn = AccountOverviewPage.IsUserLoggedIn();

        ExtentReportManager.LogInfo($"Logged in after SQL injection: {isLoggedIn}");

        isLoggedIn.Should().BeFalse(
            because: "SQL injection payloads must not authenticate the user or bypass login controls");
    }

    [Test]
    [Category("Security")]
    [Description("TC-L-012: An XSS payload entered in the username field must not execute client-side scripts.")]
    public void TC_L_012_XssPayload_ShouldNotExecuteScript()
    {
        // Arrange
        var credentials = TestDataHelper.XssCredentials();
        ExtentReportManager.LogInfo($"XSS payload: '{credentials.Username}'");

        // Act
        LoginPage.Navigate();
        LoginPage.EnterUsername(credentials.Username);
        LoginPage.EnterPassword(credentials.Password);
        LoginPage.ClickLoginButton();

        // Assert — the page must still be the login or error page (no alert / redirect)
        // If an XSS alert fires, Selenium would throw; not throwing is the pass condition.
        var isLoginPageShown = LoginPage.IsLoginPageDisplayed();
        var isErrorShown     = LoginPage.IsErrorMessageDisplayed();

        ExtentReportManager.LogInfo($"Login page displayed: {isLoginPageShown} | Error shown: {isErrorShown}");

        (isLoginPageShown || isErrorShown).Should().BeTrue(
            because: "an XSS payload must not execute scripts or navigate the user away from the login page");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 5 — NAVIGATION TESTS
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Navigation")]
    [Description("TC-L-013: Clicking 'Forgot login info?' on the login page should navigate to the lookup page.")]
    public void TC_L_013_ForgotLoginLink_ShouldNavigateToLookupPage()
    {
        // Act
        LoginPage.Navigate();
        LoginPage.ClickForgotLoginLink();

        // Assert
        var isOnForgotPage = ForgotLoginPage.IsOnForgotLoginPage();
        var currentUrl     = Driver.Url;

        ExtentReportManager.LogInfo($"Navigated URL: {currentUrl}");
        ExtentReportManager.LogInfo($"Forgot login page displayed: {isOnForgotPage}");

        isOnForgotPage.Should().BeTrue(
            because: "clicking 'Forgot login info?' must navigate to the customer lookup / password reset page");

        currentUrl.Should().Contain("lookup",
            because: "the URL should contain 'lookup' to confirm correct page navigation");
    }

    [Test]
    [Category("Navigation")]
    [Description("TC-L-014: Clicking 'Register' on the login page should navigate to the registration page.")]
    public void TC_L_014_RegisterLink_ShouldNavigateToRegistrationPage()
    {
        // Act
        LoginPage.Navigate();
        LoginPage.ClickRegisterLink();

        // Assert
        var isOnRegisterPage = RegisterPage.IsOnRegisterPage();
        var currentUrl       = Driver.Url;

        ExtentReportManager.LogInfo($"Navigated URL: {currentUrl}");
        ExtentReportManager.LogInfo($"Register page displayed: {isOnRegisterPage}");

        isOnRegisterPage.Should().BeTrue(
            because: "clicking 'Register' must navigate to the user registration page");

        currentUrl.Should().Contain("register",
            because: "the URL should contain 'register' to confirm correct navigation");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 6 — END-TO-END TEST
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("E2E")]
    [Description("TC-L-015: Full login → logout cycle should return the user to the login page.")]
    public void TC_L_015_LoginThenLogout_ShouldReturnToLoginPage()
    {
        // Arrange
        var credentials = TestDataHelper.ValidUser();

        // Act — Login
        LoginPage.Navigate();
        LoginPage.Login(credentials);

        var isLoggedIn = AccountOverviewPage.IsUserLoggedIn();
        ExtentReportManager.LogInfo($"Logged in: {isLoggedIn}");

        isLoggedIn.Should().BeTrue(
            because: "precondition: user must be successfully logged in before logout can be tested");

        // Act — Logout
        AccountOverviewPage.Logout();

        // Assert — back on login page
        var isLoginPageShown = LoginPage.IsLoginPageDisplayed();
        var currentUrl       = Driver.Url;

        ExtentReportManager.LogInfo($"After logout URL: {currentUrl}");
        ExtentReportManager.LogInfo($"Login page shown: {isLoginPageShown}");

        isLoginPageShown.Should().BeTrue(
            because: "after logging out the application should redirect back to the login page");
    }
}
