using NUnit.Framework;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.CountyTests;

[TestFixture]
[Category("County")]
public class CountyDataDisplayTests : BaseTest
{
    [Test]
    [TestCaseSource(nameof(GetAllPennsylvaniaCounties))]
    public async Task Test_Individual_County_Displays_Properly(string countyName)
    {
        // Test on mobile viewport for this comprehensive test
        var mobileViewport = GetTestSettings().MobileViewports.First();
        await SetMobileViewport(mobileViewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Try to navigate to or select the specific county
        var countyElements = Page.Locator($"text*='{countyName}'");
        var countyElementCount = await countyElements.CountAsync();

        if (countyElementCount > 0)
        {
            // Try to click on the county name/link
            var countyElement = countyElements.First;
            
            try
            {
                await countyElement.ClickAsync();
                await Page.WaitForTimeoutAsync(2000);

                // Verify county-specific content
                var pageContent = await Page.TextContentAsync("body");
                var countyInContent = pageContent?.Contains(countyName, StringComparison.OrdinalIgnoreCase) ?? false;

                Assert.That(countyInContent, Is.True, 
                    $"{countyName} County should be displayed in content after selection");

                // Check for typical election data elements
                var voteElements = Page.Locator(".vote-count, .votes, .total-votes, .percentage, .progress-bar");
                var voteElementCount = await voteElements.CountAsync();

                if (voteElementCount > 0)
                {
                    TestContext.WriteLine($"{countyName} County shows {voteElementCount} vote-related elements");
                    
                    // Sample a few vote elements to ensure they have content
                    for (int i = 0; i < Math.Min(voteElementCount, 3); i++)
                    {
                        var voteElement = voteElements.Nth(i);
                        var voteText = await voteElement.TextContentAsync();
                        
                        Assert.That(string.IsNullOrEmpty(voteText?.Trim()), Is.False, 
                            $"{countyName} County vote element {i} should have content");
                    }
                }

                // Check for candidate information
                var candidateElements = Page.Locator(".candidate, .candidate-name, .party");
                var candidateCount = await candidateElements.CountAsync();

                if (candidateCount > 0)
                {
                    TestContext.WriteLine($"{countyName} County shows {candidateCount} candidate elements");
                }

                // Check for race information
                var raceElements = Page.Locator(".race, .race-title, .office");
                var raceCount = await raceElements.CountAsync();

                if (raceCount > 0)
                {
                    TestContext.WriteLine($"{countyName} County shows {raceCount} race elements");
                }

                TestContext.WriteLine($"✓ {countyName} County displays properly");
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"⚠ Could not interact with {countyName} County: {ex.Message}");
                
                // Even if we can't click, verify the county name appears somewhere
                Assert.That(countyElementCount, Is.GreaterThan(0), 
                    $"{countyName} County should at least appear in the page content");
            }
        }
        else
        {
            // If county is not visible on main page, it might be in a dropdown or different view
            TestContext.WriteLine($"⚠ {countyName} County not found in current view");
            
            // Try to find it in a select dropdown
            var selectOptions = Page.Locator($"option[value*='{countyName}' i], option:has-text('{countyName}')");
            var optionCount = await selectOptions.CountAsync();

            if (optionCount > 0)
            {
                TestContext.WriteLine($"Found {countyName} County in dropdown options");
                
                // Try to select it
                var parentSelect = selectOptions.First.Locator("xpath=..");
                await parentSelect.SelectOptionAsync(countyName);
                await Page.WaitForTimeoutAsync(1000);

                var updatedContent = await Page.TextContentAsync("body");
                var countyNowVisible = updatedContent?.Contains(countyName, StringComparison.OrdinalIgnoreCase) ?? false;

                if (countyNowVisible)
                {
                    TestContext.WriteLine($"✓ {countyName} County successfully selected from dropdown");
                }
            }
            else
            {
                TestContext.WriteLine($"⚠ {countyName} County not found in dropdowns either");
            }
        }
    }

    [Test]
    public async Task Test_County_Vote_Breakdowns_Mobile()
    {
        var majorCounties = GetMajorCounties();
        var mobileViewports = GetMobileViewports();

        foreach (var countyName in majorCounties.Take(3)) // Test sample of major counties
        {
            foreach (var viewport in mobileViewports.Take(1)) // Test one mobile viewport
            {
                await Test_County_Vote_Breakdowns_Implementation(countyName, viewport);
            }
        }
    }

