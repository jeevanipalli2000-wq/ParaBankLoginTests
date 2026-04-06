using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ParaBankLoginTests.Configuration;
using ParaBankLoginTests.Helpers;
using ParaBankLoginTests.Utilities;

namespace ParaBankLoginTests.Pages;

/// <summary>
/// Abstract base for every Page Object in the suite.
///
/// Responsibilities:
///   • Holds the <see cref="IWebDriver"/> reference.
///   • Exposes a <see cref="WaitHelper"/> pre-configured with project defaults.
///   • Provides protected helper methods for Click, Fill, GetText etc.,
///     keeping synchronisation logic out of Page Object subclasses.
///   • Navigation to the base URL lives here so subclasses just call
///     <see cref="NavigateToBaseUrl"/> without knowing the URL string.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WaitHelper Wait;
    protected readonly TestSettings Settings;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Settings = ConfigurationLoader.GetTestSettings();
        Wait = new WaitHelper(driver, Settings.ExplicitWaitSeconds);
    }

    // ── Navigation ────────────────────────────────────────────────────────────

    protected void NavigateToBaseUrl()
        => Driver.Navigate().GoToUrl(Settings.BaseUrl);

    // ── Element Interaction Helpers ───────────────────────────────────────────

    /// <summary>
    /// Waits for the element to be clickable, clears it, then types the value.
    /// Explicit wait prevents StaleElementReference and timing race conditions.
    /// </summary>
    protected void FillField(By locator, string value)
    {
        var element = Wait.WaitForElementClickable(locator);
        element.Clear();
        element.SendKeys(value);
    }

    /// <summary>
    /// Waits for the element to be clickable, then clicks it.
    /// </summary>
    protected void ClickElement(By locator)
    {
        var element = Wait.WaitForElementClickable(locator);
        element.Click();
    }

    /// <summary>
    /// Waits for the element to be visible and returns its trimmed inner text.
    /// </summary>
    protected string GetElementText(By locator)
    {
        var element = Wait.WaitForElementVisible(locator);
        return element.Text.Trim();
    }

    /// <summary>
    /// Returns true if the element is currently displayed in the viewport.
    /// Does NOT throw if the element is absent — returns false instead.
    /// </summary>
    protected bool IsElementDisplayed(By locator)
    {
        try
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(3))
            {
                PollingInterval = TimeSpan.FromMilliseconds(300)
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
            // Lambda-based condition — no SeleniumExtras dependency needed
            var element = wait.Until(d => d.FindElement(locator));
            return element.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Returns the value of an HTML attribute on an element.
    /// </summary>
    protected string? GetAttribute(By locator, string attributeName)
    {
        var element = Wait.WaitForElementPresent(locator);
        return element.GetAttribute(attributeName);
    }

    /// <summary>
    /// Returns the current value inside an input field.
    /// </summary>
    protected string GetInputValue(By locator)
        => GetAttribute(locator, "value") ?? string.Empty;
}
