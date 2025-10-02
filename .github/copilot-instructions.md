# Pennsylvania Election Returns Website - Test Instructions

## Project Overview
Create a .NET 8.0 NUnit test project using Playwright to test the Pennsylvania Election Returns website (https://www.electionreturns.pa.gov/) with focus on mobile responsiveness and accessibility testing.

## Project Setup Requirements

### Test Project Structure
- Create a separate NUnit test project
- Target .NET 8.0
- Use Playwright for browser automation
- Organize tests by categories in separate folders:
  - `MobileTests/`
  - `AccessibilityTests/`
  - `CountyTests/`
  - `NavigationTests/`

### Required NuGet Packages
```xml
<PackageReference Include="Microsoft.Playwright.NUnit" Version="latest" />
<PackageReference Include="NUnit" Version="latest" />
<PackageReference Include="NUnit3TestAdapter" Version="latest" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="latest" />
```

### Configuration (appsettings.json)
Create an appsettings.json file with the following configurable parameters:
```json
{
  "TestSettings": {
    "BaseUrl": "https://www.electionreturns.pa.gov/",
    "BrowserSettings": {
      "Headless": true,
      "Browser": "chromium",
      "MobileBrowser": "chromium",
      "DesktopBrowser": "chromium",
      "SlowMo": 0,
      "Timeout": 30000
    },
    "MobileViewports": [
      {
        "Name": "iPhone 13",
        "Width": 390,
        "Height": 844,
        "DeviceScaleFactor": 3,
        "IsMobile": true,
        "HasTouch": true,
        "UserAgent": "Mozilla/5.0 (iPhone; CPU iPhone OS 15_0 like Mac OS X) AppleWebKit/605.1.15"
      },
      {
        "Name": "Samsung Galaxy S21",
        "Width": 360,
        "Height": 800,
        "DeviceScaleFactor": 3,
        "IsMobile": true,
        "HasTouch": true,
        "UserAgent": "Mozilla/5.0 (Linux; Android 11; SM-G991B) AppleWebKit/537.36"
      },
      {
        "Name": "iPad",
        "Width": 768,
        "Height": 1024,
        "DeviceScaleFactor": 2,
        "IsMobile": true,
        "HasTouch": true,
        "UserAgent": "Mozilla/5.0 (iPad; CPU OS 15_0 like Mac OS X) AppleWebKit/605.1.15"
      }
    ],
    "DesktopViewports": [
      {
        "Name": "Desktop 1920x1080",
        "Width": 1920,
        "Height": 1080,
        "DeviceScaleFactor": 1,
        "IsMobile": false,
        "HasTouch": false
      },
      {
        "Name": "Desktop 1366x768",
        "Width": 1366,
        "Height": 768,
        "DeviceScaleFactor": 1,
        "IsMobile": false,
        "HasTouch": false
      }
    ],
    "Counties": [
      "Adams", "Allegheny", "Armstrong", "Beaver", "Bedford", "Berks", "Blair", "Bradford",
      "Bucks", "Butler", "Cambria", "Cameron", "Carbon", "Centre", "Chester", "Clarion",
      "Clearfield", "Clinton", "Columbia", "Crawford", "Cumberland", "Dauphin", "Delaware",
      "Elk", "Erie", "Fayette", "Forest", "Franklin", "Fulton", "Greene", "Huntingdon",
      "Indiana", "Jefferson", "Juniata", "Lackawanna", "Lancaster", "Lawrence", "Lebanon",
      "Lehigh", "Luzerne", "Lycoming", "McKEAN", "Mercer", "Mifflin", "Monroe", "Montgomery",
      "Montour", "Northampton", "Northumberland", "Perry", "Philadelphia", "Pike", "Potter",
      "Schuylkill", "Snyder", "Somerset", "Sullivan", "Susquehanna", "Tioga", "Union",
      "Venango", "Warren", "Washington", "Wayne", "Westmoreland", "Wyoming", "York"
    ]
  }
}
```

## Test Categories to Implement

### 1. Mobile Responsiveness Tests (`MobileTests/`)

#### MobileNavigationTests.cs
- **Test mobile menu functionality**: Verify hamburger menu, dropdown menus work on mobile devices
- **Test county filter on mobile**: Ensure county search and selection works with touch interactions
- **Test vote result displays on mobile**: Verify progress bars, candidate information display properly on small screens
- **Test scrolling behavior**: Ensure all content is accessible through scrolling on mobile devices
- **Test touch interactions**: Verify tap targets are appropriately sized for finger navigation

#### MobileLayoutTests.cs
- **Test responsive breakpoints**: Verify layout adapts correctly at different screen sizes
- **Test text readability**: Ensure font sizes are appropriate for mobile viewing
- **Test image scaling**: Verify county map and logos scale properly on mobile devices
- **Test table responsiveness**: Ensure election result tables are readable on mobile screens
- **Test button sizing**: Verify buttons and links have appropriate touch target sizes

#### MobileViewportTests.cs
- **Test across multiple mobile devices**: Run tests on iPhone, Android, and tablet viewports
- **Test orientation changes**: Verify layout works in both portrait and landscape modes
- **Test zoom functionality**: Ensure content remains usable when zoomed on mobile devices

### 2. Accessibility Tests (`AccessibilityTests/`)

#### KeyboardNavigationTests.cs
- **Test tab navigation**: Verify all interactive elements can be reached via keyboard navigation
- **Test skip links**: Ensure skip-to-content links work properly
- **Test focus indicators**: Verify visible focus indicators on all focusable elements
- **Test escape key functionality**: Verify modals and dropdowns can be closed with escape key
- **Test arrow key navigation**: Test navigation within county lists and menus

#### ScreenReaderTests.cs
- **Test ARIA labels**: Verify progress bars, buttons, and interactive elements have proper ARIA labels
- **Test heading structure**: Ensure proper heading hierarchy (h1, h2, h3, etc.)
- **Test alt text**: Verify images have appropriate alternative text
- **Test landmark roles**: Ensure proper ARIA landmarks (navigation, main, complementary)
- **Test live regions**: Verify dynamic content updates are announced to screen readers

#### ColorContrastTests.cs
- **Test color contrast ratios**: Verify text meets WCAG 2.1 AA standards for color contrast
- **Test focus visibility**: Ensure focus indicators have sufficient contrast
- **Test error messaging**: Verify error states have appropriate contrast and are clearly visible

#### SemanticHtmlTests.cs
- **Test proper HTML structure**: Verify semantic HTML elements are used correctly
- **Test form labels**: Ensure form inputs have proper labels
- **Test table headers**: Verify election result tables have proper headers
- **Test button semantics**: Ensure buttons vs links are used appropriately

### 3. County-Specific Tests (`CountyTests/`)

#### CountyFilterTests.cs
- **Test county search functionality**: Verify search finds correct counties from the 67 PA counties
- **Test county selection**: Ensure clicking/tapping county names filters results correctly
- **Test county map interactions**: Verify county map highlighting and selection work on both mobile and desktop
- **Test "All Counties" vs individual county filtering**: Ensure proper data display for statewide vs county-specific results

#### CountyDataDisplayTests.cs
- **Test each county individually**: Create parameterized tests to verify each of the 67 counties displays properly
- **Test county-specific vote breakdowns**: Verify "By County" links work for all election races
- **Test county data consistency**: Ensure county names match between filter, map, and results

### 4. Navigation and UI Tests (`NavigationTests/`)

#### MainNavigationTests.cs
- **Test primary navigation menu**: Verify Home, Reports, Elections, Counties, Offices, Other Links work
- **Test breadcrumb navigation**: Ensure users can navigate back through site hierarchy
- **Test page loading**: Verify all pages load without errors and display expected content
- **Test responsive navigation**: Ensure navigation works on both mobile and desktop viewports

#### ElectionDisplayTests.cs
- **Test election header information**: Verify election date, type, and status display correctly
- **Test candidate information display**: Ensure candidate names, parties, and vote counts are visible
- **Test progress bar functionality**: Verify vote percentage progress bars render correctly
- **Test "Unofficial Results" messaging**: Ensure proper labeling of result status

## Test Implementation Guidelines

### Base Test Class Structure
Create a base test class that:
- Initializes Playwright with settings from appsettings.json
- Provides helper methods for common operations
- Handles browser context setup for mobile vs desktop testing
- Includes accessibility testing utilities

### Test Naming Convention
- Use descriptive test names that include the device/viewport being tested
- Example: `Test_County_Filter_Mobile_iPhone13()`, `Test_Navigation_Accessibility_Desktop()`

### Error Handling
- If any underlying API calls fail during UI testing, the test should fail
- Log clear error messages when elements are not found or interactions fail
- Capture screenshots on test failures for debugging

### Test Data
- Use the default/current active election for all tests
- Test against live data from the website
- No need to mock or simulate election data

### Parameterized Testing
- Create parameterized tests for testing all 67 Pennsylvania counties
- Create parameterized tests for different mobile viewports
- Use data from appsettings.json for viewport configurations

### Performance Considerations
- Include reasonable timeouts for page loads and element interactions
- Use explicit waits for dynamic content loading
- Consider that election night traffic may affect response times

## Success Criteria
Tests should verify that:
1. The website is fully functional on mobile devices with touch interactions
2. All content is accessible via keyboard navigation
3. Screen readers can properly interpret all content and interactive elements
4. Color contrast meets accessibility standards
5. All 67 Pennsylvania counties can be selected and display data correctly
6. Navigation works consistently across mobile and desktop viewports
7. Election results display properly regardless of screen size or input method

## Additional Notes
- Focus on positive test scenarios only
- Prioritize mobile and accessibility testing over API or calculation testing
- Tests should run against the live website
- All browser and viewport settings should be configurable via appsettings.json
- Tests should be stable and reliable for continuous integration