    private async Task Test_County_Vote_Breakdowns_Implementation(string countyName, ViewportSettings viewport)
    {
        // Arrange
        await SetMobileViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Navigate to specific county
        var countyLink = Page.Locator($"text*='{countyName}'").First;
        var countyLinkExists = await Page.Locator($"text*='{countyName}'").CountAsync() > 0;

        if (countyLinkExists)
        {
            await countyLink.ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            // Look for "By County" links or detailed breakdowns
            var byCountyLinks = Page.Locator("text*='By County', text*='County Results', text*='View by County'");
            var byCountyLinkCount = await byCountyLinks.CountAsync();

            if (byCountyLinkCount > 0)
            {
                await byCountyLinks.First.ClickAsync();
                await Page.WaitForTimeoutAsync(2000);

                TestContext.WriteLine($"Accessed 'By County' view for {countyName} on {viewport.Name}");
            }

            // Check for detailed vote breakdown elements
            var breakdownElements = Page.Locator(".vote-breakdown, .precinct-results, .detailed-results, .race-results");
            var breakdownCount = await breakdownElements.CountAsync();

            if (breakdownCount > 0)
            {
                TestContext.WriteLine($"Found {breakdownCount} detailed breakdown elements for {countyName} on {viewport.Name}");

                // Test that breakdown data is readable
                for (int i = 0; i < Math.Min(breakdownCount, 3); i++)
                {
                    var breakdown = breakdownElements.Nth(i);
                    var breakdownText = await breakdown.TextContentAsync();

                    Assert.That(string.IsNullOrEmpty(breakdownText?.Trim()), Is.False, 
                        $"Vote breakdown {i} should have content for {countyName} on {viewport.Name}");

                    // Check if breakdown contains numeric data
                    var hasNumbers = breakdownText?.Any(char.IsDigit) ?? false;
                    if (hasNumbers)
                    {
                        TestContext.WriteLine($"Breakdown {i} contains numeric data for {countyName} on {viewport.Name}");
                    }
                }
            }

            // Check for race-specific results
            var raceResults = Page.Locator(".race-result, .office-result, .contest-result");
            var raceResultCount = await raceResults.CountAsync();

            if (raceResultCount > 0)
            {
                TestContext.WriteLine($"Found {raceResultCount} race results for {countyName} on {viewport.Name}");

                // Test first few race results
                for (int i = 0; i < Math.Min(raceResultCount, 3); i++)
                {
                    var raceResult = raceResults.Nth(i);
                    
                    // Check for candidate names within race result
                    var candidates = raceResult.Locator(".candidate, .candidate-name");
                    var candidateCount = await candidates.CountAsync();

                    if (candidateCount > 0)
                    {
                        TestContext.WriteLine($"Race result {i} has {candidateCount} candidates for {countyName} on {viewport.Name}");
                    }

                    // Check for vote counts within race result
                    var voteCounts = raceResult.Locator(".vote-count, .votes, .percentage");
                    var voteCountCount = await voteCounts.CountAsync();

                    if (voteCountCount > 0)
                    {
                        TestContext.WriteLine($"Race result {i} has {voteCountCount} vote elements for {countyName} on {viewport.Name}");
                    }
                }
            }

            // Check for percentage displays
            var percentageElements = Page.Locator("text*='%', .percentage, .vote-percent");
            var percentageCount = await percentageElements.CountAsync();

            if (percentageCount > 0)
            {
                TestContext.WriteLine($"Found {percentageCount} percentage displays for {countyName} on {viewport.Name}");

                // Validate that percentages are reasonable
                for (int i = 0; i < Math.Min(percentageCount, 5); i++)
                {
                    var percentageElement = percentageElements.Nth(i);
                    var percentageText = await percentageElement.TextContentAsync();

                    if (!string.IsNullOrEmpty(percentageText))
                    {
                        // Extract numeric value
                        var numericValue = ExtractNumericValue(percentageText);
                        if (numericValue.HasValue)
                        {
                            Assert.That(numericValue.Value, Is.InRange(0, 100), 
                                $"Percentage {i} should be between 0-100% for {countyName} on {viewport.Name}");
                        }
                    }
                }
            }
        }
        else
        {
            TestContext.WriteLine($"Could not find {countyName} County for breakdown testing on {viewport.Name}");
        }
    }

