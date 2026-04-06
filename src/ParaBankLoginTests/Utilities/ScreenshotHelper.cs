using NUnit.Framework;
using OpenQA.Selenium;

namespace ParaBankLoginTests.Utilities;

/// <summary>
/// Captures full-page screenshots and attaches them to the NUnit test report.
/// Called from BaseTest.TearDown on test failure so every failed test has
/// a visual record without any per-test boilerplate.
/// </summary>
public sealed class ScreenshotHelper
{
    private readonly IWebDriver _driver;
    private readonly string _screenshotDirectory;

    public ScreenshotHelper(IWebDriver driver, string screenshotDirectory = "Screenshots")
    {
        _driver = driver;
        _screenshotDirectory = screenshotDirectory;
        Directory.CreateDirectory(_screenshotDirectory);
    }

    /// <summary>
    /// Takes a screenshot and saves it to disk.
    /// The file is also attached to the NUnit test output for CI report visibility.
    /// </summary>
    /// <param name="testName">Used as part of the filename to identify the test.</param>
    /// <returns>Full path of the saved screenshot, or null on failure.</returns>
    public string? CaptureAndAttach(string testName)
    {
        try
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var safeName = SanitizeFileName(testName);
            var filePath = Path.Combine(_screenshotDirectory, $"{safeName}_{timestamp}.png");

            var screenshot = ((ITakesScreenshot)_driver).GetScreenshot();
            screenshot.SaveAsFile(filePath);

            // Attach to NUnit report — visible in HTML report and CI artifacts
            TestContext.AddTestAttachment(filePath, $"Screenshot: {testName}");

            TestContext.Progress.WriteLine($"[Screenshot] Saved → {filePath}");
            return filePath;
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[Screenshot] Failed to capture: {ex.Message}");
            return null;
        }
    }

    private static string SanitizeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return string.Concat(name.Select(c => invalid.Contains(c) ? '_' : c));
    }
}
