using NUnit.Framework;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.AccessibilityTests;

[TestFixture]
[Category("Accessibility")]
public class KeyboardNavigationTests : BaseTest
{
    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Tab_Navigation(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Start from the beginning of the page
        await Page.Locator("body").FocusAsync();
        
        // Get all focusable elements
        var focusableElements = Page.Locator("a, button, input, select, textarea, [tabindex]:not([tabindex='-1'])");
        var focusableCount = await focusableElements.CountAsync();

        Assert.That(focusableCount, Is.GreaterThan(0), 
            $"Page should have focusable elements on {viewport.Name}");

        // Test tab navigation through first few elements
        for (int i = 0; i < Math.Min(focusableCount, 10); i++)
        {
            await Page.Keyboard.PressAsync("Tab");
            await Page.WaitForTimeoutAsync(200);

            // Check that focus moved to a visible element
            var focusedElement = Page.Locator(":focus");
            if (await focusedElement.CountAsync() > 0)
            {
                var isFocusVisible = await focusedElement.IsVisibleAsync();
                Assert.That(isFocusVisible, Is.True, 
                    $"Focused element should be visible during tab navigation on {viewport.Name}");

                // Check that focused element has visible focus indicator
                var focusedStyle = await focusedElement.EvaluateAsync<string>(
                    "el => getComputedStyle(el).outline || getComputedStyle(el).border || getComputedStyle(el).boxShadow");
                
                Assert.That(focusedStyle, Is.Not.Empty, 
                    $"Focused element should have visible focus indicator on {viewport.Name}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Skip_Links(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Look for skip links (usually first focusable elements)
        await Page.Keyboard.PressAsync("Tab");
        var firstFocused = Page.Locator(":focus");

        if (await firstFocused.CountAsync() > 0)
        {
            var focusedText = await firstFocused.TextContentAsync();
            
            // Check if it's a skip link
            if (focusedText?.ToLower().Contains("skip") == true || 
                focusedText?.ToLower().Contains("main") == true ||
                focusedText?.ToLower().Contains("content") == true)
            {
                // Test that skip link actually works
                await Page.Keyboard.PressAsync("Enter");
                await Page.WaitForTimeoutAsync(500);

                // Verify focus moved to main content area
                var newFocused = Page.Locator(":focus");
                var newFocusedElement = await newFocused.ElementHandleAsync();
                
                Assert.That(newFocusedElement, Is.Not.Null, 
                    $"Skip link should move focus to main content on {viewport.Name}");

                TestContext.WriteLine($"Skip link functionality verified on {viewport.Name}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Focus_Indicators(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test focus indicators on different types of elements
        var elementTypes = new[] { "a", "button", "input", "[role='button']" };

        foreach (var elementType in elementTypes)
        {
            var elements = Page.Locator(elementType);
            var elementCount = await elements.CountAsync();

            if (elementCount > 0)
            {
                var firstElement = elements.First;
                if (await firstElement.IsVisibleAsync())
                {
                    // Focus the element
                    await firstElement.FocusAsync();
                    await Page.WaitForTimeoutAsync(200);

                    // Check for visible focus indicator
                    var focusStyles = await firstElement.EvaluateAsync<dynamic>("""
                        el => {
                            const styles = getComputedStyle(el);
                            return {
                                outline: styles.outline,
                                outlineWidth: styles.outlineWidth,
                                outlineStyle: styles.outlineStyle,
                                outlineColor: styles.outlineColor,
                                border: styles.border,
                                boxShadow: styles.boxShadow
                            };
                        }
                    """);

                    bool hasFocusIndicator = 
                        focusStyles?.outlineWidth != "0px" ||
                        focusStyles?.outlineStyle != "none" ||
                        focusStyles?.boxShadow?.ToString().Contains("inset") == false && 
                        !string.IsNullOrEmpty(focusStyles?.boxShadow?.ToString());

                    Assert.That(hasFocusIndicator, Is.True, 
                        $"{elementType} elements should have visible focus indicators on {viewport.Name}");
                }
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Escape_Key_Functionality(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Look for dropdowns or modal triggers
        var dropdownTriggers = Page.Locator("[data-toggle], .dropdown-toggle, button[aria-expanded], [aria-haspopup]");
        var triggerCount = await dropdownTriggers.CountAsync();

        if (triggerCount > 0)
        {
            var firstTrigger = dropdownTriggers.First;
            if (await firstTrigger.IsVisibleAsync())
            {
                // Click to open dropdown/modal
                await firstTrigger.ClickAsync();
                await Page.WaitForTimeoutAsync(500);

                // Check if something opened
                var expandedAttribute = await firstTrigger.GetAttributeAsync("aria-expanded");
                var dropdownMenu = Page.Locator(".dropdown-menu, .modal, [role='dialog'], [aria-expanded='true'] + *");

                if (expandedAttribute == "true" || await dropdownMenu.IsVisibleAsync())
                {
                    // Press Escape key
                    await Page.Keyboard.PressAsync("Escape");
                    await Page.WaitForTimeoutAsync(500);

                    // Verify dropdown/modal closed
                    var newExpandedAttribute = await firstTrigger.GetAttributeAsync("aria-expanded");
                    var isMenuStillVisible = await dropdownMenu.IsVisibleAsync();

                    Assert.That(newExpandedAttribute, Is.Not.EqualTo("true").Or.Null, 
                        $"Escape key should close dropdown on {viewport.Name}");
                    Assert.That(isMenuStillVisible, Is.False, 
                        $"Escape key should hide dropdown menu on {viewport.Name}");

                    TestContext.WriteLine($"Escape key functionality verified on {viewport.Name}");
                }
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Arrow_Key_Navigation(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Look for county list or menu items that might support arrow key navigation
        var menuItems = Page.Locator("[role='menu'] [role='menuitem'], .menu-item, .county-list a, .dropdown-menu a");
        var itemCount = await menuItems.CountAsync();

        if (itemCount > 0)
        {
            // Focus first menu item
            var firstItem = menuItems.First;
            await firstItem.FocusAsync();
            await Page.WaitForTimeoutAsync(200);

            var initialFocused = await Page.EvaluateAsync<string>(":focus").ContinueWith(t => 
                t.Exception == null ? "focused" : "not-focused");

            // Test down arrow key
            await Page.Keyboard.PressAsync("ArrowDown");
            await Page.WaitForTimeoutAsync(200);

            var newFocused = Page.Locator(":focus");
            if (await newFocused.CountAsync() > 0)
            {
                var newFocusedText = await newFocused.TextContentAsync();
                TestContext.WriteLine($"Arrow navigation moved focus to: {newFocusedText} on {viewport.Name}");

                // Test up arrow key
                await Page.Keyboard.PressAsync("ArrowUp");
                await Page.WaitForTimeoutAsync(200);

                TestContext.WriteLine($"Arrow key navigation tested on {viewport.Name}");
            }
        }

        // Test arrow keys in county selection if available
        var countyFilter = Page.Locator("input[placeholder*='Search'], input[placeholder*='counties']");
        if (await countyFilter.CountAsync() > 0)
        {
            var searchInput = countyFilter.First;
            await searchInput.FocusAsync();
            await searchInput.FillAsync("A");
            await Page.WaitForTimeoutAsync(500);

            // Test arrow keys in search results
            await Page.Keyboard.PressAsync("ArrowDown");
            await Page.WaitForTimeoutAsync(200);

            TestContext.WriteLine($"County search arrow navigation tested on {viewport.Name}");
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Enter_Space_Key_Activation(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test Enter key on links
        var links = Page.Locator("a[href]");
        if (await links.CountAsync() > 0)
        {
            var firstLink = links.First;
            if (await firstLink.IsVisibleAsync())
            {
                await firstLink.FocusAsync();
                
                var initialUrl = Page.Url;
                await Page.Keyboard.PressAsync("Enter");
                await Page.WaitForTimeoutAsync(1000);

                // Check if navigation occurred or if it's a same-page link
                var newUrl = Page.Url;
                var linkHref = await firstLink.GetAttributeAsync("href");

                if (linkHref?.StartsWith("#") == true)
                {
                    // Same-page link - check for scroll or focus change
                    TestContext.WriteLine($"Same-page link activated with Enter key on {viewport.Name}");
                }
                else if (newUrl != initialUrl)
                {
                    TestContext.WriteLine($"Link navigation with Enter key successful on {viewport.Name}");
                    // Navigate back for other tests
                    await Page.GoBackAsync();
                    await WaitForElectionDataToLoad();
                }
            }
        }

        // Test Space key on buttons
        var buttons = Page.Locator("button, [role='button']");
        if (await buttons.CountAsync() > 0)
        {
            var firstButton = buttons.First;
            if (await firstButton.IsVisibleAsync() && await firstButton.IsEnabledAsync())
            {
                await firstButton.FocusAsync();
                await Page.Keyboard.PressAsync("Space");
                await Page.WaitForTimeoutAsync(500);

                TestContext.WriteLine($"Button activation with Space key tested on {viewport.Name}");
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
}
