using NUnit.Framework;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace TestPlaywrightENRSite.AccessibilityTests;

[TestFixture]
[Category("Accessibility")]
public class ColorContrastTests : BaseTest
{
    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Text_Color_Contrast(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert+
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test main text elements for sufficient contrast
        var textElements = Page.Locator("p, div, span, a, h1, h2, h3, h4, h5, h6");
        
        var textCount = await textElements.CountAsync();

        for (int i = 0; i < Math.Min(textCount, 10); i++)
        {
            var element = textElements.Nth(i);
            var textContent = await element.TextContentAsync();
            
            // Skip empty or very short text elements
            if (string.IsNullOrEmpty(textContent) || textContent.Trim().Length < 3)
                continue;
            if (await element.IsVisibleAsync())
            {
                var styles = await element.EvaluateAsync<dynamic>("""
                    el => {
                        const computedStyles = getComputedStyle(el);
                        return {
                            color: computedStyles.color,
                            backgroundColor: computedStyles.backgroundColor,
                            fontSize: computedStyles.fontSize
                        };
                    }
                """);

                var textColor = styles?.color?.ToString();
                var backgroundColor = styles?.backgroundColor?.ToString();
                var fontSize = styles?.fontSize?.ToString();

                // Basic visibility check - ensure text color is not same as background
                Assert.That(textColor, Is.Not.EqualTo(backgroundColor), 
                    $"Text element {i} should have different color from background on {viewport.Name}");

                // Check that colors are not transparent or undefined
                Assert.That(textColor, Is.Not.Null.And.Not.EqualTo("transparent"), 
                    $"Text element {i} should have defined color on {viewport.Name}");

                // Log color information for manual verification
                TestContext.WriteLine($"Element {i} on {viewport.Name}: color={textColor}, background={backgroundColor}, fontSize={fontSize}");

                // Basic contrast heuristic - check for very light text on light background or dark on dark
                if (IsLightColor(textColor) && IsLightColor(backgroundColor))
                {
                    TestContext.WriteLine($"Warning: Potential low contrast - light text on light background for element {i} on {viewport.Name}");
                }
                else if (IsDarkColor(textColor) && IsDarkColor(backgroundColor))
                {
                    TestContext.WriteLine($"Warning: Potential low contrast - dark text on dark background for element {i} on {viewport.Name}");
                }
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Focus_Indicator_Contrast(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test focus indicators have sufficient contrast
        var focusableElements = Page.Locator("a, button, input, [tabindex]:not([tabindex='-1'])");
        var focusableCount = await focusableElements.CountAsync();

        for (int i = 0; i < Math.Min(focusableCount, 5); i++)
        {
            var element = focusableElements.Nth(i);
            if (await element.IsVisibleAsync())
            {
                // Get styles before focus
                var beforeFocus = await element.EvaluateAsync<dynamic>("""
                    el => {
                        const styles = getComputedStyle(el);
                        return {
                            outline: styles.outline,
                            outlineColor: styles.outlineColor,
                            backgroundColor: styles.backgroundColor,
                            border: styles.border,
                            boxShadow: styles.boxShadow
                        };
                    }
                """);

                // Focus the element
                await element.FocusAsync();
                await Page.WaitForTimeoutAsync(200);

                // Get styles after focus
                var afterFocus = await element.EvaluateAsync<dynamic>("""
                    el => {
                        const styles = getComputedStyle(el);
                        return {
                            outline: styles.outline,
                            outlineColor: styles.outlineColor,
                            backgroundColor: styles.backgroundColor,
                            border: styles.border,
                            boxShadow: styles.boxShadow
                        };
                    }
                """);

                // Check that focus creates a visible change
                var outlineChanged = beforeFocus?.outline?.ToString() != afterFocus?.outline?.ToString();
                var borderChanged = beforeFocus?.border?.ToString() != afterFocus?.border?.ToString();
                var shadowChanged = beforeFocus?.boxShadow?.ToString() != afterFocus?.boxShadow?.ToString();
                var backgroundChanged = beforeFocus?.backgroundColor?.ToString() != afterFocus?.backgroundColor?.ToString();

                var hasFocusIndicator = outlineChanged || borderChanged || shadowChanged || backgroundChanged;

                Assert.That(hasFocusIndicator, Is.True, 
                    $"Element {i} should have visible focus indicator on {viewport.Name}");

                // Check focus outline color is not same as background
                var focusOutlineColor = afterFocus?.outlineColor?.ToString();
                var backgroundColor = afterFocus?.backgroundColor?.ToString();

                if (!string.IsNullOrEmpty(focusOutlineColor) && focusOutlineColor != "transparent")
                {
                    Assert.That(focusOutlineColor, Is.Not.EqualTo(backgroundColor), 
                        $"Focus outline should contrast with background for element {i} on {viewport.Name}");
                }

                TestContext.WriteLine($"Focus indicator for element {i} on {viewport.Name}: outline={afterFocus?.outline}, border={afterFocus?.border}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Link_Color_Contrast(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test links have sufficient contrast and are distinguishable
        var links = Page.Locator("a[href]");
        var linkCount = await links.CountAsync();

        for (int i = 0; i < Math.Min(linkCount, 10); i++)
        {
            var link = links.Nth(i);
            if (await link.IsVisibleAsync())
            {
                var linkStyles = await link.EvaluateAsync<dynamic>("""
                    el => {
                        const styles = getComputedStyle(el);
                        return {
                            color: styles.color,
                            backgroundColor: styles.backgroundColor,
                            textDecoration: styles.textDecoration,
                            fontWeight: styles.fontWeight
                        };
                    }
                """);

                var linkColor = linkStyles?.color?.ToString();
                var backgroundColor = linkStyles?.backgroundColor?.ToString();
                var textDecoration = linkStyles?.textDecoration?.ToString();

                // Links should have distinct color or underline
                Assert.That(linkColor, Is.Not.EqualTo(backgroundColor), 
                    $"Link {i} should have distinct color from background on {viewport.Name}");

                // Test hover state
                await link.HoverAsync();
                await Page.WaitForTimeoutAsync(200);

                var hoverStyles = await link.EvaluateAsync<dynamic>("""
                    el => {
                        const styles = getComputedStyle(el);
                        return {
                            color: styles.color,
                            textDecoration: styles.textDecoration,
                            backgroundColor: styles.backgroundColor
                        };
                    }
                """);

                var hoverColor = hoverStyles?.color?.ToString();
                var hoverDecoration = hoverStyles?.textDecoration?.ToString();
                var hoverBackground = hoverStyles?.backgroundColor?.ToString();

                // Hover should create visual change
                var hasHoverEffect = hoverColor != linkColor || 
                                   hoverDecoration != textDecoration ||
                                   hoverBackground != backgroundColor;

                if (hasHoverEffect)
                {
                    TestContext.WriteLine($"Link {i} has hover effect on {viewport.Name}");
                }

                TestContext.WriteLine($"Link {i} on {viewport.Name}: color={linkColor}, decoration={textDecoration}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Error_Message_Contrast(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Look for error states or warning messages
        var errorElements = Page.Locator(".error, .warning, .alert, [role='alert'], .text-danger, .text-warning");
        var errorCount = await errorElements.CountAsync();

        if (errorCount > 0)
        {
            for (int i = 0; i < errorCount; i++)
            {
                var errorElement = errorElements.Nth(i);
                if (await errorElement.IsVisibleAsync())
                {
                    var errorStyles = await errorElement.EvaluateAsync<dynamic>("""
                        el => {
                            const styles = getComputedStyle(el);
                            return {
                                color: styles.color,
                                backgroundColor: styles.backgroundColor,
                                borderColor: styles.borderColor
                            };
                        }
                    """);

                    var errorColor = errorStyles?.color?.ToString();
                    var backgroundColor = errorStyles?.backgroundColor?.ToString();
                    var borderColor = errorStyles?.borderColor?.ToString();

                    // Error messages should have strong contrast
                    Assert.That(errorColor, Is.Not.EqualTo(backgroundColor), 
                        $"Error message {i} should have strong contrast on {viewport.Name}");

                    // Error colors should not rely solely on color
                    var errorText = await errorElement.TextContentAsync();
                    var hasTextualIndicator = errorText?.ToLower().Contains("error") == true ||
                                            errorText?.ToLower().Contains("warning") == true ||
                                            errorText?.ToLower().Contains("required") == true;

                    if (!hasTextualIndicator)
                    {
                        // Should have other visual indicators besides color
                        var hasIcon = await errorElement.Locator("i, .icon, svg").CountAsync() > 0;
                        var hasBorder = !string.IsNullOrEmpty(borderColor) && borderColor != "transparent";

                        var hasNonColorIndicator = hasIcon || hasBorder;
                        TestContext.WriteLine($"Error message {i} has non-color indicator: {hasNonColorIndicator} on {viewport.Name}");
                    }

                    TestContext.WriteLine($"Error element {i} on {viewport.Name}: color={errorColor}, background={backgroundColor}");
                }
            }
        }

        // Test status indicators (Official/Unofficial results)
        var statusElements = Page.GetByText("Official").Or(Page.GetByText("Unofficial")).Or(Page.Locator(".status"));
        var statusCount = await statusElements.CountAsync();

        if (statusCount > 0)
        {
            for (int i = 0; i < statusCount; i++)
            {
                var statusElement = statusElements.Nth(i);
                if (await statusElement.IsVisibleAsync())
                {
                    var statusStyles = await statusElement.EvaluateAsync<dynamic>("""
                        el => {
                            const styles = getComputedStyle(el);
                            return {
                                color: styles.color,
                                backgroundColor: styles.backgroundColor,
                                fontWeight: styles.fontWeight
                            };
                        }
                    """);

                    var statusColor = statusStyles?.color?.ToString();
                    var backgroundColor = statusStyles?.backgroundColor?.ToString();

                    Assert.That(statusColor, Is.Not.EqualTo(backgroundColor), 
                        $"Status indicator {i} should have good contrast on {viewport.Name}");

                    TestContext.WriteLine($"Status element {i} on {viewport.Name}: color={statusColor}");
                }
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Vote_Progress_Bar_Contrast(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test vote progress bars and percentage displays
        var progressElements = Page.Locator("progress, .progress, [role='progressbar'], .vote-bar, .percentage-bar");
        var progressCount = await progressElements.CountAsync();

        if (progressCount > 0)
        {
            for (int i = 0; i < Math.Min(progressCount, 5); i++)
            {
                var progressElement = progressElements.Nth(i);
                if (await progressElement.IsVisibleAsync())
                {
                    var progressStyles = await progressElement.EvaluateAsync<dynamic>("""
                        el => {
                            const styles = getComputedStyle(el);
                            return {
                                backgroundColor: styles.backgroundColor,
                                color: styles.color,
                                borderColor: styles.borderColor
                            };
                        }
                    """);

                    var backgroundColor = progressStyles?.backgroundColor?.ToString();
                    var color = progressStyles?.color?.ToString();
                    var borderColor = progressStyles?.borderColor?.ToString();

                    // Progress bars should have visible boundaries
                    var hasVisibleBoundary = !string.IsNullOrEmpty(borderColor) && borderColor != "transparent" ||
                                           !string.IsNullOrEmpty(backgroundColor) && backgroundColor != "transparent";

                    Assert.That(hasVisibleBoundary, Is.True, 
                        $"Progress bar {i} should have visible boundaries on {viewport.Name}");

                    // Look for progress bar fill elements
                    var fillElements = progressElement.Locator(".progress-bar, .fill, .bar");
                    var fillCount = await fillElements.CountAsync();

                    if (fillCount > 0)
                    {
                        var fillElement = fillElements.First;
                        var fillStyles = await fillElement.EvaluateAsync<dynamic>("""
                            el => {
                                const styles = getComputedStyle(el);
                                return {
                                    backgroundColor: styles.backgroundColor,
                                    color: styles.color
                                };
                            }
                        """);

                        var fillColor = fillStyles?.backgroundColor?.ToString();
                        
                        Assert.That(fillColor, Is.Not.EqualTo(backgroundColor), 
                            $"Progress bar fill should contrast with background for bar {i} on {viewport.Name}");
                    }

                    TestContext.WriteLine($"Progress bar {i} on {viewport.Name}: bg={backgroundColor}, border={borderColor}");
                }
            }
        }

        // Test vote percentage text
        var percentageElements = Page.GetByText("%").Or(Page.Locator(".percentage")).Or(Page.Locator(".vote-percent"));
        var percentageCount = await percentageElements.CountAsync();

        if (percentageCount > 0)
        {
            for (int i = 0; i < Math.Min(percentageCount, 5); i++)
            {
                var percentageElement = percentageElements.Nth(i);
                if (await percentageElement.IsVisibleAsync())
                {
                    var percentageStyles = await percentageElement.EvaluateAsync<dynamic>("""
                        el => {
                            const styles = getComputedStyle(el);
                            return {
                                color: styles.color,
                                backgroundColor: styles.backgroundColor,
                                fontSize: styles.fontSize
                            };
                        }
                    """);

                    var textColor = percentageStyles?.color?.ToString();
                    var backgroundColor = percentageStyles?.backgroundColor?.ToString();

                    Assert.That(textColor, Is.Not.EqualTo(backgroundColor), 
                        $"Percentage text {i} should have good contrast on {viewport.Name}");

                    TestContext.WriteLine($"Percentage text {i} on {viewport.Name}: color={textColor}");
                }
            }
        }
    }

    private static IEnumerable<ViewportSettings> GetAllViewports()
    {
        var testSettings = GetTestSettings();
        return testSettings.MobileViewports.Concat(testSettings.DesktopViewports);
    }

    private static TestSettings GetTestSettings()
    {
        return GetTestSettingsStatic();
    }

    private static bool IsLightColor(string? color)
    {
        if (string.IsNullOrEmpty(color)) return false;
        
        // Simple heuristic for light colors
        return color.Contains("white") || 
               color.Contains("255") || 
               color.Contains("240") ||
               color.StartsWith("rgb(2") && (color.Contains("250") || color.Contains("240"));
    }

    private static bool IsDarkColor(string? color)
    {
        if (string.IsNullOrEmpty(color)) return false;
        
        // Simple heuristic for dark colors
        return color.Contains("black") || 
               color.StartsWith("rgb(0") ||
               color.StartsWith("rgb(1") ||
               color.Contains("rgba(0");
    }
}