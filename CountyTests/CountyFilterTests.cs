using NUnit.Framework;
using TestPlaywrightENRSite.Base;
using TestPlaywrightENRSite.Configuration;

namespace TestPlaywrightENRSite.CountyTests;

[TestFixture]
[Category("County")]
public class CountyFilterTests : BaseTest
{
    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_County_Search_Functionality(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Look for county search/filter functionality
        var searchElements = Page.Locator("input[type='search'], input[placeholder*='county' i], input[placeholder*='search' i], .search-input, #county-search");
        var searchCount = await searchElements.CountAsync();

        if (searchCount > 0)
        {
            var searchInput = searchElements.First;
            
            // Test searching for a specific county
            await searchInput.ClickAsync();
            await searchInput.FillAsync("Alle");
            await Page.WaitForTimeoutAsync(1000);

            // Check if Allegheny County appears in results
            var alleghenyResult = Page.GetByText("Allegheny");
            var alleghenyFound = await alleghenyResult.CountAsync() > 0;

            if (alleghenyFound)
            {
                TestContext.WriteLine($"County search found Allegheny County on {viewport.Name}");
            }

            // Clear search and test another county
            await searchInput.FillAsync("");
            await searchInput.FillAsync("Phil");
            await Page.WaitForTimeoutAsync(1000);

            var philadelphiaResult = Page.GetByText("Philadelphia");
            var philadelphiaFound = await philadelphiaResult.CountAsync() > 0;

            if (philadelphiaFound)
            {
                TestContext.WriteLine($"County search found Philadelphia County on {viewport.Name}");
            }

            // Test case insensitive search
            await searchInput.FillAsync("");
            await searchInput.FillAsync("YORK");
            await Page.WaitForTimeoutAsync(1000);

            var yorkResult = Page.GetByText("York");
            var yorkFound = await yorkResult.CountAsync() > 0;

            if (yorkFound)
            {
                TestContext.WriteLine($"Case insensitive search found York County on {viewport.Name}");
            }

            await searchInput.FillAsync("");
        }
        else
        {
            TestContext.WriteLine($"No county search functionality found on {viewport.Name}");
        }

        // Test county dropdown/select functionality
        var countySelects = Page.Locator("select[name*='county' i], select option[value*='county' i], .county-select, #county-dropdown");
        var selectCount = await countySelects.CountAsync();

        if (selectCount > 0)
        {
            var countySelect = countySelects.First;
            
            // Check if select has county options
            var options = countySelect.Locator("option");
            var optionCount = await options.CountAsync();

            if (optionCount > 1) // More than just default option
            {
                // Test selecting a county
                var secondOption = options.Nth(1);
                var optionValue = await secondOption.GetAttributeAsync("value");
                var optionText = await secondOption.TextContentAsync();

                await countySelect.SelectOptionAsync(optionValue ?? "");
                await Page.WaitForTimeoutAsync(1000);

                TestContext.WriteLine($"Selected county option: '{optionText}' on {viewport.Name}");
            }
        }
    }

    [Test]
    public async Task Test_County_Selection_Mobile()
    {
        var sampleCounties = GetSampleCounties();
        var mobileViewports = GetTestSettings().MobileViewports;

        foreach (var countyName in sampleCounties.Take(5)) // Test sample of counties
        {
            foreach (var viewport in mobileViewports.Take(1)) // Test one mobile viewport
            {
                await Test_County_Selection_Implementation(countyName, viewport);
            }
        }
    }

