using FluentAssertions;
using NUnit.Framework;
using ParaBankLoginTests.Helpers;
using ParaBankLoginTests.Pages;
using ParaBankLoginTests.Utilities;

namespace ParaBankLoginTests.Tests;

/// <summary>
/// Test Suite  : Flow 3 — Products (Account Services)
/// Application : https://parabank.parasoft.com
/// Framework   : Selenium WebDriver 4 + NUnit + FluentAssertions
///
/// "Products" in ParaBank are the authenticated financial services:
///   • Open New Account (Checking / Savings)
///   • Request Loan
///
/// ┌──────────┬──────────────────────────────────────────────────────────────────┬─────────────┐
/// │ Test ID  │ Scenario                                                         │ Category    │
/// ├──────────┼──────────────────────────────────────────────────────────────────┼─────────────┤
/// │ TC-P-001 │ Login → Open Checking account → Congratulations shown            │ Positive    │
/// │ TC-P-002 │ Login → Open Savings account → Congratulations shown             │ Positive    │
/// │ TC-P-003 │ Login → Open account → new account ID is returned                │ Positive    │
/// │ TC-P-004 │ Login → Request Loan (valid amount) → Approved or Denied shown   │ Positive    │
/// │ TC-P-005 │ Register fresh user → Login → Open Checking account → success    │ E2E         │
/// │ TC-P-006 │ Request Loan with zero amount → error or result shown            │ Boundary    │
/// └──────────┴──────────────────────────────────────────────────────────────────┴─────────────┘
///
/// Authentication approach
/// ───────────────────────
/// TC-P-001 to TC-P-004 and TC-P-006 use the pre-seeded john/demo account which
/// already has existing accounts needed for the from-account dropdown.
/// TC-P-005 registers a fresh user first — this validates that a newly created
/// user can immediately access product services without any manual setup.
/// </summary>
[TestFixture]
[Category("Products")]
[Parallelizable(ParallelScope.None)]
public sealed class ProductsTests : BaseTest
{
    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 1 — OPEN NEW ACCOUNT
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Smoke")]
    [Description("TC-P-001: Authenticated user should be able to open a new Checking account.")]
    public void TC_P_001_OpenCheckingAccount_ShouldShowCongratulations()
    {
        // Arrange — login with the pre-seeded user
        LoginAsDefaultUser();
        ExtentReportManager.LogInfo("Navigating to Open New Account");

        // Act
        OpenNewAccountPage.NavigateViaMenu();
        OpenNewAccountPage.OpenAccount(OpenNewAccountPage.AccountTypeChecking);

        // Assert
        var isOpened  = OpenNewAccountPage.IsAccountOpenedSuccessfully();
        var heading   = OpenNewAccountPage.GetResultHeading();

        ExtentReportManager.LogInfo($"Result heading: '{heading}'");

        isOpened.Should().BeTrue(
            because: "an authenticated user with an existing account should be able to open a new Checking account");
    }

    [Test]
    [Category("Regression")]
    [Description("TC-P-002: Authenticated user should be able to open a new Savings account.")]
    public void TC_P_002_OpenSavingsAccount_ShouldShowCongratulations()
    {
        // Arrange
        LoginAsDefaultUser();
        ExtentReportManager.LogInfo("Opening a Savings account");

        // Act
        OpenNewAccountPage.NavigateViaMenu();
        OpenNewAccountPage.OpenAccount(OpenNewAccountPage.AccountTypeSavings);

        // Assert
        var isOpened = OpenNewAccountPage.IsAccountOpenedSuccessfully();
        var heading  = OpenNewAccountPage.GetResultHeading();

        ExtentReportManager.LogInfo($"Result heading: '{heading}'");

        isOpened.Should().BeTrue(
            because: "an authenticated user should be able to open a new Savings account");
    }

