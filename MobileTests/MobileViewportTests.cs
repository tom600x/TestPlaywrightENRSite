using NUnit.Framework;
using Microsoft.Playwright;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.MobileTests
{
    [TestFixture]
    [Category("Mobile")]
    public class MobileViewportTests : BaseTest
    {
        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Viewport_Configuration(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Verify viewport is set correctly
            var viewportSize = Page.ViewportSize;
            
            Assert.That(viewportSize?.Width, Is.EqualTo(viewport.Width), 
                $"Viewport width should be {viewport.Width} for {viewport.Name}");
            Assert.That(viewportSize?.Height, Is.EqualTo(viewport.Height), 
                $"Viewport height should be {viewport.Height} for {viewport.Name}");
                
            TestContext.WriteLine($"Viewport {viewport.Name}: {viewportSize?.Width}x{viewportSize?.Height}");
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Content_Visibility_Across_Viewports(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test that main content is visible
            var mainContent = Page.Locator("main, .main-content, .content, #content");
            var isVisible = await mainContent.First.IsVisibleAsync();
            
            Assert.That(isVisible, Is.True, $"Main content should be visible on {viewport.Name}");
            
            // Test that essential UI elements are present
            var navigation = Page.Locator("nav, .navigation, .nav");
            var navVisible = await navigation.CountAsync() > 0;
            
            TestContext.WriteLine($"Navigation present on {viewport.Name}: {navVisible}");
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Touch_Interactions(ViewportSettings viewport)
        {
            // Skip touch tests for non-touch devices
            if (!viewport.HasTouch)
            {
                Assert.Ignore($"Skipping touch test for non-touch device {viewport.Name}");
                return;
            }
            
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test that interactive elements respond to touch
            var clickableElements = Page.Locator("button, a[href], input[type='submit']");
            var elementCount = await clickableElements.CountAsync();
            
            TestContext.WriteLine($"Found {elementCount} clickable elements on {viewport.Name}");
            
            if (elementCount > 0)
            {
                // Find the first visible and enabled element
                var foundVisibleElement = false;
                for (int i = 0; i < Math.Min(elementCount, 10); i++) // Check first 10 elements
                {
                    var element = clickableElements.Nth(i);
                    var isEnabled = await element.IsEnabledAsync();
                    var isVisible = await element.IsVisibleAsync();
                    
                    if (isVisible && isEnabled)
                    {
                        foundVisibleElement = true;
                        TestContext.WriteLine($"Found interactive element at index {i} that is visible and enabled on {viewport.Name}");
                        break;
                    }
                }
                
                Assert.That(foundVisibleElement, Is.True, $"At least one interactive element should be visible and enabled on {viewport.Name}");
            }
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Orientation_Support(ViewportSettings viewport)
        {
            // Test portrait orientation (default)
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();
            
            var portraitVisible = await Page.Locator("body").IsVisibleAsync();
            Assert.That(portraitVisible, Is.True, $"Content should be visible in portrait on {viewport.Name}");
            
            // Test landscape orientation (swap width/height)
            var landscapeViewport = new ViewportSettings
            {
                Name = $"{viewport.Name} Landscape",
                Width = viewport.Height,
                Height = viewport.Width,
                DeviceScaleFactor = viewport.DeviceScaleFactor,
                IsMobile = viewport.IsMobile,
                HasTouch = viewport.HasTouch,
                UserAgent = viewport.UserAgent
            };
            
            await SetMobileViewport(landscapeViewport);
            await Page.ReloadAsync();
            await WaitForElectionDataToLoad();
            
            var landscapeVisible = await Page.Locator("body").IsVisibleAsync();
            Assert.That(landscapeVisible, Is.True, $"Content should be visible in landscape on {viewport.Name}");
            
            TestContext.WriteLine($"Orientation test passed for {viewport.Name}");
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Mobile_Performance(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            
            // Measure page load time
            var startTime = DateTime.Now;
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();
            var endTime = DateTime.Now;
            
            var loadTime = endTime - startTime;
            
            // Page should load within reasonable time (30 seconds for mobile)
            Assert.That(loadTime.TotalSeconds, Is.LessThan(30), 
                $"Page should load within 30 seconds on {viewport.Name}, but took {loadTime.TotalSeconds:F2} seconds");
                
            TestContext.WriteLine($"Page load time on {viewport.Name}: {loadTime.TotalSeconds:F2} seconds");
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Mobile_Scrolling(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test that page is scrollable if content exceeds viewport
            var bodyHeight = await Page.EvaluateAsync<double>("document.body.scrollHeight");
            var viewportHeight = viewport.Height;
            
            TestContext.WriteLine($"Body height: {bodyHeight}, Viewport height: {viewportHeight} on {viewport.Name}");
            
            if (bodyHeight > viewportHeight)
            {
                // Try scrolling down
                await Page.EvaluateAsync("window.scrollTo(0, 100)");
                await Task.Delay(500); // Wait for scroll to complete
                
                var scrollPosition = await Page.EvaluateAsync<double>("window.pageYOffset");
                Assert.That(scrollPosition, Is.GreaterThan(0), $"Should be able to scroll on {viewport.Name}");
                
                TestContext.WriteLine($"Scroll test passed on {viewport.Name}, scrolled to {scrollPosition}px");
            }
            else
            {
                TestContext.WriteLine($"No scrolling needed on {viewport.Name}");
            }
        }

        public static IEnumerable<ViewportSettings> GetMobileViewports()
        {
            var testSettings = GetTestSettingsStatic();
            return testSettings.MobileViewports;
        }
    }
}
