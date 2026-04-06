using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ParaBankLoginTests.Utilities;

/// <summary>
/// Centralised explicit-wait helper.
///
/// Design decisions:
/// • Uses only <see cref="WebDriverWait"/> with lambda conditions — zero dependency
///   on the deprecated SeleniumExtras.WaitHelpers package.
/// • Selenium 4 ships its own WebDriverWait which fully supports lambda-based
///   Until() — no third-party shim required.
/// • Every method accepts an optional timeout that falls back to the value
///   supplied by <see cref="Configuration.TestSettings.ExplicitWaitSeconds"/>.
/// </summary>
public sealed class WaitHelper
{
    private readonly IWebDriver _driver;
    private readonly int _defaultTimeoutSeconds;

    public WaitHelper(IWebDriver driver, int defaultTimeoutSeconds = 30)
    {
        _driver = driver;
        _defaultTimeoutSeconds = defaultTimeoutSeconds;
    }

    // ── Visibility ────────────────────────────────────────────────────────────

    /// <summary>Waits until the element is visible in the DOM and returns it.</summary>
    public IWebElement WaitForElementVisible(By by, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
        {
            try
            {
                var el = driver.FindElement(by);
                return el.Displayed ? el : null;
            }
            catch (NoSuchElementException)            { return null; }
            catch (StaleElementReferenceException)    { return null; }
        })!;
    }

    /// <summary>Waits until the element is present in the DOM (may still be hidden).</summary>
    public IWebElement WaitForElementPresent(By by, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
        {
            try   { return driver.FindElement(by); }
            catch (NoSuchElementException) { return null; }
        })!;
    }

    /// <summary>Waits until the element is both visible and enabled (safe to click).</summary>
    public IWebElement WaitForElementClickable(By by, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
        {
            try
            {
                var el = driver.FindElement(by);
                return (el.Displayed && el.Enabled) ? el : null;
            }
            catch (NoSuchElementException)            { return null; }
            catch (StaleElementReferenceException)    { return null; }
        })!;
    }

    // ── Invisibility ──────────────────────────────────────────────────────────

    /// <summary>
    /// Waits until the element is no longer displayed (e.g. a loading spinner).
    /// Returns true once invisible.
    /// </summary>
    public bool WaitForElementInvisible(By by, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
        {
            try   { return !driver.FindElement(by).Displayed; }
            catch (NoSuchElementException)            { return true; }
            catch (StaleElementReferenceException)    { return true; }
        });
    }

    // ── URL ───────────────────────────────────────────────────────────────────

    /// <summary>Waits until the current URL contains <paramref name="fragment"/>.</summary>
    public bool WaitForUrlContains(string fragment, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
            driver.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Waits until the current URL exactly matches <paramref name="url"/>.</summary>
    public bool WaitForUrl(string url, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
            driver.Url.Equals(url, StringComparison.OrdinalIgnoreCase));
    }

    // ── Title ─────────────────────────────────────────────────────────────────

    /// <summary>Waits until the page title contains <paramref name="titleFragment"/>.</summary>
    public bool WaitForTitleContains(string titleFragment, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
            driver.Title.Contains(titleFragment, StringComparison.OrdinalIgnoreCase));
    }

    // ── Text ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// Waits until the element's visible text contains <paramref name="text"/>.
    /// Useful for asserting dynamic content after an async response.
    /// </summary>
    public bool WaitForTextPresent(By by, string text, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(driver =>
        {
            try   { return driver.FindElement(by).Text.Contains(text, StringComparison.Ordinal); }
            catch (NoSuchElementException)            { return false; }
            catch (StaleElementReferenceException)    { return false; }
        });
    }

    // ── Staleness ─────────────────────────────────────────────────────────────

    /// <summary>Waits until the given <paramref name="element"/> is stale (removed from DOM).</summary>
    public bool WaitForStaleness(IWebElement element, int? timeoutSeconds = null)
    {
        return CreateWait(timeoutSeconds).Until(d =>
        {
            try   { _ = element.TagName; return false; }   // still attached
            catch (StaleElementReferenceException) { return true; }
        });
    }

    // ── Generic ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Waits for any custom <paramref name="condition"/> to return a truthy value.
    /// Use when the built-in methods do not cover a specific scenario.
    /// </summary>
    public T WaitFor<T>(Func<IWebDriver, T> condition, int? timeoutSeconds = null)
        => CreateWait(timeoutSeconds).Until(condition);

    // ── Private ───────────────────────────────────────────────────────────────

    private WebDriverWait CreateWait(int? timeoutSeconds)
    {
        var timeout = TimeSpan.FromSeconds(timeoutSeconds ?? _defaultTimeoutSeconds);
        return new WebDriverWait(_driver, timeout)
        {
            PollingInterval = TimeSpan.FromMilliseconds(500),
            Message         = $"Condition not satisfied within {timeout.TotalSeconds}s"
        };
    }
}
