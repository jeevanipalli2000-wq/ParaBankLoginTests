using Microsoft.Extensions.Configuration;
using ParaBankLoginTests.Configuration;

namespace ParaBankLoginTests.Helpers;

/// <summary>
/// Centralised configuration loader.
/// Reads appsettings.json first, then applies environment-variable overrides
/// so the same test suite runs locally (with settings file) and in CI
/// (with secrets injected as env vars) without any code changes.
/// </summary>
public static class ConfigurationLoader
{
    private static readonly Lazy<IConfigurationRoot> _root =
        new(BuildConfiguration, LazyThreadSafetyMode.ExecutionAndPublication);

    private static IConfigurationRoot BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();
    }

    /// <summary>
    /// Returns the populated <see cref="TestSettings"/> instance.
    /// CI env-vars (BROWSER, HEADLESS) are honoured as overrides.
    /// </summary>
    public static TestSettings GetTestSettings()
    {
        var settings = new TestSettings();
        _root.Value.GetSection("TestSettings").Bind(settings);

        // Allow CI to override individual knobs without touching the JSON file
        var browser = Environment.GetEnvironmentVariable("BROWSER");
        if (!string.IsNullOrWhiteSpace(browser))
            settings.Browser = browser;

        if (bool.TryParse(Environment.GetEnvironmentVariable("HEADLESS"), out var headless))
            settings.Headless = headless;

        return settings;
    }

    /// <summary>
    /// Returns the populated <see cref="CredentialSettings"/> instance.
    /// CI secrets (VALID_USERNAME, VALID_PASSWORD) override the JSON file.
    /// </summary>
    public static CredentialSettings GetCredentialSettings()
    {
        var creds = new CredentialSettings();
        _root.Value.GetSection("Credentials").Bind(creds);

        var envUser = Environment.GetEnvironmentVariable("VALID_USERNAME");
        var envPass = Environment.GetEnvironmentVariable("VALID_PASSWORD");

        if (!string.IsNullOrWhiteSpace(envUser)) creds.ValidUsername = envUser;
        if (!string.IsNullOrWhiteSpace(envPass)) creds.ValidPassword = envPass;

        return creds;
    }
}