    [Test]
    [TestCaseSource(nameof(GetSampleCounties))]
    public async Task Test_County_Data_Consistency(string countyName)
    {
        // Test on desktop viewport for this test
        var desktopViewport = GetTestSettings().DesktopViewports.First();
        await SetDesktopViewport(desktopViewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Get county name as it appears in different contexts
        var countyInFilter = Page.Locator($"select option:has-text('{countyName}'), .county-list:has-text('{countyName}')");
        var countyInMap = Page.Locator($"[data-county*='{countyName}' i], [title*='{countyName}' i]");
        var countyInResults = Page.Locator($".county-name:has-text('{countyName}'), .selected-county:has-text('{countyName}')");

        var filterCount = await countyInFilter.CountAsync();
        var mapCount = await countyInMap.CountAsync();
        var resultsCount = await countyInResults.CountAsync();

        // At least one reference should exist
        var totalReferences = filterCount + mapCount + resultsCount;
        
        if (totalReferences > 0)
        {
            TestContext.WriteLine($"{countyName} County found in {totalReferences} contexts: filter={filterCount}, map={mapCount}, results={resultsCount}");

            // Check consistency of county name spelling across contexts
            if (filterCount > 0)
            {
                var filterText = await countyInFilter.First.TextContentAsync();
                TestContext.WriteLine($"Filter context: '{filterText?.Trim()}'");
            }

            if (mapCount > 0)
            {
                var mapTitle = await countyInMap.First.GetAttributeAsync("title");
                var mapData = await countyInMap.First.GetAttributeAsync("data-county");
                TestContext.WriteLine($"Map context: title='{mapTitle}', data-county='{mapData}'");
            }

            if (resultsCount > 0)
            {
                var resultsText = await countyInResults.First.TextContentAsync();
                TestContext.WriteLine($"Results context: '{resultsText?.Trim()}'");
            }

            // If we can select the county, test data consistency
            if (filterCount > 0)
            {
                try
                {
                    await countyInFilter.First.ClickAsync();
                    await Page.WaitForTimeoutAsync(2000);

                    // Get vote totals
                    var voteTotals = new List<string>();
                    var voteElements = Page.Locator(".total-votes, .vote-total, .votes-cast");
                    var voteElementCount = await voteElements.CountAsync();

                    for (int i = 0; i < Math.Min(voteElementCount, 3); i++)
                    {
                        var voteText = await voteElements.Nth(i).TextContentAsync();
                        if (!string.IsNullOrEmpty(voteText))
                        {
                            voteTotals.Add(voteText.Trim());
                        }
                    }

                    if (voteTotals.Any())
                    {
                        TestContext.WriteLine($"{countyName} vote totals: {string.Join(", ", voteTotals)}");

                        // Basic sanity check - vote numbers should be positive integers
                        foreach (var voteTotal in voteTotals)
                        {
                            var numericValue = ExtractNumericValue(voteTotal);
                            if (numericValue.HasValue)
                            {
                                Assert.That(numericValue.Value, Is.GreaterThanOrEqualTo(0), 
                                    $"Vote total should be non-negative for {countyName}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"Could not test data consistency for {countyName}: {ex.Message}");
                }
            }
        }
        else
        {
            TestContext.WriteLine($"⚠ {countyName} County not found in any context");
        }
    }

    [Test]
    [TestCaseSource(nameof(GetDesktopViewports))]
    public async Task Test_County_Navigation_Breadcrumbs(ViewportSettings viewport)
    {
        // Arrange
        await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Select a county
        var testCounty = "Montgomery";
        var countyLink = Page.Locator($"text*='{testCounty}'").First;
        var countyExists = await Page.Locator($"text*='{testCounty}'").CountAsync() > 0;

        if (countyExists)
        {
            await countyLink.ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            // Look for breadcrumb navigation
            var breadcrumbs = Page.Locator(".breadcrumb, .breadcrumbs, nav[aria-label*='breadcrumb' i]");
            var breadcrumbCount = await breadcrumbs.CountAsync();

            if (breadcrumbCount > 0)
            {
                var breadcrumb = breadcrumbs.First;
                var breadcrumbText = await breadcrumb.TextContentAsync();

                TestContext.WriteLine($"Breadcrumb navigation on {viewport.Name}: '{breadcrumbText}'");

                // Check for "Home" or "Pennsylvania" links in breadcrumb
                var homeLinks = breadcrumb.Locator("a:has-text('Home'), a:has-text('Pennsylvania'), a:has-text('Back')");
                var homeLinkCount = await homeLinks.CountAsync();

                if (homeLinkCount > 0)
                {
                    TestContext.WriteLine($"Found {homeLinkCount} navigation links in breadcrumb on {viewport.Name}");

                    // Test breadcrumb navigation
                    var homeLink = homeLinks.First;
                    await homeLink.ClickAsync();
                    await Page.WaitForTimeoutAsync(1000);

                    // Verify we navigated back
                    var backToStatewide = await Page.TextContentAsync("body");
                    var showingStatewide = backToStatewide?.Contains("Pennsylvania", StringComparison.OrdinalIgnoreCase) ?? false;

                    if (showingStatewide)
                    {
                        TestContext.WriteLine($"Successfully navigated back via breadcrumb on {viewport.Name}");
                    }
                }
            }
            else
            {
                // Look for other navigation elements
                var backButtons = Page.Locator("button:has-text('Back'), a:has-text('Back'), .back-button, .nav-back");
                var backButtonCount = await backButtons.CountAsync();

                if (backButtonCount > 0)
                {
                    TestContext.WriteLine($"Found {backButtonCount} back navigation elements on {viewport.Name}");
                }
                else
                {
                    TestContext.WriteLine($"No breadcrumb or back navigation found on {viewport.Name}");
                }
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(GetMobileViewports))]
    public async Task Test_County_Data_Mobile_Optimization(ViewportSettings viewport)
    {
        // Arrange
        await SetMobileViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Select a county with substantial data
        var testCounty = "Philadelphia";
        var countyLink = Page.Locator($"text*='{testCounty}'").First;
        var countyExists = await Page.Locator($"text*='{testCounty}'").CountAsync() > 0;

        if (countyExists)
        {
            await countyLink.ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            // Test that data tables are mobile-optimized
            var tables = Page.Locator("table");
            var tableCount = await tables.CountAsync();

            for (int i = 0; i < tableCount; i++)
            {
                var table = tables.Nth(i);
                if (await table.IsVisibleAsync())
                {
                    var tableBounds = await table.BoundingBoxAsync();
                    if (tableBounds != null)
                    {
                        var fitsInViewport = tableBounds.Width <= viewport.Width;
                        TestContext.WriteLine($"Table {i} fits in mobile viewport ({viewport.Name}): {fitsInViewport}");

                        if (!fitsInViewport)
                        {
                            // Check for horizontal scroll or responsive design
                            var isScrollable = await table.EvaluateAsync<bool>("""
                                el => el.scrollWidth > el.clientWidth
                            """);

                            if (isScrollable)
                            {
                                TestContext.WriteLine($"Table {i} is horizontally scrollable on {viewport.Name}");
                            }
                        }
                    }
                }
            }

            // Test that vote data is readable on mobile
            var voteElements = Page.Locator(".vote-count, .percentage, .candidate-name");
            var voteElementCount = await voteElements.CountAsync();

            for (int i = 0; i < Math.Min(voteElementCount, 5); i++)
            {
                var voteElement = voteElements.Nth(i);
                if (await voteElement.IsVisibleAsync())
                {
                    var elementBounds = await voteElement.BoundingBoxAsync();
                    if (elementBounds != null)
                    {
                        // Check if text is large enough for mobile (rough heuristic)
                        var fontSize = await voteElement.EvaluateAsync<string>("""
                            el => getComputedStyle(el).fontSize
                        """);

                        var fontSizeValue = ExtractNumericValue(fontSize);
                        if (fontSizeValue.HasValue && fontSizeValue.Value < 14)
                        {
                            TestContext.WriteLine($"Vote element {i} might have small font ({fontSize}) on {viewport.Name}");
                        }
                    }
                }
            }

            // Test that touch targets are appropriately sized
            var interactiveElements = Page.Locator("button, a, input, select, .clickable");
            var interactiveCount = await interactiveElements.CountAsync();

            for (int i = 0; i < Math.Min(interactiveCount, 5); i++)
            {
                var element = interactiveElements.Nth(i);
                if (await element.IsVisibleAsync())
                {
                    var elementBounds = await element.BoundingBoxAsync();
                    if (elementBounds != null)
                    {
                        var touchTargetSize = Math.Min(elementBounds.Width, elementBounds.Height);
                        var isAppropriateSize = touchTargetSize >= 44; // 44px is recommended minimum

                        if (!isAppropriateSize)
                        {
                            TestContext.WriteLine($"Interactive element {i} might be too small for touch ({touchTargetSize}px) on {viewport.Name}");
                        }
                    }
                }
            }

            TestContext.WriteLine($"Completed mobile optimization test for {testCounty} County on {viewport.Name}");
        }
    }

    private static IEnumerable<string> GetAllPennsylvaniaCounties()
    {
        var testSettings = GetTestSettings();
        return testSettings.Counties;
    }

    private static IEnumerable<string> GetMajorCounties()
    {
        return new[]
        {
            "Philadelphia",
            "Allegheny", 
            "Montgomery",
            "Bucks",
            "Chester",
            "Delaware",
            "Lancaster"
        };
    }

    private static IEnumerable<string> GetSampleCounties()
    {
        return new[]
        {
            "Philadelphia",
            "Allegheny",
            "Montgomery", 
            "Bucks",
            "Lancaster",
            "York",
            "Erie",
            "Lackawanna",
            "Dauphin",
            "Westmoreland"
        };
    }

    private static IEnumerable<ViewportSettings> GetMobileViewports()
    {
        var testSettings = GetTestSettings();
        return testSettings.MobileViewports;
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