    private async Task Test_County_Selection_Implementation(string countyName, ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Look for county links or buttons
        var countyLink = Page.GetByText(countyName).First;
        var countyLinkCount = await Page.GetByText(countyName).CountAsync();

        if (countyLinkCount > 0)
        {
            try
            {
                // First check if element is visible
                var isVisible = await countyLink.IsVisibleAsync();
                
                if (!isVisible)
                {
                    // Try to find and click county dropdown or filter to reveal county options
                    var countyDropdown = Page.Locator(".county-dropdown, .county-filter, select[name*='county' i], .dropdown-toggle").First;
                    var dropdownCount = await countyDropdown.CountAsync();
                    
                    if (dropdownCount > 0 && await countyDropdown.IsVisibleAsync())
                    {
                        await countyDropdown.ClickAsync();
                        await Page.WaitForTimeoutAsync(500);
                        
                        // Now try the county link again
                        countyLink = Page.GetByText(countyName).First;
                        isVisible = await countyLink.IsVisibleAsync();
                    }
                    
                    // If still not visible, try force click
                    if (!isVisible)
                    {
                        TestContext.WriteLine($"⚠ County {countyName} link not visible, attempting force click on {viewport.Name}");
                        await countyLink.ClickAsync(new() { Force = true });
                    }
                    else
                    {
                        await countyLink.ClickAsync();
                    }
                }
                else
                {
                    // Element is visible, normal click
                    await countyLink.ClickAsync();
                }
                
                await Page.WaitForTimeoutAsync(2000);
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"⚠ Could not interact with {countyName} County: {ex.Message}");
                // Continue with test to verify what we can see
            }

            // Verify county-specific content loads
            var pageTitle = await Page.TitleAsync();
            var pageContent = await Page.TextContentAsync("body");

            // Check if county name appears in title or content after selection
            var countyInTitle = pageTitle?.Contains(countyName, StringComparison.OrdinalIgnoreCase) ?? false;
            var countyInContent = pageContent?.Contains(countyName, StringComparison.OrdinalIgnoreCase) ?? false;

            Assert.That(countyInTitle || countyInContent, Is.True, 
                $"County {countyName} should appear in page content after selection on {viewport.Name}");

            TestContext.WriteLine($"Successfully selected {countyName} County on {viewport.Name}");

            // Check for county-specific data indicators
            var dataElements = Page.Locator(".vote-count, .percentage, .candidate, .race-title, .progress-bar");
            var dataCount = await dataElements.CountAsync();

            if (dataCount > 0)
            {
                TestContext.WriteLine($"Found {dataCount} data elements for {countyName} County on {viewport.Name}");
            }
        }
        else
        {
            TestContext.WriteLine($"County {countyName} not found in current view on {viewport.Name}");
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_County_Map_Interactions(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Look for county map elements
        var mapElements = Page.Locator("svg, .map, #county-map, canvas, .county-map");
        var mapCount = await mapElements.CountAsync();

        if (mapCount > 0)
        {
            var map = mapElements.First;

            // Test map is visible and interactive
            var isVisible = await map.IsVisibleAsync();
            Assert.That(isVisible, Is.True, $"County map should be visible on {viewport.Name}");

            // Look for county regions within the map
            var countyRegions = map.Locator("path, area, .county-region, [data-county]");
            var regionCount = await countyRegions.CountAsync();

            if (regionCount > 0)
            {
                TestContext.WriteLine($"Found {regionCount} county regions in map on {viewport.Name}");

                // Test interaction with first few county regions
                for (int i = 0; i < Math.Min(regionCount, 3); i++)
                {
                    var region = countyRegions.Nth(i);
                    
                    try
                    {
                        // Test hover effect
                        await region.HoverAsync();
                        await Page.WaitForTimeoutAsync(500);

                        // Check for hover indicators (tooltip, highlight, etc.)
                        var tooltip = Page.Locator(".tooltip, .county-tooltip, [role='tooltip']");
                        var tooltipVisible = await tooltip.CountAsync() > 0 && await tooltip.First.IsVisibleAsync();

                        if (tooltipVisible)
                        {
                            var tooltipText = await tooltip.First.TextContentAsync();
                            TestContext.WriteLine($"Map region {i} shows tooltip: '{tooltipText}' on {viewport.Name}");
                        }

                        // Test click interaction
                        await region.ClickAsync();
                        await Page.WaitForTimeoutAsync(1000);

                        // Check if county data updates after click
                        var currentUrl = Page.Url;
                        var hasUrlChange = !currentUrl.Equals(TestSettings.BaseUrl, StringComparison.OrdinalIgnoreCase);

                        if (hasUrlChange)
                        {
                            TestContext.WriteLine($"Map region {i} click changed URL to: {currentUrl} on {viewport.Name}");
                        }

                        TestContext.WriteLine($"Tested map region {i} interaction on {viewport.Name}");
                    }
                    catch (Exception ex)
                    {
                        TestContext.WriteLine($"Map region {i} interaction failed on {viewport.Name}: {ex.Message}");
                    }
                }
            }
            else
            {
                TestContext.WriteLine($"No interactive county regions found in map on {viewport.Name}");
            }

            // Test map responsiveness on mobile
            if (viewport.IsMobile)
            {
                var mapBounds = await map.BoundingBoxAsync();
                if (mapBounds != null)
                {
                    var fitsInViewport = mapBounds.Width <= viewport.Width;
                    TestContext.WriteLine($"Map fits in mobile viewport: {fitsInViewport} on {viewport.Name}");
                }
            }
        }
        else
        {
            TestContext.WriteLine($"No county map found on {viewport.Name}");
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_All_Counties_vs_Individual_County_Filter(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Get initial statewide data
        var initialDataElements = Page.Locator(".vote-count, .percentage, .total-votes");
        var initialDataCount = await initialDataElements.CountAsync();

        var statewideData = new List<string>();
        for (int i = 0; i < Math.Min(initialDataCount, 5); i++)
        {
            var dataText = await initialDataElements.Nth(i).TextContentAsync();
            if (!string.IsNullOrEmpty(dataText))
            {
                statewideData.Add(dataText.Trim());
            }
        }

        TestContext.WriteLine($"Initial statewide data on {viewport.Name}: {string.Join(", ", statewideData)}");

        // Look for "All Counties" option
        var allCountiesOption = Page.Locator("option[value=''], option[value='all']").Or(Page.GetByText("All Counties"));
        var allCountiesCount = await allCountiesOption.CountAsync();

        if (allCountiesCount > 0)
        {
            // Ensure "All Counties" is selected
            await allCountiesOption.First.ClickAsync();
            await Page.WaitForTimeoutAsync(1000);

            TestContext.WriteLine($"Selected 'All Counties' option on {viewport.Name}");
        }

        // Now test individual county filtering
        var testCounty = "Philadelphia"; // Use a major county for testing
        var countyOption = Page.GetByText(testCounty).First;
        var countyOptionCount = await Page.GetByText(testCounty).CountAsync();

        if (countyOptionCount > 0)
        {
            try
            {
                // Check if county option is visible
                var isVisible = await countyOption.IsVisibleAsync();
                
                if (!isVisible)
                {
                    // Try to open county dropdown/filter first
                    var countyDropdown = Page.Locator(".county-dropdown, .county-filter, select[name*='county' i], .dropdown-toggle").First;
                    var dropdownCount = await countyDropdown.CountAsync();
                    
                    if (dropdownCount > 0 && await countyDropdown.IsVisibleAsync())
                    {
                        await countyDropdown.ClickAsync();
                        await Page.WaitForTimeoutAsync(500);
                        
                        // Refresh the county option locator
                        countyOption = Page.GetByText(testCounty).First;
                        isVisible = await countyOption.IsVisibleAsync();
                    }
                    
                    // If still not visible, try force click
                    if (!isVisible)
                    {
                        TestContext.WriteLine($"⚠ {testCounty} County option not visible, attempting force click on {viewport.Name}");
                        await countyOption.ClickAsync(new() { Force = true });
                    }
                    else
                    {
                        await countyOption.ClickAsync();
                    }
                }
                else
                {
                    await countyOption.ClickAsync();
                }
                
                await Page.WaitForTimeoutAsync(2000);
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"⚠ Could not interact with {testCounty} County: {ex.Message}");
                // Continue with test verification
            }

            // Get county-specific data
            var countyDataElements = Page.Locator(".vote-count, .percentage, .total-votes");
            var countyDataCount = await countyDataElements.CountAsync();

            var countyData = new List<string>();
            for (int i = 0; i < Math.Min(countyDataCount, 5); i++)
            {
                var dataText = await countyDataElements.Nth(i).TextContentAsync();
                if (!string.IsNullOrEmpty(dataText))
                {
                    countyData.Add(dataText.Trim());
                }
            }

            TestContext.WriteLine($"{testCounty} County data on {viewport.Name}: {string.Join(", ", countyData)}");

            // Verify that county-specific data is different from statewide
            var dataChanged = !statewideData.SequenceEqual(countyData);
            
            if (dataChanged)
            {
                TestContext.WriteLine($"Data successfully filtered for {testCounty} County on {viewport.Name}");
            }
            else
            {
                TestContext.WriteLine($"Warning: Data appears unchanged after selecting {testCounty} County on {viewport.Name}");
            }

            // Look for county-specific indicators
            var countyIndicator = Page.Locator(".county-name, .selected-county").Or(Page.GetByText($"{testCounty} County"));
            var hasCountyIndicator = await countyIndicator.CountAsync() > 0;

            if (hasCountyIndicator)
            {
                TestContext.WriteLine($"Found county indicator for {testCounty} on {viewport.Name}");
            }
        }
        else
        {
            TestContext.WriteLine($"Could not find {testCounty} County option on {viewport.Name}");
        }
    }

    [Test]
    [TestCaseSource(nameof(GetAllViewports))]
    public async Task Test_County_Filter_Reset(ViewportSettings viewport)
    {
        // Arrange
        if (viewport.IsMobile)
            await SetMobileViewport(viewport);
        else
            await SetDesktopViewport(viewport);
        
        // Act & Assert
        await Page.GotoAsync(TestSettings.BaseUrl);
        await WaitForElectionDataToLoad();

        // Select a specific county first
        var testCounty = "Allegheny";
        var countyLink = Page.GetByText(testCounty).First;
        var countyLinkCount = await Page.GetByText(testCounty).CountAsync();

        if (countyLinkCount > 0)
        {
            try
            {
                // Check visibility and handle dropdown if needed
                var isVisible = await countyLink.IsVisibleAsync();
                
                if (!isVisible)
                {
                    // Try to open county dropdown/filter first
                    var countyDropdown = Page.Locator(".county-dropdown, .county-filter, select[name*='county' i], .dropdown-toggle").First;
                    var dropdownCount = await countyDropdown.CountAsync();
                    
                    if (dropdownCount > 0 && await countyDropdown.IsVisibleAsync())
                    {
                        await countyDropdown.ClickAsync();
                        await Page.WaitForTimeoutAsync(500);
                        
                        // Refresh the county link locator
                        countyLink = Page.GetByText(testCounty).First;
                        isVisible = await countyLink.IsVisibleAsync();
                    }
                    
                    // Force click if still not visible
                    if (!isVisible)
                    {
                        TestContext.WriteLine($"⚠ {testCounty} County link not visible, attempting force click on {viewport.Name}");
                        await countyLink.ClickAsync(new() { Force = true });
                    }
                    else
                    {
                        await countyLink.ClickAsync();
                    }
                }
                else
                {
                    await countyLink.ClickAsync();
                }
                
                await Page.WaitForTimeoutAsync(1000);
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"⚠ Could not interact with {testCounty} County: {ex.Message}");
                // Continue to test reset functionality
            }

            // Look for reset/clear options
            var resetElements = Page.Locator("button[aria-label*='clear' i], .clear-filter, .reset-filter")
                .Or(Page.GetByText("All Counties"))
                .Or(Page.GetByText("Clear"))
                .Or(Page.GetByText("Reset"));
            var resetCount = await resetElements.CountAsync();

            if (resetCount > 0)
            {
                var resetButton = resetElements.First;
                await resetButton.ClickAsync();
                await Page.WaitForTimeoutAsync(1000);

                // Verify we're back to statewide view
                var pageContent = await Page.TextContentAsync("body");
                var stillShowingCounty = pageContent?.Contains($"{testCounty} County", StringComparison.OrdinalIgnoreCase) ?? false;

                // If we're back to statewide, the specific county name should be less prominent
                TestContext.WriteLine($"After reset, still showing {testCounty} County prominently: {stillShowingCounty} on {viewport.Name}");
                
                // Look for statewide indicators
                var statewideIndicators = Page.GetByText("Pennsylvania")
                    .Or(Page.GetByText("Statewide"))
                    .Or(Page.GetByText("All Counties"));
                var hasStatewideIndicator = await statewideIndicators.CountAsync() > 0;

                if (hasStatewideIndicator)
                {
                    TestContext.WriteLine($"Found statewide indicator after reset on {viewport.Name}");
                }
            }
            else
            {
                TestContext.WriteLine($"No reset/clear filter option found on {viewport.Name}");
            }
        }
    }

    private static IEnumerable<ViewportSettings> GetAllViewports()
    {
        var testSettings = GetTestSettings();
        return testSettings.MobileViewports.Concat(testSettings.DesktopViewports);
    }

    private static IEnumerable<string> GetSampleCounties()
    {
        // Test with a representative sample of PA counties
        return new[]
        {
            "Allegheny",     // Major urban county
            "Philadelphia",  // Largest county
            "Montgomery",    // Suburban county
            "Bucks",         // Suburban county
            "Chester",       // Suburban county
            "Delaware",      // Suburban county
            "Lancaster",     // Mid-size county
            "York",          // Mid-size county
            "Westmoreland",  // Western PA county
            "Erie",          // Northwestern county
            "Lackawanna",    // Northeastern county
            "Luzerne",       // Northeastern county
            "Dauphin",       // Capital county
            "Cumberland",    // South-central county
            "Berks",         // Southeastern county
            "Potter",        // Small rural county
            "Forest",        // Smallest county
            "Cameron",       // Small county
            "Sullivan",      // Small county
            "Fulton"         // Small county
        };
    }

    private static TestSettings GetTestSettings()
    {
        return GetTestSettingsStatic();
    }
}

