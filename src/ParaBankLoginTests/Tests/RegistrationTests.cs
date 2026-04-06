using FluentAssertions;
using NUnit.Framework;
using ParaBankLoginTests.Helpers;
using ParaBankLoginTests.Utilities;

namespace ParaBankLoginTests.Tests;

/// <summary>
/// Test Suite  : Flow 2 — Registration
/// Application : https://parabank.parasoft.com
/// Framework   : Selenium WebDriver 4 + NUnit + FluentAssertions
///
/// ┌──────────┬────────────────────────────────────────────────────────────────┬─────────────┐
/// │ Test ID  │ Scenario                                                       │ Category    │
/// ├──────────┼────────────────────────────────────────────────────────────────┼─────────────┤
/// │ TC-R-001 │ Register first unique user → success heading shown             │ Positive    │
/// │ TC-R-002 │ Register second unique user → success heading shown            │ Positive    │
/// │ TC-R-003 │ Register user → login with same credentials → dashboard shown  │ E2E         │
/// │ TC-R-004 │ Register second user → login with same credentials → dashboard │ E2E         │
/// │ TC-R-005 │ Register with existing username → error or 500 surfaced clearly│ Negative    │
/// │ TC-R-006 │ Register with mismatched passwords → validation error shown    │ Negative    │
/// │ TC-R-007 │ Register with blank first name → validation error shown        │ Boundary    │
/// │ TC-R-008 │ Register with blank username → validation error shown          │ Boundary    │
/// └──────────┴────────────────────────────────────────────────────────────────┴─────────────┘
///
/// Internal-Error note
/// ───────────────────
/// ParaBank's demo database returns HTTP 500 "An internal error has occurred"
/// when a username already exists.  To prevent flaky timeouts:
///   1. Every positive test generates a timestamp-based unique username
///      (TestDataHelper.UniqueUser / SecondUniqueUser).
///   2. TC-R-005 deliberately reuses a username and asserts a clear error
///      instead of an inexplicable test hang.
///   3. After successful registration, tests navigate explicitly to the login
///      page before logging in — relying on the post-registration redirect is
///      fragile on the demo server.
/// </summary>
[TestFixture]
[Category("Registration")]
[Parallelizable(ParallelScope.None)]
public sealed class RegistrationTests : BaseTest
{
    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 1 — POSITIVE TESTS
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Smoke")]
    [Description("TC-R-001: Registering a brand-new user should show the Welcome success heading.")]
    public void TC_R_001_RegisterFirstUniqueUser_ShouldShowSuccessHeading()
    {
        // Arrange
        var user = TestDataHelper.UniqueUser("user1");
        ExtentReportManager.LogInfo($"Registering user: {user.Username}");

        // Act
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        // Assert
        var isSuccess = RegistrationPage.IsRegistrationSuccessful();
        var heading   = RegistrationPage.GetPageHeading();

        ExtentReportManager.LogInfo($"Result heading: '{heading}'");

        isSuccess.Should().BeTrue(
            because: "a valid registration with unique credentials should show the Welcome heading");
    }

    [Test]
    [Category("Smoke")]
    [Description("TC-R-002: Registering a second distinct unique user should also succeed.")]
    public void TC_R_002_RegisterSecondUniqueUser_ShouldShowSuccessHeading()
    {
        // Arrange
        var user = TestDataHelper.SecondUniqueUser();
        ExtentReportManager.LogInfo($"Registering second user: {user.Username}");

        // Act
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        // Assert
        var isSuccess = RegistrationPage.IsRegistrationSuccessful();
        var heading   = RegistrationPage.GetPageHeading();

        ExtentReportManager.LogInfo($"Result heading: '{heading}'");

        isSuccess.Should().BeTrue(
            because: "a second unique registration should succeed independently of the first");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 2 — REGISTER THEN LOGIN (E2E)
    // Each test registers a fresh user and immediately logs in with the same
    // credentials to validate the full register→login journey.
    // Navigating explicitly to the login page after registration avoids the
    // intermittent 500 error caused by the post-registration redirect state.
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("E2E")]
    [Description("TC-R-003: Register first user then login with same credentials — dashboard must be shown.")]
    public void TC_R_003_RegisterFirstUser_ThenLoginWithSameCredentials_ShouldReachDashboard()
    {
        // Arrange
        var user = TestDataHelper.UniqueUser("e2euser1");
        ExtentReportManager.LogInfo($"Registering user for E2E: {user.Username}");

        // Act — Register
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        var isRegistered = RegistrationPage.IsRegistrationSuccessful();
        ExtentReportManager.LogInfo($"Registration succeeded: {isRegistered}");

        isRegistered.Should().BeTrue(
            because: "the user must be registered before the login step can be validated");

        // Act — Navigate explicitly to login page (avoids post-registration 500 flakiness)
        LoginPage.Navigate();
        LoginPage.Login(user.ToCredentials());

        // Assert
        var isLoggedIn = AccountOverviewPage.IsUserLoggedIn();
        ExtentReportManager.LogInfo($"Logged in after registration: {isLoggedIn}");

        isLoggedIn.Should().BeTrue(
            because: "credentials created during registration must be immediately usable for login");
    }

