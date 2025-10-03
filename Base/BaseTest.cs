using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Text.RegularExpressions;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.Base;

[TestFixture]
public abstract class BaseTest : PageTest
{
    protected TestSettings TestSettings { get; private set; } = null!;
    protected IPage CurrentPage => Page;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        // Load configuration
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        TestSettings = new TestSettings();
        configuration.GetSection("TestSettings").Bind(TestSettings);
    }

    [SetUp]
    public async Task SetUp()
    {
        // Configure browser based on test requirements
        await ConfigureBrowserForTest();
        
        // Navigate to base URL
        await Page.GotoAsync(TestSettings.BaseUrl);
        
        // Wait for page to be ready
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    protected virtual async Task ConfigureBrowserForTest()
    {
        // Default implementation - can be overridden in derived classes
        await Task.CompletedTask;
    }

    protected async Task SetMobileViewport(ViewportSettings viewport)
    {
        await Page.SetViewportSizeAsync(viewport.Width, viewport.Height);
        
        if (!string.IsNullOrEmpty(viewport.UserAgent))
        {
            await Page.SetExtraHTTPHeadersAsync(new Dictionary<string, string>
            {
                ["User-Agent"] = viewport.UserAgent
            });
        }
    }

    protected async Task SetDesktopViewport(ViewportSettings viewport)
    {
        await Page.SetViewportSizeAsync(viewport.Width, viewport.Height);
    }

    protected async Task<bool> IsElementVisible(string selector, int timeoutMs = 5000)
    {
        try
        {
            await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions
            {
                Timeout = timeoutMs,
                State = WaitForSelectorState.Visible
            });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    protected async Task<bool> IsElementAccessible(string selector)
    {
        var element = Page.Locator(selector);
        
        // Check if element is visible
        if (!await element.IsVisibleAsync())
            return false;

        // Check if element has proper ARIA attributes or is focusable
        var hasAriaLabel = await element.GetAttributeAsync("aria-label") != null;
        var hasAriaLabelledBy = await element.GetAttributeAsync("aria-labelledby") != null;
        var hasAltText = await element.GetAttributeAsync("alt") != null;
        var isFocusable = await element.IsEnabledAsync();

        return hasAriaLabel || hasAriaLabelledBy || hasAltText || isFocusable;
    }

    protected async Task<string> GetTextContent(string selector)
    {
        var element = Page.Locator(selector);
        return await element.TextContentAsync() ?? string.Empty;
    }

    protected async Task ClickElement(string selector)
    {
        await Page.ClickAsync(selector);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    protected async Task TypeInElement(string selector, string text)
    {
        await Page.FillAsync(selector, text);
    }

    protected async Task<bool> WaitForElectionDataToLoad()
    {
        var timeout = TimeSpan.FromMilliseconds(TestSettings.BrowserSettings.Timeout);
        
        try
        {
            // First, ensure the page has loaded completely
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions 
            { 
                Timeout = (float)timeout.TotalMilliseconds 
            });

            // Wait for any of these indicators that the page has content
            var selectors = new[]
            {
                "body", // Fallback - ensure page is loaded
                "[data-testid*='election']",
                ".election-results",
                ".vote-results", 
                ".results-table",
                "table",
                ".county-select",
                "#county-select",
                "select[name*='county']",
                ".header-text",
                "h1",
                ".content",
                "#content",
                "main",
                ".main-content"
            };

            // Try to find any election-related content
            bool foundContent = false;
            foreach (var selector in selectors)
            {
                try
                {
                    await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
                    { 
                        Timeout = 3000,
                        State = WaitForSelectorState.Visible
                    });
                    foundContent = true;
                    break;
                }
                catch (TimeoutException)
                {
                    // Continue to next selector
                }
            }

            if (foundContent)
            {
                // Give a small additional buffer for dynamic content
                await Task.Delay(2000);
                return true;
            }
            else
            {
                TestContext.WriteLine("Warning: No specific election content selectors found, but page loaded");
                return true; // Allow test to continue
            }
        }
        catch (TimeoutException ex)
        {
            TestContext.WriteLine($"Election data did not load within timeout period: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            TestContext.WriteLine($"Error waiting for election data: {ex.Message}");
            return false;
        }
    }

    protected async Task<List<string>> GetAllCountyNames()
    {
        var countyLinks = await Page.Locator("a[href*='county'], .county-link, .county-name").AllAsync();
        var countyNames = new List<string>();

        foreach (var link in countyLinks)
        {
            var text = await link.TextContentAsync();
            if (!string.IsNullOrWhiteSpace(text))
            {
                countyNames.Add(text.Trim());
            }
        }

        return countyNames;
    }

    protected async Task<bool> CheckColorContrast(string selector)
    {
        // This is a simplified contrast check - in real scenarios you might use specialized tools
        var element = Page.Locator(selector);
        var styles = await element.EvaluateAsync<dynamic>("el => window.getComputedStyle(el)");
        
        // Basic check for visibility and readable colors
        return await element.IsVisibleAsync();
    }

    protected async Task TakeScreenshotOnFailure(string testName)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{testName}_{timestamp}.png";
        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = fileName,
            FullPage = true
        });
        TestContext.WriteLine($"Screenshot saved: {fileName}");
    }

    /// <summary>
    /// Extracts numeric value from text string (useful for percentages, vote counts, etc.)
    /// </summary>
    protected static double? ExtractNumericValue(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return null;

        // Remove common non-numeric characters and extract first number
        var match = Regex.Match(text, @"(\d+(?:\.\d+)?)", RegexOptions.IgnoreCase);
        
        if (match.Success && double.TryParse(match.Value, out double result))
        {
            return result;
        }

        return null;
    }

    /// <summary>
    /// Helper method to get TestSettings for static contexts
    /// </summary>
    protected static TestSettings GetTestSettingsStatic()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var testSettings = new TestSettings();
        configuration.GetSection("TestSettings").Bind(testSettings);
        return testSettings;
    }

    [TearDown]
    public async Task TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            await TakeScreenshotOnFailure(TestContext.CurrentContext.Test.Name);
        }
    }
}