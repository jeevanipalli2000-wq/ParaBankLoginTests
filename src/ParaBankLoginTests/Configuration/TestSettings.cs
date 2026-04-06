namespace ParaBankLoginTests.Configuration;

/// <summary>
/// Strongly-typed model bound from appsettings.json → "TestSettings" section.
/// All test infrastructure configuration lives here — no magic strings in test code.
/// </summary>
public sealed class TestSettings
{
    public string BaseUrl { get; set; } = "https://parabank.parasoft.com/parabank/index.htm";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int ImplicitWaitSeconds { get; set; } = 10;
    public int ExplicitWaitSeconds { get; set; } = 30;
    public int PageLoadTimeoutSeconds { get; set; } = 60;
    public bool ScreenshotOnFailure { get; set; } = true;
    public string ReportDirectory { get; set; } = "TestReports";
    public string ScreenshotDirectory { get; set; } = "Screenshots";
}

/// <summary>
/// Strongly-typed model bound from appsettings.json → "Credentials" section.
/// Environment variables override these values in CI pipelines.
/// </summary>
public sealed class CredentialSettings
{
    public string ValidUsername { get; set; } = string.Empty;
    public string ValidPassword { get; set; } = string.Empty;
}