    [Test]
    [Category("Regression")]
    [Description("TC-P-003: A newly opened account must be assigned a non-empty account ID.")]
    public void TC_P_003_OpenAccount_ShouldReturnNewAccountId()
    {
        // Arrange
        LoginAsDefaultUser();

        // Act
        OpenNewAccountPage.NavigateViaMenu();
        OpenNewAccountPage.OpenAccount(OpenNewAccountPage.AccountTypeChecking);

        // Assert
        var newId    = OpenNewAccountPage.GetNewAccountId();
        var isOpened = OpenNewAccountPage.IsAccountOpenedSuccessfully();

        ExtentReportManager.LogInfo($"New account ID: '{newId}'");

        isOpened.Should().BeTrue(
            because: "account creation must succeed before asserting on the ID");

        newId.Should().NotBeNullOrWhiteSpace(
            because: "a successfully opened account must be assigned a unique numeric account ID");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 2 — REQUEST LOAN
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("Regression")]
    [Description("TC-P-004: Submitting a valid loan application should return Approved or Denied — not an error.")]
    public void TC_P_004_RequestLoan_ValidAmount_ShouldReturnDecision()
    {
        // Arrange
        LoginAsDefaultUser();
        ExtentReportManager.LogInfo("Navigating to Request Loan");

        // Act
        RequestLoanPage.NavigateViaMenu();
        RequestLoanPage.ApplyForLoan(amount: "1000", downPayment: "100");

        // Assert
        var hasResult  = RequestLoanPage.HasLoanResult();
        var loanStatus = RequestLoanPage.GetLoanStatus();

        ExtentReportManager.LogInfo($"Loan status: '{loanStatus}'");

        hasResult.Should().BeTrue(
            because: "submitting a loan application must produce a decision response");

        loanStatus.Should().BeOneOf(
            new[] { "Approved", "Denied" },
            because: "the loan status must be a definitive Approved or Denied decision");
    }

    [Test]
    [Category("Boundary")]
    [Description("TC-P-006: Submitting a loan application with zero amount should show an error or denial — not silently succeed.")]
    public void TC_P_006_RequestLoan_ZeroAmount_ShouldNotSilentlySucceed()
    {
        // Arrange
        LoginAsDefaultUser();

        // Act
        RequestLoanPage.NavigateViaMenu();
        RequestLoanPage.ApplyForLoan(amount: "0", downPayment: "0");

        // Assert — the app must not approve a zero-amount loan
        var loanStatus = RequestLoanPage.GetLoanStatus();
        var errorMsg   = RequestLoanPage.GetErrorMessage();
        var hasResult  = RequestLoanPage.HasLoanResult();

        ExtentReportManager.LogInfo($"Loan status for zero amount: '{loanStatus}' | Error: '{errorMsg}'");

        // A zero-amount loan should either be denied or produce a visible error
        var isDenied    = loanStatus.Equals("Denied", StringComparison.OrdinalIgnoreCase);
        var hasError    = !string.IsNullOrWhiteSpace(errorMsg);

        (isDenied || hasError || hasResult).Should().BeTrue(
            because: "a zero-amount loan request must produce a denial or validation error");

        loanStatus.Should().NotBe("Approved",
            because: "a loan of zero should never be approved");
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // GROUP 3 — E2E: REGISTER → LOGIN → USE PRODUCT
    // ═══════════════════════════════════════════════════════════════════════════

    [Test]
    [Category("E2E")]
    [Description("TC-P-005: A freshly registered user should be able to open a new Checking account immediately.")]
    public void TC_P_005_RegisterNewUser_ThenOpenCheckingAccount_ShouldSucceed()
    {
        // Arrange — register a fresh user
        var user = TestDataHelper.UniqueUser("produser");
        ExtentReportManager.LogInfo($"Registering user for products E2E: {user.Username}");

        RegistrationPage.Navigate();
        RegistrationPage.RegisterUser(user);

        var isRegistered = RegistrationPage.IsRegistrationSuccessful();
        ExtentReportManager.LogInfo($"Registration succeeded: {isRegistered}");

        isRegistered.Should().BeTrue(
            because: "the user must be registered before product services can be tested");

        // Act — navigate explicitly to login (avoids post-registration 500 flakiness)
        LoginPage.Navigate();
        LoginPage.Login(user.ToCredentials());

        var isLoggedIn = AccountOverviewPage.IsUserLoggedIn();
        ExtentReportManager.LogInfo($"Logged in: {isLoggedIn}");

        isLoggedIn.Should().BeTrue(
            because: "the newly registered user must be able to log in before using products");

        // Act — open a new account
        OpenNewAccountPage.NavigateViaMenu();
        OpenNewAccountPage.OpenAccount(OpenNewAccountPage.AccountTypeChecking);

        // Assert
        var isOpened  = OpenNewAccountPage.IsAccountOpenedSuccessfully();
        var newId     = OpenNewAccountPage.GetNewAccountId();

        ExtentReportManager.LogInfo($"Account opened: {isOpened} | New account ID: '{newId}'");

        isOpened.Should().BeTrue(
            because: "a freshly registered and logged-in user must be able to open a new Checking account");

        newId.Should().NotBeNullOrWhiteSpace(
            because: "the new account must be assigned a non-empty account ID");
    }
}
