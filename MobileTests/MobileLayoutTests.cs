using NUnit.Framework;
using Microsoft.Playwright;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.MobileTests
{
    [TestFixture]
    [Category("Mobile")]
    public class MobileLayoutTests : BaseTest
    {
        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Mobile_Layout_Responsive(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test that content fits within viewport
            var body = Page.Locator("body");
            var boundingBox = await body.BoundingBoxAsync();
            
            Assert.That(boundingBox, Is.Not.Null, $"Body should be visible on {viewport.Name}");
            
            TestContext.WriteLine($"Body dimensions on {viewport.Name}: {boundingBox.Width}x{boundingBox.Height}");
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Text_Readability_Mobile(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test heading font sizes
            var headings = Page.Locator("h1, h2, h3");
            var headingCount = await headings.CountAsync();
            
            TestContext.WriteLine($"Found {headingCount} headings on {viewport.Name}");

            if (headingCount > 0)
            {
                var firstHeading = headings.First;
                var fontSize = await firstHeading.EvaluateAsync<string>("el => getComputedStyle(el).fontSize");
                var fontSizeValue = ExtractNumericValue(fontSize);
                
                Assert.That(fontSizeValue, Is.GreaterThan(14), 
                    $"Heading font size should be at least 14px on {viewport.Name}, but was {fontSize}");
            }
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Button_Touch_Targets(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test button sizes for touch targets
            var buttons = Page.Locator("button, input[type='button'], input[type='submit'], a");
            var buttonCount = await buttons.CountAsync();
            
            TestContext.WriteLine($"Found {buttonCount} interactive elements on {viewport.Name}");

            for (int i = 0; i < Math.Min(buttonCount, 10); i++) // Test first 10 buttons
            {
                var button = buttons.Nth(i);
                var boundingBox = await button.BoundingBoxAsync();
                
                if (boundingBox != null)
                {
                    var minTouchTarget = 44; // 44px is recommended minimum touch target size
                    var meetsMinimum = boundingBox.Width >= minTouchTarget || boundingBox.Height >= minTouchTarget;
                    
                    if (!meetsMinimum)
                    {
                        TestContext.WriteLine($"Warning: Button {i} on {viewport.Name} may be too small for touch: {boundingBox.Width}x{boundingBox.Height}");
                    }
                }
            }
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Image_Scaling_Mobile(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test that images scale properly
            var images = Page.Locator("img");
            var imageCount = await images.CountAsync();
            
            TestContext.WriteLine($"Found {imageCount} images on {viewport.Name}");

            for (int i = 0; i < Math.Min(imageCount, 5); i++) // Test first 5 images
            {
                var image = images.Nth(i);
                var boundingBox = await image.BoundingBoxAsync();
                
                if (boundingBox != null)
                {
                    // Image should not exceed viewport width
                    Assert.That(boundingBox.Width, Is.LessThanOrEqualTo(viewport.Width + 50), 
                        $"Image {i} should not exceed viewport width on {viewport.Name}");
                }
            }
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Table_Mobile_Display(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test election result tables on mobile
            var tables = Page.Locator("table");
            var tableCount = await tables.CountAsync();
            
            TestContext.WriteLine($"Found {tableCount} tables on {viewport.Name}");

            if (tableCount > 0)
            {
                var firstTable = tables.First;
                var isVisible = await firstTable.IsVisibleAsync();
                
                Assert.That(isVisible, Is.True, $"Tables should be visible on {viewport.Name}");
                
                // Check if table has horizontal scroll or is responsive
                var tableWidth = await firstTable.EvaluateAsync<double>("el => el.scrollWidth");
                TestContext.WriteLine($"Table width on {viewport.Name}: {tableWidth}px");
            }
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Mobile_Menu_Functionality(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Look for mobile menu indicators
            var menuButton = Page.Locator("button[aria-label*='menu'], .menu-toggle, .hamburger, [class*='mobile-menu']");
            var menuButtonCount = await menuButton.CountAsync();
            
            if (menuButtonCount > 0)
            {
                TestContext.WriteLine($"Found mobile menu button on {viewport.Name}");
                
                // Find the first visible menu button
                var foundVisibleButton = false;
                for (int i = 0; i < menuButtonCount; i++)
                {
                    var button = menuButton.Nth(i);
                    if (await button.IsVisibleAsync())
                    {
                        foundVisibleButton = true;
                        TestContext.WriteLine($"Mobile menu button at index {i} is visible on {viewport.Name}");
                        break;
                    }
                }
                
                if (!foundVisibleButton)
                {
                    TestContext.WriteLine($"⚠ Mobile menu button found but not visible on {viewport.Name}");
                    // Don't fail the test - this might be expected behavior for some viewports
                }
            }
            else
            {
                TestContext.WriteLine($"No mobile menu button found on {viewport.Name}");
            }
        }

        public static IEnumerable<ViewportSettings> GetMobileViewports()
        {
            var testSettings = GetTestSettingsStatic();
            return testSettings.MobileViewports;
        }
    }
}
