using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using ParaBankLoginTests.Configuration;
using ParaBankLoginTests.Helpers;
using ParaBankLoginTests.Models;
using ParaBankLoginTests.Pages;
using ParaBankLoginTests.Utilities;

namespace ParaBankLoginTests.Tests;

/// <summary>
/// Abstract base test class for all test fixtures.
///
/// Responsibilities:
///   • Creates and tears down a fresh <see cref="IWebDriver"/> per test
///     (method-level isolation — each test is independent and repeatable).
///   • Instantiates all Page Objects via a single factory call in SetUp.
///   • Captures a screenshot and logs to the ExtentReport on test failure.
///   • Manages the ExtentReport HTML report lifecycle.
///   • Exposes <see cref="LoginAs"/> helper so tests that need an authenticated
///     session can call it without duplicating the navigation+login steps.
/// </summary>
[TestFixture]
public abstract class BaseTest
{
    // ── Infrastructure ────────────────────────────────────────────────────────
    protected IWebDriver    Driver   { get; private set; } = null!;
    protected TestSettings  Settings { get; private set; } = null!;

    // ── Page Objects ──────────────────────────────────────────────────────────
    protected LoginPage            LoginPage            { get; private set; } = null!;
    protected AccountOverviewPage  AccountOverviewPage  { get; private set; } = null!;
    protected ForgotLoginPage      ForgotLoginPage      { get; private set; } = null!;
    protected RegisterPage         RegisterPage         { get; private set; } = null!;
    protected RegistrationPage     RegistrationPage     { get; private set; } = null!;
    protected OpenNewAccountPage   OpenNewAccountPage   { get; private set; } = null!;
    protected RequestLoanPage      RequestLoanPage      { get; private set; } = null!;

    // ── Helpers ───────────────────────────────────────────────────────────────
    private ScreenshotHelper _screenshotHelper = null!;

    // ── One-Time Setup / Teardown (per fixture) ───────────────────────────────

    [OneTimeSetUp]
    public void FixtureSetUp()
    {
        Settings = ConfigurationLoader.GetTestSettings();
        ExtentReportManager.InitialiseReport(
            Settings.ReportDirectory,
            $"TestReport_{DateTime.Now:yyyyMMdd_HHmm}.html");
    }

    [OneTimeTearDown]
    public void FixtureTearDown()
        => ExtentReportManager.FlushReport();

    // ── Per-Test Setup / Teardown ─────────────────────────────────────────────

    [SetUp]
    public void TestSetUp()
    {
        Settings = ConfigurationLoader.GetTestSettings();

        Driver = WebDriverFactory.Create(Settings);
        Driver.Manage().Window.Maximize();

        LoginPage           = new LoginPage(Driver);
        AccountOverviewPage = new AccountOverviewPage(Driver);
        ForgotLoginPage     = new ForgotLoginPage(Driver);
        RegisterPage        = new RegisterPage(Driver);
        RegistrationPage    = new RegistrationPage(Driver);
        OpenNewAccountPage  = new OpenNewAccountPage(Driver);
        RequestLoanPage     = new RequestLoanPage(Driver);

        _screenshotHelper = new ScreenshotHelper(Driver, Settings.ScreenshotDirectory);

        ExtentReportManager.CreateTest(
            TestContext.CurrentContext.Test.Name,
            TestContext.CurrentContext.Test.Properties.Get("Description")?.ToString());

        ExtentReportManager.LogInfo($"Browser: {Settings.Browser} | Headless: {Settings.Headless}");
        ExtentReportManager.LogInfo($"Base URL: {Settings.BaseUrl}");
    }

    [TearDown]
    public void TestTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        string? screenshotPath = null;

        if (outcome == TestStatus.Failed && Settings.ScreenshotOnFailure)
        {
            screenshotPath = _screenshotHelper.CaptureAndAttach(
                TestContext.CurrentContext.Test.Name);
        }

        ExtentReportManager.SetTestResult(outcome, screenshotPath);

        Driver?.Quit();
        Driver?.Dispose();
    }

    // ── Shared Helpers ────────────────────────────────────────────────────────

    /// <summary>
    /// Navigates to the login page and authenticates with the supplied credentials.
    /// Call this at the start of any test that requires an authenticated session.
    /// </summary>
    protected void LoginAs(UserCredentials credentials)
    {
        LoginPage.Navigate();
        LoginPage.Login(credentials);
        ExtentReportManager.LogInfo($"Logged in as: {credentials.Username}");
    }

    /// <summary>Logs in with the default pre-seeded valid user (john/demo).</summary>
    protected void LoginAsDefaultUser()
        => LoginAs(TestDataHelper.ValidUser());
}