    [Test]
    [Category("E2E")]
    [Description("TC-R-004: Register second user then login with same credentials — dashboard must be shown.")]
    public void TC_R_004_RegisterSecondUser_ThenLoginWithSameCredentials_ShouldReachDashboard()
    {
        // Arrange
        var user = TestDataHelper.SecondUniqueUser();
        ExtentReportManager.LogInfo($"Registering second user for E2E: {user.Username}");

        // Act — Register
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        var isRegistered = RegistrationPage.IsRegistrationSuccessful();
        ExtentReportManager.LogInfo($"Registration succeeded: {isRegistered}");

        isRegistered.Should().BeTrue(
            because: "the second user must be registered before login can be validated");

        // Act — Navigate explicitly to login page
        LoginPage.Navigate();
        LoginPage.Login(user.ToCredentials());

        // Assert
        var isLoggedIn = AccountOverviewPage.IsUserLoggedIn();
        ExtentReportManager.LogInfo($"Logged in after registration: {isLoggedIn}");

        isLoggedIn.Should().BeTrue(
            because: "the second registered user's credentials must be immediately usable for login");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 3 — NEGATIVE TESTS
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Negative")]
    [Description("TC-R-005: Registering with an already-used username should show an error (not silently 500).")]
    public void TC_R_005_DuplicateUsername_ShouldShowError()
    {
        // Arrange — register the user once successfully
        var user = TestDataHelper.UniqueUser("dupuser");
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        var firstSuccess = RegistrationPage.IsRegistrationSuccessful();
        ExtentReportManager.LogInfo($"First registration succeeded: {firstSuccess}");
        firstSuccess.Should().BeTrue(because: "the first registration must succeed before duplicating");

        // Act — attempt to register the same username again
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);   // same username

        // Assert — must surface an error, not a successful registration
        var isServerError     = RegistrationPage.IsInternalServerError();
        var isValidationError = RegistrationPage.AreValidationErrorsDisplayed();
        var usernameError     = RegistrationPage.GetUsernameError();
        var allErrors         = RegistrationPage.GetAllErrorMessages();

        ExtentReportManager.LogInfo($"Internal server error shown: {isServerError}");
        ExtentReportManager.LogInfo($"Validation errors shown: {isValidationError} | '{allErrors}'");
        ExtentReportManager.LogInfo($"Username error text: '{usernameError}'");

        // ParaBank either shows a validation error OR an internal server error for duplicate usernames.
        // Either response is acceptable — the key requirement is that login did NOT succeed.
        var registrationShouldNotSucceed = RegistrationPage.IsRegistrationSuccessful();
        registrationShouldNotSucceed.Should().BeFalse(
            because: "a duplicate username must never result in a successful second registration");

        (isServerError || isValidationError).Should().BeTrue(
            because: "the application must signal an error when a duplicate username is submitted");
    }

    [Test]
    [Category("Negative")]
    [Description("TC-R-006: Passwords that do not match should show a password mismatch validation error.")]
    public void TC_R_006_MismatchedPasswords_ShouldShowValidationError()
    {
        // Arrange
        var user = TestDataHelper.UniqueUser("mismatch");

        // Act
        RegistrationPage.Navigate();
        RegistrationPage.RegisterWithMismatchedPassword(user, "DifferentPass@999");

        // Assert
        var isSuccess      = RegistrationPage.IsRegistrationSuccessful();
        var passwordError  = RegistrationPage.GetPasswordError();
        var hasAnyError    = RegistrationPage.AreValidationErrorsDisplayed();

        ExtentReportManager.LogInfo($"Registration succeeded (should be false): {isSuccess}");
        ExtentReportManager.LogInfo($"Password error: '{passwordError}'");

        isSuccess.Should().BeFalse(
            because: "mismatched passwords must prevent registration");

        hasAnyError.Should().BeTrue(
            because: "a password mismatch must trigger a visible validation error");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 4 — BOUNDARY / BLANK FIELD TESTS
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Boundary")]
    [Description("TC-R-007: Submitting registration with a blank first name should show a validation error.")]
    public void TC_R_007_BlankFirstName_ShouldShowValidationError()
    {
        // Arrange — build a valid user then clear the first name
        var user = TestDataHelper.UniqueUser("blankfn") with { FirstName = "" };

        // Act
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        // Assert
        var isSuccess   = RegistrationPage.IsRegistrationSuccessful();
        var hasErrors   = RegistrationPage.AreValidationErrorsDisplayed();
        var allErrors   = RegistrationPage.GetAllErrorMessages();

        ExtentReportManager.LogInfo($"Succeeded (should be false): {isSuccess} | Errors: '{allErrors}'");

        isSuccess.Should().BeFalse(
            because: "first name is a required field and must block registration when blank");

        hasErrors.Should().BeTrue(
            because: "a blank required field must produce a visible validation error");
    }

    [Test]
    [Category("Boundary")]
    [Description("TC-R-008: Submitting registration with a blank username should show a validation error.")]
    public void TC_R_008_BlankUsername_ShouldShowValidationError()
    {
        // Arrange
        var user = TestDataHelper.UniqueUser("blankun") with { Username = "" };

        // Act
        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        // Assert
        var isSuccess      = RegistrationPage.IsRegistrationSuccessful();
        var hasErrors      = RegistrationPage.AreValidationErrorsDisplayed();
        var usernameError  = RegistrationPage.GetUsernameError();
        var allErrors      = RegistrationPage.GetAllErrorMessages();

        ExtentReportManager.LogInfo($"Succeeded (should be false): {isSuccess} | Username error: '{usernameError}'");

        isSuccess.Should().BeFalse(
            because: "username is a required field and must block registration when blank");

        hasErrors.Should().BeTrue(
            because: "a blank username must produce a visible validation error");
    }
}
