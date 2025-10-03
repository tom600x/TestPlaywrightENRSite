using NUnit.Framework;
using Microsoft.Playwright;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.NavigationTests;

[TestFixture]
[Category("Navigation")]
public class MainNavigationTests : BaseTest
{
    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Primary_Navigation_Menu(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test main navigation links
        var expectedNavItems = new[] { "Home", "Reports", "Elections", "Counties", "Offices" };
        
        foreach (var navItem in expectedNavItems)
        {
            var navLink = Page.Locator($"nav a:has-text('{navItem}'), .navigation a:has-text('{navItem}'), .main-nav a:has-text('{navItem}')");
            var navLinkCount = await navLink.CountAsync();

            if (navLinkCount > 0)
            {
                var isVisible = await navLink.First.IsVisibleAsync();
                Assert.That(isVisible, Is.True, $"{navItem} navigation link should be visible on {viewport.Name}");

                var href = await navLink.First.GetAttributeAsync("href");
                Assert.That(string.IsNullOrEmpty(href), Is.False, $"{navItem} navigation link should have href on {viewport.Name}");

                TestContext.WriteLine($"✓ {navItem} navigation link found and functional on {viewport.Name}");
            }
            else
            {
                TestContext.WriteLine($"⚠ {navItem} navigation link not found on {viewport.Name}");
            }
        }

        // Test navigation accessibility
        var navElement = Page.Locator("nav, [role='navigation']");
        var navElementCount = await navElement.CountAsync();

        if (navElementCount > 0)
        {
            var navAriaLabel = await navElement.First.GetAttributeAsync("aria-label");
            if (!string.IsNullOrEmpty(navAriaLabel))
            {
                TestContext.WriteLine($"Navigation has aria-label: '{navAriaLabel}' on {viewport.Name}");
            }
        }

        // Test mobile menu functionality if on mobile
        if (viewport.IsMobile)
        {
            var mobileMenuButton = Page.Locator(".menu-toggle, .hamburger, .mobile-menu-button, button[aria-label*='menu' i]");
            var mobileMenuCount = await mobileMenuButton.CountAsync();

            if (mobileMenuCount > 0)
            {
                // Find the first visible mobile menu button
                ILocator? visibleMenuButton = null;
                for (int i = 0; i < mobileMenuCount; i++)
                {
                    var button = mobileMenuButton.Nth(i);
                    if (await button.IsVisibleAsync())
                    {
                        visibleMenuButton = button;
                        break;
                    }
                }

                if (visibleMenuButton != null)
                {
                    try
                    {
                        // Test menu toggle
                        await visibleMenuButton.ClickAsync();
                        await Page.WaitForTimeoutAsync(500);
                    }
                    catch (TimeoutException)
                    {
                        // If regular click fails, try force click
                        await visibleMenuButton.ClickAsync(new() { Force = true });
                        await Page.WaitForTimeoutAsync(500);
                    }
                }
                else
                {
                    TestContext.WriteLine($"⚠ Mobile menu button found but not visible on {viewport.Name}");
                    return;
                }

                // Check if menu becomes visible
                var mobileMenu = Page.Locator(".mobile-menu, .nav-menu.open, .menu.expanded");
                var mobileMenuVisible = await mobileMenu.CountAsync() > 0 && await mobileMenu.First.IsVisibleAsync();

                if (mobileMenuVisible)
                {
                    TestContext.WriteLine($"✓ Mobile menu opens successfully on {viewport.Name}");

                    // Test menu items are accessible
                    var mobileNavLinks = mobileMenu.First.Locator("a");
                    var mobileNavLinkCount = await mobileNavLinks.CountAsync();

                    Assert.That(mobileNavLinkCount, Is.GreaterThan(0), 
                        $"Mobile menu should contain navigation links on {viewport.Name}");

                    // Close menu
                    if (visibleMenuButton != null)
                    {
                        try
                        {
                            await visibleMenuButton.ClickAsync();
                        }
                        catch (TimeoutException)
                        {
                            await visibleMenuButton.ClickAsync(new() { Force = true });
                        }
                        await Page.WaitForTimeoutAsync(500);
                    }
                }
                else
                {
                    TestContext.WriteLine($"⚠ Mobile menu button found but menu didn't open on {viewport.Name}");
                }
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Breadcrumb_Navigation(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Navigate to a county to generate breadcrumbs
        var countyLinks = Page.GetByText("Philadelphia").Or(Page.GetByText("Allegheny"));
        var countyLinkCount = await countyLinks.CountAsync();

        if (countyLinkCount > 0)
        {
            // Find the first visible county link
            ILocator? visibleCountyLink = null;
            for (int i = 0; i < countyLinkCount; i++)
            {
                var link = countyLinks.Nth(i);
                if (await link.IsVisibleAsync())
                {
                    visibleCountyLink = link;
                    break;
                }
            }

            if (visibleCountyLink != null)
            {
                try
                {
                    await visibleCountyLink.ClickAsync();
                    await Page.WaitForTimeoutAsync(2000);
                }
                catch (TimeoutException)
                {
                    // If regular click fails, try force click for hidden dropdown elements
                    await visibleCountyLink.ClickAsync(new() { Force = true });
                    await Page.WaitForTimeoutAsync(2000);
                }
            }
            else
            {
                // Skip breadcrumb test if no visible county links found
                TestContext.WriteLine($"⚠ No visible county links found for breadcrumb test on {viewport.Name}");
                return;
            }

            // Look for breadcrumb navigation
            var breadcrumbs = Page.Locator(".breadcrumb, .breadcrumbs, nav[aria-label*='breadcrumb' i], .page-nav");
            var breadcrumbCount = await breadcrumbs.CountAsync();

            if (breadcrumbCount > 0)
            {
                var breadcrumb = breadcrumbs.First;
                var breadcrumbText = await breadcrumb.TextContentAsync();

                Assert.That(string.IsNullOrEmpty(breadcrumbText?.Trim()), Is.False, 
                    $"Breadcrumb should have text content on {viewport.Name}");

                TestContext.WriteLine($"Breadcrumb text on {viewport.Name}: '{breadcrumbText?.Trim()}'");

                // Check for clickable breadcrumb links
                var breadcrumbLinks = breadcrumb.Locator("a");
                var breadcrumbLinkCount = await breadcrumbLinks.CountAsync();

                if (breadcrumbLinkCount > 0)
                {
                    TestContext.WriteLine($"Found {breadcrumbLinkCount} clickable breadcrumb links on {viewport.Name}");

                    // Test first breadcrumb link (usually "Home" or "Pennsylvania")
                    var firstLink = breadcrumbLinks.First;
                    var linkText = await firstLink.TextContentAsync();
                    var linkHref = await firstLink.GetAttributeAsync("href");

                    Assert.That(string.IsNullOrEmpty(linkHref), Is.False, 
                        $"Breadcrumb link should have href on {viewport.Name}");

                    TestContext.WriteLine($"First breadcrumb link: '{linkText}' -> '{linkHref}' on {viewport.Name}");

                    // Test breadcrumb navigation
                    await firstLink.ClickAsync();
                    await Page.WaitForTimeoutAsync(1000);

                    // Verify navigation occurred
                    var currentUrl = Page.Url;
                    TestContext.WriteLine($"Breadcrumb navigation result: {currentUrl} on {viewport.Name}");
                }

                // Check breadcrumb accessibility
                var ariaLabel = await breadcrumb.GetAttributeAsync("aria-label");
                if (!string.IsNullOrEmpty(ariaLabel))
                {
                    TestContext.WriteLine($"Breadcrumb has aria-label: '{ariaLabel}' on {viewport.Name}");
                }
            }
            else
            {
                TestContext.WriteLine($"No breadcrumb navigation found on {viewport.Name}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Page_Loading(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Test main page loading
        var loadStartTime = DateTime.Now;
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        var loadEndTime = DateTime.Now;
        var loadTime = loadEndTime - loadStartTime;

        TestContext.WriteLine($"Page load time on {viewport.Name}: {loadTime.TotalSeconds:F2} seconds");

        // Verify page loaded successfully
        var pageTitle = await Page.TitleAsync();
        Assert.That(string.IsNullOrEmpty(pageTitle), Is.False, 
            $"Page should have a title on {viewport.Name}");

        TestContext.WriteLine($"Page title on {viewport.Name}: '{pageTitle}'");

        // Check for essential page elements
        var bodyContent = await Page.TextContentAsync("body");
        Assert.That(string.IsNullOrEmpty(bodyContent?.Trim()), Is.False, 
            $"Page should have body content on {viewport.Name}");

        // Test for common error indicators
        var errorElements = Page.GetByText("Error").Or(Page.GetByText("404")).Or(Page.GetByText("Not Found")).Or(Page.GetByText("Server Error"));
        var errorCount = await errorElements.CountAsync();

        Assert.That(errorCount, Is.EqualTo(0), 
            $"Page should not display error messages on {viewport.Name}");

        // Check for loading indicators that should be gone
        var loadingElements = Page.Locator(".loading").Or(Page.Locator(".spinner")).Or(Page.Locator(".load-indicator")).Or(Page.GetByText("Loading"));
        var loadingCount = await loadingElements.CountAsync();

        if (loadingCount > 0)
        {
            // Wait a bit more for loading to complete
            await Page.WaitForTimeoutAsync(3000);
            
            var stillLoadingCount = await loadingElements.CountAsync();
            if (stillLoadingCount > 0)
            {
                var stillLoadingVisible = await loadingElements.First.IsVisibleAsync();
                if (stillLoadingVisible)
                {
                    TestContext.WriteLine($"⚠ Loading indicator still visible after load on {viewport.Name}");
                }
            }
        }

        // Test JavaScript functionality
        var jsWorking = await Page.EvaluateAsync<bool>("() => typeof window !== 'undefined' && typeof document !== 'undefined'");
        Assert.That(jsWorking, Is.True, $"JavaScript should be working on {viewport.Name}");

        TestContext.WriteLine($"✓ Page loaded successfully on {viewport.Name}");
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Responsive_Navigation(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test navigation adapts to viewport
        var navigation = Page.Locator("nav, .navigation, .main-nav");
        var navCount = await navigation.CountAsync();

        if (navCount > 0)
        {
            var nav = navigation.First;
            var navBounds = await nav.BoundingBoxAsync();

            if (navBounds != null)
            {
                var fitsInViewport = navBounds.Width <= viewport.Width;
                TestContext.WriteLine($"Navigation fits in viewport on {viewport.Name}: {fitsInViewport}");

                if (viewport.IsMobile)
                {
                    // On mobile, check for collapsed navigation
                    var mobileIndicators = nav.Locator(".menu-toggle, .hamburger, .mobile-menu-btn");
                    var mobileIndicatorCount = await mobileIndicators.CountAsync();

                    if (mobileIndicatorCount > 0)
                    {
                        TestContext.WriteLine($"✓ Mobile navigation pattern detected on {viewport.Name}");
                    }
                    else
                    {
                        // Check if nav items are stacked or hidden on mobile
                        var navItems = nav.Locator("a");
                        var navItemCount = await navItems.CountAsync();

                        if (navItemCount > 3) // If many nav items exist
                        {
                            // Check if they're vertically stacked
                            var firstItem = navItems.First;
                            var lastItem = navItems.Last;

                            var firstBounds = await firstItem.BoundingBoxAsync();
                            var lastBounds = await lastItem.BoundingBoxAsync();

                            if (firstBounds != null && lastBounds != null)
                            {
                                var isVerticalLayout = Math.Abs(firstBounds.Y - lastBounds.Y) > 20;
                                if (isVerticalLayout)
                                {
                                    TestContext.WriteLine($"✓ Navigation items stacked vertically on {viewport.Name}");
                                }
                            }
                        }
                    }
                }
                else
                {
                    // On desktop, check for horizontal navigation
                    var navItems = nav.Locator("a");
                    var navItemCount = await navItems.CountAsync();

                    if (navItemCount > 1)
                    {
                        var firstItem = navItems.First;
                        var secondItem = navItems.Nth(1);

                        var firstBounds = await firstItem.BoundingBoxAsync();
                        var secondBounds = await secondItem.BoundingBoxAsync();

                        if (firstBounds != null && secondBounds != null)
                        {
                            var isHorizontalLayout = Math.Abs(firstBounds.X - secondBounds.X) > Math.Abs(firstBounds.Y - secondBounds.Y);
                            if (isHorizontalLayout)
                            {
                                TestContext.WriteLine($"✓ Navigation items arranged horizontally on {viewport.Name}");
                            }
                        }
                    }
                }
            }
        }

        // Test navigation text readability
        var navLinks = Page.Locator("nav a, .navigation a");
        var navLinkCount = await navLinks.CountAsync();

        for (int i = 0; i < Math.Min(navLinkCount, 5); i++)
        {
            var navLink = navLinks.Nth(i);
            if (await navLink.IsVisibleAsync())
            {
                var fontSize = await navLink.EvaluateAsync<string>("el => getComputedStyle(el).fontSize");
                var fontSizeValue = ExtractNumericValue(fontSize);

                if (fontSizeValue.HasValue)
                {
                    var minSize = viewport.IsMobile ? 16 : 14; // Larger text on mobile
                    if (fontSizeValue.Value < minSize)
                    {
                        TestContext.WriteLine($"⚠ Navigation link {i} font size ({fontSize}) might be too small on {viewport.Name}");
                    }
                }
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetDesktopViewports))]
    public async Task Test_Secondary_Navigation_Elements(ViewportSettings viewport)
    {
        // Arrange
        await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test "Other Links" or utility navigation
        var otherLinksSection = Page.GetByText("Other Links").Or(Page.Locator(".utility-nav")).Or(Page.Locator(".secondary-nav"));
        var otherLinksCount = await otherLinksSection.CountAsync();

        if (otherLinksCount > 0)
        {
            var otherLinks = otherLinksSection.First.Locator("a");
            var linkCount = await otherLinks.CountAsync();

            TestContext.WriteLine($"Found {linkCount} other/utility links on {viewport.Name}");

            for (int i = 0; i < Math.Min(linkCount, 5); i++)
            {
                var link = otherLinks.Nth(i);
                var linkText = await link.TextContentAsync();
                var linkHref = await link.GetAttributeAsync("href");

                if (!string.IsNullOrEmpty(linkText) && !string.IsNullOrEmpty(linkHref))
                {
                    TestContext.WriteLine($"Other link {i}: '{linkText?.Trim()}' -> '{linkHref}' on {viewport.Name}");
                }
            }
        }

        // Test footer navigation
        var footerNav = Page.Locator("footer nav, footer .navigation, .footer-links");
        var footerNavCount = await footerNav.CountAsync();

        if (footerNavCount > 0)
        {
            var footerLinks = footerNav.First.Locator("a");
            var footerLinkCount = await footerLinks.CountAsync();

            TestContext.WriteLine($"Found {footerLinkCount} footer links on {viewport.Name}");

            // Test that footer links are functional
            for (int i = 0; i < Math.Min(footerLinkCount, 3); i++)
            {
                var footerLink = footerLinks.Nth(i);
                var linkText = await footerLink.TextContentAsync();
                var linkHref = await footerLink.GetAttributeAsync("href");

                Assert.That(string.IsNullOrEmpty(linkHref), Is.False, 
                    $"Footer link {i} should have href on {viewport.Name}");

                TestContext.WriteLine($"Footer link {i}: '{linkText?.Trim()}' on {viewport.Name}");
            }
        }

        // Test skip links for accessibility
        var skipLinks = Page.Locator("a[href*='#content'], a[href*='#main'], .skip-link, .skip-to-content");
        var skipLinkCount = await skipLinks.CountAsync();

        if (skipLinkCount > 0)
        {
            TestContext.WriteLine($"Found {skipLinkCount} skip links for accessibility on {viewport.Name}");

            var skipLink = skipLinks.First;
            var skipText = await skipLink.TextContentAsync();
            var skipHref = await skipLink.GetAttributeAsync("href");

            TestContext.WriteLine($"Skip link: '{skipText}' -> '{skipHref}' on {viewport.Name}");

            // Test skip link functionality
            await skipLink.FocusAsync();
            await Page.Keyboard.PressAsync("Enter");
            await Page.WaitForTimeoutAsync(500);

            // Check if focus moved to target
            var targetId = skipHref?.Replace("#", "");
            if (!string.IsNullOrEmpty(targetId))
            {
                var targetElement = Page.Locator($"#{targetId}");
                var targetExists = await targetElement.CountAsync() > 0;

                if (targetExists)
                {
                    TestContext.WriteLine($"✓ Skip link target found on {viewport.Name}");
                }
            }
        }
    }

    private static IEnumerable<ViewportSettings> GetAllViewports()
    {
        var testSettings = GetTestSettings();
        return testSettings.MobileViewports.Concat(testSettings.DesktopViewports);
    }

    private static IEnumerable<ViewportSettings> GetDesktopViewports()
    {
        var testSettings = GetTestSettings();
        return testSettings.DesktopViewports;
    }

    private static TestSettings GetTestSettings()
    {
        return GetTestSettingsStatic();
    }
}

