using NUnit.Framework;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.AccessibilityTests;

[TestFixture]
[Category("Accessibility")]
public class ScreenReaderTests : BaseTest
{
    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_ARIA_Labels(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test progress bars have proper ARIA labels
        var progressBars = Page.Locator("progress, [role='progressbar'], .progress");
        var progressCount = await progressBars.CountAsync();

        for (int i = 0; i < Math.Min(progressCount, 5); i++)
        {
            var progressBar = progressBars.Nth(i);
            if (await progressBar.IsVisibleAsync())
            {
                var ariaLabel = await progressBar.GetAttributeAsync("aria-label");
                var ariaLabelledBy = await progressBar.GetAttributeAsync("aria-labelledby");
                var ariaValueNow = await progressBar.GetAttributeAsync("aria-valuenow");
                var ariaValueText = await progressBar.GetAttributeAsync("aria-valuetext");

                var hasProperLabeling = !string.IsNullOrEmpty(ariaLabel) || 
                                      !string.IsNullOrEmpty(ariaLabelledBy) ||
                                      !string.IsNullOrEmpty(ariaValueText);

                Assert.That(hasProperLabeling, Is.True, 
                    $"Progress bar {i} should have proper ARIA labeling on {viewport.Name}");

                if (!string.IsNullOrEmpty(ariaValueNow))
                {
                    Assert.That(ariaValueNow, Does.Match(@"^\d+(\.\d+)?$"), 
                        $"Progress bar aria-valuenow should be numeric on {viewport.Name}");
                }
            }
        }

        // Test buttons have proper ARIA labels
        var buttons = Page.Locator("button, [role='button']");
        var buttonCount = await buttons.CountAsync();

        for (int i = 0; i < Math.Min(buttonCount, 5); i++)
        {
            var button = buttons.Nth(i);
            if (await button.IsVisibleAsync())
            {
                var ariaLabel = await button.GetAttributeAsync("aria-label");
                var ariaLabelledBy = await button.GetAttributeAsync("aria-labelledby");
                var buttonText = await button.TextContentAsync();
                var title = await button.GetAttributeAsync("title");

                var hasAccessibleName = !string.IsNullOrEmpty(ariaLabel) || 
                                       !string.IsNullOrEmpty(ariaLabelledBy) ||
                                       !string.IsNullOrWhiteSpace(buttonText) ||
                                       !string.IsNullOrEmpty(title);

                Assert.That(hasAccessibleName, Is.True, 
                    $"Button {i} should have accessible name on {viewport.Name}");
            }
        }

        // Test interactive elements have proper roles
        var interactiveElements = Page.Locator("a, button, input, select, textarea");
        var interactiveCount = await interactiveElements.CountAsync();

        for (int i = 0; i < Math.Min(interactiveCount, 10); i++)
        {
            var element = interactiveElements.Nth(i);
            if (await element.IsVisibleAsync())
            {
                var tagName = await element.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
                var role = await element.GetAttributeAsync("role");
                var type = await element.GetAttributeAsync("type");

                // Verify semantic elements or explicit roles
                var isSemanticOrHasRole = tagName == "a" || tagName == "button" || 
                                         tagName == "input" || tagName == "select" || 
                                         tagName == "textarea" || !string.IsNullOrEmpty(role);

                Assert.That(isSemanticOrHasRole, Is.True, 
                    $"Interactive element {i} should be semantic or have explicit role on {viewport.Name}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Heading_Structure(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Get all headings in order
        var headings = Page.Locator("h1, h2, h3, h4, h5, h6");
        var headingCount = await headings.CountAsync();

        Assert.That(headingCount, Is.GreaterThan(0), 
            $"Page should have heading elements on {viewport.Name}");

        // Check for h1 element
        var h1Elements = Page.Locator("h1");
        var h1Count = await h1Elements.CountAsync();
        
        Assert.That(h1Count, Is.GreaterThanOrEqualTo(1), 
            $"Page should have at least one h1 element on {viewport.Name}");
        Assert.That(h1Count, Is.LessThanOrEqualTo(1), 
            $"Page should have only one h1 element on {viewport.Name}");

        // Verify heading hierarchy
        var headingLevels = new List<int>();
        
        for (int i = 0; i < Math.Min(headingCount, 10); i++)
        {
            var heading = headings.Nth(i);
            if (await heading.IsVisibleAsync())
            {
                var tagName = await heading.EvaluateAsync<string>("el => el.tagName.toLowerCase()");
                var level = int.Parse(tagName.Substring(1)); // Extract number from h1, h2, etc.
                var headingText = await heading.TextContentAsync();
                
                headingLevels.Add(level);
                
                Assert.That(headingText?.Trim(), Is.Not.Empty, 
                    $"Heading {tagName} should have content on {viewport.Name}");
            }
        }

        // Check heading hierarchy doesn't skip levels (h1 -> h3 without h2)
        for (int i = 1; i < headingLevels.Count; i++)
        {
            var currentLevel = headingLevels[i];
            var previousLevel = headingLevels[i - 1];
            
            if (currentLevel > previousLevel)
            {
                var levelJump = currentLevel - previousLevel;
                Assert.That(levelJump, Is.LessThanOrEqualTo(1), 
                    $"Heading hierarchy should not skip levels on {viewport.Name}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Alt_Text(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test all images have appropriate alt text
        var images = Page.Locator("img");
        var imageCount = await images.CountAsync();

        for (int i = 0; i < imageCount; i++)
        {
            var image = images.Nth(i);
            if (await image.IsVisibleAsync())
            {
                var altText = await image.GetAttributeAsync("alt");
                var src = await image.GetAttributeAsync("src");
                var role = await image.GetAttributeAsync("role");

                // Images should have alt attribute (even if empty for decorative images)
                Assert.That(altText, Is.Not.Null, 
                    $"Image {i} should have alt attribute on {viewport.Name}");

                // If image appears to be informational, alt text should be meaningful
                if (src?.Contains("logo") == true || src?.Contains("icon") == true)
                {
                    Assert.That(altText, Is.Not.Empty, 
                        $"Logo/icon image {i} should have descriptive alt text on {viewport.Name}");
                }

                // County map should have descriptive alt text
                if (src?.Contains("county") == true || src?.Contains("map") == true)
                {
                    Assert.That(altText, Is.Not.Empty.And.Not.EqualTo("image"), 
                        $"County map should have descriptive alt text on {viewport.Name}");
                }

                // Decorative images can have empty alt text
                if (role == "presentation" || role == "none")
                {
                    TestContext.WriteLine($"Image {i} marked as decorative on {viewport.Name}");
                }
            }
        }

        // Test for images used as buttons or links
        var clickableImages = Page.Locator("a img, button img, [role='button'] img");
        var clickableImageCount = await clickableImages.CountAsync();

        for (int i = 0; i < clickableImageCount; i++)
        {
            var image = clickableImages.Nth(i);
            var altText = await image.GetAttributeAsync("alt");
            var parentElement = Page.Locator($"xpath=//img[{i + 1}]/parent::*");
            var parentAriaLabel = await parentElement.GetAttributeAsync("aria-label");

            var hasAccessibleName = !string.IsNullOrEmpty(altText) || !string.IsNullOrEmpty(parentAriaLabel);
            
            Assert.That(hasAccessibleName, Is.True, 
                $"Clickable image {i} or its parent should have accessible name on {viewport.Name}");
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Landmark_Roles(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test for main landmark
        var mainLandmarks = Page.Locator("main, [role='main']");
        var mainCount = await mainLandmarks.CountAsync();
        
        Assert.That(mainCount, Is.GreaterThanOrEqualTo(1), 
            $"Page should have main landmark on {viewport.Name}");
        Assert.That(mainCount, Is.LessThanOrEqualTo(1), 
            $"Page should have only one main landmark on {viewport.Name}");

        // Test for navigation landmark
        var navigationLandmarks = Page.Locator("nav, [role='navigation']");
        var navCount = await navigationLandmarks.CountAsync();
        
        Assert.That(navCount, Is.GreaterThanOrEqualTo(1), 
            $"Page should have navigation landmark on {viewport.Name}");

        // Test for banner/header landmark
        var bannerLandmarks = Page.Locator("header, [role='banner']");
        var bannerCount = await bannerLandmarks.CountAsync();
        
        if (bannerCount > 0)
        {
            Assert.That(bannerCount, Is.LessThanOrEqualTo(1), 
                $"Page should have at most one banner landmark on {viewport.Name}");
        }

        // Test for contentinfo/footer landmark
        var contentinfoLandmarks = Page.Locator("footer, [role='contentinfo']");
        var footerCount = await contentinfoLandmarks.CountAsync();
        
        if (footerCount > 0)
        {
            Assert.That(footerCount, Is.LessThanOrEqualTo(1), 
                $"Page should have at most one contentinfo landmark on {viewport.Name}");
        }

        // Test for complementary landmarks (sidebars)
        var complementaryLandmarks = Page.Locator("aside, [role='complementary']");
        var asideCount = await complementaryLandmarks.CountAsync();
        
        if (asideCount > 0)
        {
            TestContext.WriteLine($"Found {asideCount} complementary landmarks on {viewport.Name}");
        }

        // Verify landmarks have accessible names when there are multiple of the same type
        if (navCount > 1)
        {
            for (int i = 0; i < navCount; i++)
            {
                var nav = navigationLandmarks.Nth(i);
                var ariaLabel = await nav.GetAttributeAsync("aria-label");
                var ariaLabelledBy = await nav.GetAttributeAsync("aria-labelledby");
                
                var hasAccessibleName = !string.IsNullOrEmpty(ariaLabel) || !string.IsNullOrEmpty(ariaLabelledBy);
                
                Assert.That(hasAccessibleName, Is.True, 
                    $"Navigation landmark {i} should have accessible name when multiple exist on {viewport.Name}");
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_Live_Regions(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Test for live regions that announce dynamic content
        var liveRegions = Page.Locator("[aria-live], [role='status'], [role='alert']");
        var liveRegionCount = await liveRegions.CountAsync();

        if (liveRegionCount > 0)
        {
            for (int i = 0; i < liveRegionCount; i++)
            {
                var liveRegion = liveRegions.Nth(i);
                var ariaLive = await liveRegion.GetAttributeAsync("aria-live");
                var role = await liveRegion.GetAttributeAsync("role");
                
                if (!string.IsNullOrEmpty(ariaLive))
                {
                    var validAriaLiveValues = new[] { "off", "polite", "assertive" };
                    Assert.That(validAriaLiveValues, Does.Contain(ariaLive), 
                        $"Live region {i} should have valid aria-live value on {viewport.Name}");
                }

                if (role == "alert")
                {
                    // Alert regions should be used for important messages
                    var content = await liveRegion.TextContentAsync();
                    Assert.That(content?.Trim(), Is.Not.Empty, 
                        $"Alert region should have content on {viewport.Name}");
                }

                TestContext.WriteLine($"Live region {i} found with aria-live='{ariaLive}' and role='{role}' on {viewport.Name}");
            }
        }

        // Test for status messages (election results status)
        var statusMessages = Page.Locator(".status, .message").Or(Page.GetByText("Unofficial")).Or(Page.GetByText("Official"));
        var statusCount = await statusMessages.CountAsync();

        if (statusCount > 0)
        {
            var firstStatus = statusMessages.First;
            var statusText = await firstStatus.TextContentAsync();
            
            // Status messages should be in live regions or have proper roles
            var parentLiveRegion = Page.Locator($"xpath=//text()[contains(., '{statusText?.Trim()}')]/ancestor::*[@aria-live or @role='status' or @role='alert']");
            var hasLiveRegion = await parentLiveRegion.CountAsync() > 0;

            if (!hasLiveRegion)
            {
                TestContext.WriteLine($"Status message '{statusText}' might benefit from live region on {viewport.Name}");
            }
        }

        // Test for vote count updates (should be announced when they change)
        var voteCountElements = Page.Locator(".vote-count, .percentage").Or(Page.GetByText("Votes:")).Or(Page.GetByText("%"));
        var voteCountCount = await voteCountElements.CountAsync();

        if (voteCountCount > 0)
        {
            TestContext.WriteLine($"Found {voteCountCount} vote count elements that should update accessibly on {viewport.Name}");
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

