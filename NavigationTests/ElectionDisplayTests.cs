using NUnit.Framework;
using Microsoft.Playwright;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;
using System.Text.RegularExpressions;

namespace TestPlaywrightENRSite.NavigationTests
{
    [TestFixture]
    [Category("Navigation")]
    public class ElectionDisplayTests : BaseTest
    {
        [Test]
        public async Task Test_Election_Header_Information_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test election date display
            var dateElement = Page.Locator("[class*='date'], [class*='election-date'], h1, h2");
            var dateCount = await dateElement.CountAsync();
            
            if (dateCount > 0)
            {
                var dateText = await dateElement.First.TextContentAsync();
                TestContext.WriteLine($"Election date found on {viewport.Name}: '{dateText?.Trim()}'");
                
                Assert.That(dateText, Is.Not.Empty, "Election date should not be empty");
            }

            // Test election status display
            var statusElements = Page.Locator("[class*='status']").Or(Page.Locator("[class*='unofficial']")).Or(Page.GetByText("Unofficial"));
            var statusCount = await statusElements.CountAsync();
            
            TestContext.WriteLine($"Found {statusCount} status indicators on {viewport.Name}");
        }

        [Test]
        public async Task Test_Candidate_Information_Display_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test candidate name display
            var candidates = Page.Locator("[class*='candidate'], td, .name");
            var candidateCount = await candidates.CountAsync();
            
            TestContext.WriteLine($"Found {candidateCount} potential candidate elements on {viewport.Name}");

            // Test party information
            var parties = Page.Locator("[class*='party'], [class*='political']");
            var partyCount = await parties.CountAsync();
            
            TestContext.WriteLine($"Found {partyCount} party elements on {viewport.Name}");

            // Test vote count display
            var voteCounts = Page.Locator("[class*='vote']").Or(Page.Locator("[class*='count']")).Or(Page.Locator("td"));
            var voteCountElements = await voteCounts.CountAsync();
            
            TestContext.WriteLine($"Found {voteCountElements} vote count elements on {viewport.Name}");
        }

        [Test]
        public async Task Test_Progress_Bar_Functionality_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test progress bars for vote percentages
            var progressBars = Page.Locator("progress, .progress, [class*='progress'], [style*='width']");
            var progressCount = await progressBars.CountAsync();
            
            TestContext.WriteLine($"Found {progressCount} progress elements on {viewport.Name}");

            if (progressCount > 0)
            {
                for (int i = 0; i < Math.Min(progressCount, 5); i++)
                {
                    var progressBar = progressBars.Nth(i);
                    var isVisible = await progressBar.IsVisibleAsync();
                    
                    if (isVisible)
                    {
                        TestContext.WriteLine($"Progress bar {i} is visible on {viewport.Name}");
                    }
                }
            }

            // Test percentage displays
            var percentages = Page.GetByText("%");
            var percentageCount = await percentages.CountAsync();
            
            TestContext.WriteLine($"Found {percentageCount} percentage displays on {viewport.Name}");
        }

        [Test]
        public async Task Test_Unofficial_Results_Messaging_Desktop()
        {
            var testSettings = GetTestSettingsStatic();
            var viewport = testSettings.DesktopViewports.First();
            
            await SetDesktopViewport(viewport);
            await Page.GotoAsync(testSettings.BaseUrl);
            await WaitForElectionDataToLoad();

            // Test "Unofficial Results" messaging
            var unofficialText = Page.GetByText("Unofficial").Or(Page.GetByText("unofficial"));
            var unofficialCount = await unofficialText.CountAsync();
            
            if (unofficialCount > 0)
            {
                TestContext.WriteLine($"Found {unofficialCount} 'Unofficial' labels on {viewport.Name}");
                
                var firstUnofficial = await unofficialText.First.TextContentAsync();
                Assert.That(firstUnofficial, Is.Not.Empty, "Unofficial text should not be empty");
            }
            else
            {
                TestContext.WriteLine($"No 'Unofficial' labels found on {viewport.Name}");
            }

            // Test election status messaging
            var statusText = Page.GetByText("Results").Or(Page.GetByText("results")).Or(Page.GetByText("Election")).Or(Page.GetByText("election")).Or(Page.GetByText("Count")).Or(Page.GetByText("count"));
            var statusCount = await statusText.CountAsync();
            
            TestContext.WriteLine($"Found {statusCount} status-related text elements on {viewport.Name}");
        }

        [Test]
        [TestCaseSource(nameof(GetMobileViewports))]
        public async Task Test_Election_Display_Mobile(ViewportSettings viewport)
        {
            await SetMobileViewport(viewport);
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test that election information is visible on mobile
            var mainContent = Page.Locator("main, .main, .content");
            var isVisible = await mainContent.First.IsVisibleAsync();
            
            Assert.That(isVisible, Is.True, $"Main election content should be visible on {viewport.Name}");

            // Test election title/header on mobile
            var headers = Page.Locator("h1, h2, .title, .header");
            var headerCount = await headers.CountAsync();
            
            TestContext.WriteLine($"Found {headerCount} headers on mobile {viewport.Name}");
            
            if (headerCount > 0)
            {
                var firstHeader = await headers.First.TextContentAsync();
                Assert.That(firstHeader, Is.Not.Empty, $"Header should not be empty on {viewport.Name}");
            }
        }

        [Test]
        [TestCaseSource(nameof(GetAllViewports))]
        public async Task Test_Page_Load_Across_All_Viewports(ViewportSettings viewport)
        {
            if (viewport.IsMobile)
                await SetMobileViewport(viewport);
            else
                await SetDesktopViewport(viewport);
                
            await Page.GotoAsync(GetTestSettingsStatic().BaseUrl);
            await WaitForElectionDataToLoad();

            // Test basic page load
            var title = await Page.TitleAsync();
            Assert.That(title, Is.Not.Empty, $"Page should have title on {viewport.Name}");

            // Test that page content is loaded
            var bodyText = await Page.Locator("body").TextContentAsync();
            Assert.That(bodyText, Is.Not.Empty, $"Page should have content on {viewport.Name}");
            
            TestContext.WriteLine($"Page loaded successfully on {viewport.Name}");
        }

        public static IEnumerable<ViewportSettings> GetMobileViewports()
        {
            var testSettings = GetTestSettingsStatic();
            return testSettings.MobileViewports;
        }

        public static IEnumerable<ViewportSettings> GetAllViewports()
        {
            var testSettings = GetTestSettingsStatic();
            return testSettings.MobileViewports.Concat(testSettings.DesktopViewports);
        }
    }
}
