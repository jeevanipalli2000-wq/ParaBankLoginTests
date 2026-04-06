using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace ParaBankLoginTests.Utilities;

/// <summary>
/// Thread-safe singleton that manages the ExtentReports HTML report lifecycle.
///
/// Usage pattern:
///   • <see cref="InitialiseReport"/> called once in [OneTimeSetUp] of the test assembly.
///   • <see cref="CreateTest"/>       called in [SetUp] of each test.
///   • <see cref="LogPass"/> / <see cref="LogFail"/> called in [TearDown].
///   • <see cref="FlushReport"/>      called once in [OneTimeTearDown].
/// </summary>
public sealed class ExtentReportManager
{
    private static ExtentReports? _extentReports;
    private static readonly object _lock = new();

    [ThreadStatic]
    private static ExtentTest? _currentTest;

    // ── Lifecycle ─────────────────────────────────────────────────────────────

    public static void InitialiseReport(string reportDirectory, string reportFileName = "TestReport.html")
    {
        lock (_lock)
        {
            if (_extentReports is not null) return;

            Directory.CreateDirectory(reportDirectory);
            var reportPath = Path.Combine(reportDirectory, reportFileName);

            var htmlReporter = new ExtentSparkReporter(reportPath);
            htmlReporter.Config.DocumentTitle = "ParaBank Login Test Report";
            htmlReporter.Config.ReportName = "Login Flow — Automation Test Results";
            htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Dark;

            _extentReports = new ExtentReports();
            _extentReports.AttachReporter(htmlReporter);
            _extentReports.AddSystemInfo("Application", "ParaBank Demo");
            _extentReports.AddSystemInfo("Environment", "QA");
            _extentReports.AddSystemInfo("Author", "SDET Candidate");
            _extentReports.AddSystemInfo("Framework", "Selenium + NUnit + C#");
        }
    }

    public static void FlushReport() => _extentReports?.Flush();

    // ── Per-Test Operations ───────────────────────────────────────────────────

    public static ExtentTest CreateTest(string testName, string? description = null)
    {
        _currentTest = _extentReports!.CreateTest(testName, description);
        return _currentTest;
    }

    public static void LogPass(string message)
        => _currentTest?.Pass(message);

    public static void LogFail(string message, string? screenshotPath = null)
    {
        if (screenshotPath is not null && File.Exists(screenshotPath))
            _currentTest?.Fail(message,
                MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
        else
            _currentTest?.Fail(message);
    }

    public static void LogInfo(string message)
        => _currentTest?.Info(message);

    public static void LogSkip(string message)
        => _currentTest?.Skip(message);

    public static void LogWarning(string message)
        => _currentTest?.Warning(message);

    public static void AddScreenshot(string screenshotPath)
    {
        if (File.Exists(screenshotPath))
            _currentTest?.AddScreenCaptureFromPath(screenshotPath);
    }

    public static void SetTestResult(NUnit.Framework.Interfaces.TestStatus status, string? screenshotPath = null)
    {
        switch (status)
        {
            case NUnit.Framework.Interfaces.TestStatus.Passed:
                LogPass("Test Passed");
                break;
            case NUnit.Framework.Interfaces.TestStatus.Failed:
                var error = TestContext.CurrentContext.Result.Message ?? "Test Failed";
                LogFail(error, screenshotPath);
                break;
            case NUnit.Framework.Interfaces.TestStatus.Skipped:
                LogSkip("Test Skipped");
                break;
            default:
                LogWarning("Unknown test outcome");
                break;
        }
    }
}
