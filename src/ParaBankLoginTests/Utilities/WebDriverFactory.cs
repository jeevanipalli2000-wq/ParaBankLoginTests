using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using ParaBankLoginTests.Configuration;
using ParaBankLoginTests.Enums;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;

namespace ParaBankLoginTests.Utilities;

/// <summary>
/// Factory responsible for instantiating and configuring <see cref="IWebDriver"/>.
///
/// Design decisions:
/// • Uses WebDriverManager to auto-download the correct driver binary, removing
///   the need to manually manage ChromeDriver / GeckoDriver versions in the repo.
/// • Reads all options from <see cref="TestSettings"/> so no browser config
///   leaks into test or page-object code.
/// • Supports Chrome, Firefox, and Edge to keep the suite browser-agnostic.
/// </summary>
public static class WebDriverFactory
{
    /// <summary>
    /// Creates a configured <see cref="IWebDriver"/> instance based on
    /// the supplied <paramref name="settings"/>.
    /// </summary>
    public static IWebDriver Create(TestSettings settings)
    {
        if (!Enum.TryParse<BrowserType>(settings.Browser, ignoreCase: true, out var browser))
            throw new ArgumentException(
                $"Unsupported browser '{settings.Browser}'. Valid values: Chrome, Firefox, Edge.");

        return browser switch
        {
            BrowserType.Chrome  => CreateChrome(settings),
            BrowserType.Firefox => CreateFirefox(settings),
            BrowserType.Edge    => CreateEdge(settings),
            _                   => throw new NotSupportedException($"Browser '{browser}' is not supported.")
        };
    }

    // ── Chrome ────────────────────────────────────────────────────────────────

    private static IWebDriver CreateChrome(TestSettings settings)
    {
        new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);

        var options = new ChromeOptions();

        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--disable-gpu");
        }

        options.AddArguments(
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--disable-extensions",
            "--disable-popup-blocking",
            "--start-maximized",
            "--window-size=1920,1080"
        );

        // Suppress "Chrome is being controlled by automated software" banner
        options.AddExcludedArgument("enable-automation");
        options.AddAdditionalOption("useAutomationExtension", false);

        var driver = new ChromeDriver(options);
        ApplyTimeouts(driver, settings);
        return driver;
    }

    // ── Firefox ───────────────────────────────────────────────────────────────

    private static IWebDriver CreateFirefox(TestSettings settings)
    {
        new DriverManager().SetUpDriver(new FirefoxConfig(), VersionResolveStrategy.MatchingBrowser);

        var options = new FirefoxOptions();
        if (settings.Headless)
            options.AddArgument("--headless");

        options.AddArgument("--width=1920");
        options.AddArgument("--height=1080");

        var driver = new FirefoxDriver(options);
        ApplyTimeouts(driver, settings);
        return driver;
    }

    // ── Edge ──────────────────────────────────────────────────────────────────

    private static IWebDriver CreateEdge(TestSettings settings)
    {
        new DriverManager().SetUpDriver(new EdgeConfig(), VersionResolveStrategy.MatchingBrowser);

        var options = new EdgeOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--disable-gpu");
        }

        options.AddArguments(
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--start-maximized",
            "--window-size=1920,1080"
        );

        var driver = new EdgeDriver(options);
        ApplyTimeouts(driver, settings);
        return driver;
    }

    // ── Shared ────────────────────────────────────────────────────────────────

    private static void ApplyTimeouts(IWebDriver driver, TestSettings settings)
    {
        driver.Manage().Timeouts().ImplicitWait =
            TimeSpan.FromSeconds(settings.ImplicitWaitSeconds);

        driver.Manage().Timeouts().PageLoad =
            TimeSpan.FromSeconds(settings.PageLoadTimeoutSeconds);

        driver.Manage().Timeouts().AsynchronousJavaScript =
            TimeSpan.FromSeconds(settings.ExplicitWaitSeconds);
    }
}
