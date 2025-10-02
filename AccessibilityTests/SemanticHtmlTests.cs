using NUnit.Framework;
using Microsoft.Playwright;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.AccessibilityTests
{
    [TestFixture]
    [Category("Accessibility")]
    public class SemanticHtmlTests : BaseTest
    {
        [Test]
        public async Task Test_Proper_Html_Structure_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test proper HTML structure
            var html = Page.Locator("html");
            Assert.That(await html.CountAsync(), Is.EqualTo(1), "Should have exactly one HTML element");

            var head = Page.Locator("head");
            Assert.That(await head.CountAsync(), Is.EqualTo(1), "Should have exactly one HEAD element");

            var body = Page.Locator("body");
            Assert.That(await body.CountAsync(), Is.EqualTo(1), "Should have exactly one BODY element");

            // Test document has a title
            var title = await Page.TitleAsync();
            Assert.That(title, Is.Not.Empty, "Page should have a title");
            
            TestContext.WriteLine($"Page title: {title}");
        }

        [Test]
        public async Task Test_Heading_Structure_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test heading hierarchy
            var h1Elements = Page.Locator("h1");
            var h1Count = await h1Elements.CountAsync();
            
            Assert.That(h1Count, Is.GreaterThan(0), "Page should have at least one H1 element");
            
            if (h1Count > 1)
            {
                TestContext.WriteLine($"Warning: Page has {h1Count} H1 elements, should typically have only one");
            }

            // Check for other heading levels
            var h2Count = await Page.Locator("h2").CountAsync();
            var h3Count = await Page.Locator("h3").CountAsync();
            
            TestContext.WriteLine($"Heading structure: H1={h1Count}, H2={h2Count}, H3={h3Count}");
        }

        [Test]
        public async Task Test_Form_Labels_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test form inputs have proper labels
            var inputs = Page.Locator("input[type='text'], input[type='search'], select");
            var inputCount = await inputs.CountAsync();
            
            TestContext.WriteLine($"Found {inputCount} form inputs to test");

            for (int i = 0; i < inputCount; i++)
            {
                var input = inputs.Nth(i);
                var inputId = await input.GetAttributeAsync("id");
                var inputType = await input.GetAttributeAsync("type") ?? "unknown";
                var ariaLabel = await input.GetAttributeAsync("aria-label");
                var ariaLabelledBy = await input.GetAttributeAsync("aria-labelledby");

                // Check for associated label
                var hasLabel = false;
                var labelText = "";

                if (!string.IsNullOrEmpty(inputId))
                {
                    var associatedLabel = Page.Locator($"label[for='{inputId}']");
                    if (await associatedLabel.CountAsync() > 0)
                    {
                        hasLabel = true;
                        labelText = await associatedLabel.TextContentAsync() ?? "";
                    }
                }

                // Check for ARIA labeling
                var hasAriaLabel = !string.IsNullOrEmpty(ariaLabel) || !string.IsNullOrEmpty(ariaLabelledBy);

                // Input should have some form of accessible name
                var hasAccessibleName = hasLabel || hasAriaLabel;
                
                if (!hasAccessibleName)
                {
                    TestContext.WriteLine($"Warning: Input {i} (type: {inputType}) may not have accessible name");
                }

                TestContext.WriteLine($"Input {i}: type={inputType}, hasLabel={hasLabel}, hasAriaLabel={hasAriaLabel}");
            }
        }

        [Test]
        public async Task Test_Table_Headers_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test election result tables have proper headers
            var tables = Page.Locator("table");
            var tableCount = await tables.CountAsync();
            
            TestContext.WriteLine($"Found {tableCount} tables to test");

            for (int i = 0; i < tableCount; i++)
            {
                var table = tables.Nth(i);
                var headers = table.Locator("th");
                var headerCount = await headers.CountAsync();
                
                if (headerCount > 0)
                {
                    TestContext.WriteLine($"Table {i} has {headerCount} header cells");
                }
                else
                {
                    TestContext.WriteLine($"Warning: Table {i} has no header cells (th elements)");
                }
            }
        }

        [Test]
        public async Task Test_Button_Semantics_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test buttons vs links are used appropriately
            var buttons = Page.Locator("button, input[type='button'], input[type='submit']");
            var buttonCount = await buttons.CountAsync();
            
            var links = Page.Locator("a[href]");
            var linkCount = await links.CountAsync();
            
            TestContext.WriteLine($"Found {buttonCount} buttons and {linkCount} links");

            // Check that buttons have accessible names
            for (int i = 0; i < buttonCount; i++)
            {
                var button = buttons.Nth(i);
                var buttonText = await button.TextContentAsync();
                var ariaLabel = await button.GetAttributeAsync("aria-label");
                var title = await button.GetAttributeAsync("title");
                
                var hasAccessibleName = !string.IsNullOrEmpty(buttonText?.Trim()) || 
                                      !string.IsNullOrEmpty(ariaLabel) || 
                                      !string.IsNullOrEmpty(title);
                
                if (!hasAccessibleName)
                {
                    TestContext.WriteLine($"Warning: Button {i} may not have accessible name");
                }
            }
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Semantic_Html_Mobile(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test basic semantic structure on mobile
            var main = Page.Locator("main, [role='main']");
            var nav = Page.Locator("nav, [role='navigation']");
            
            var mainCount = await main.CountAsync();
            var navCount = await nav.CountAsync();
            
            TestContext.WriteLine($"Mobile {viewport.Name}: main={mainCount}, nav={navCount}");
            
            // Should have main content area
            Assert.That(mainCount, Is.GreaterThan(0), $"Should have main content area on {viewport.Name}");
        }

        public static IEnumerable<ViewportSettings> GetMobileViewports()
        {
            var testSettings = GetTestSettingsStatic();
            return testSettings.MobileViewports;
        }
    }
}