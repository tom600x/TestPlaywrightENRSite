# Test Documentation - Pennsylvania Election Returns Test Suite

This document provides detailed information about each test in the Pennsylvania Election Returns test suite, including what each test does and how to run individual tests.

## Table of Contents
- [Accessibility Tests](#accessibility-tests)
- [Mobile Tests](#mobile-tests)
- [County Tests](#county-tests)
- [Navigation Tests](#navigation-tests)
- [How to Run Individual Tests](#how-to-run-individual-tests)

---

## Accessibility Tests

Tests for WCAG 2.1 AA compliance and accessibility standards across all viewports.

### KeyboardNavigationTests

#### Test_Tab_Navigation
**Purpose**: Verifies that all interactive elements can be navigated using the Tab key and that focus indicators are visible.
```bash
dotnet test --filter "Test_Tab_Navigation"
```

#### Test_Skip_Links
**Purpose**: Tests that skip-to-content links are present and functional for screen reader users.
```bash
dotnet test --filter "Test_Skip_Links"
```

#### Test_Focus_Indicators
**Purpose**: Ensures that focus indicators are visible and meet contrast requirements when navigating with keyboard.
```bash
dotnet test --filter "Test_Focus_Indicators"
```

#### Test_Escape_Key_Functionality
**Purpose**: Verifies that dropdown menus and modal dialogs can be closed using the Escape key.
```bash
dotnet test --filter "Test_Escape_Key_Functionality"
```

#### Test_Arrow_Key_Navigation
**Purpose**: Tests arrow key navigation within dropdown menus and list components.
```bash
dotnet test --filter "Test_Arrow_Key_Navigation"
```

#### Test_Enter_Space_Key_Activation
**Purpose**: Ensures that buttons and links can be activated using Enter and Space keys.
```bash
dotnet test --filter "Test_Enter_Space_Key_Activation"
```

### ScreenReaderTests

#### Test_ARIA_Labels
**Purpose**: Verifies that interactive elements have proper ARIA labels for screen reader accessibility.
```bash
dotnet test --filter "Test_ARIA_Labels"
```

#### Test_Heading_Structure
**Purpose**: Checks that the page has a proper heading hierarchy (h1, h2, h3, etc.) without skipping levels.
```bash
dotnet test --filter "Test_Heading_Structure"
```

#### Test_Alt_Text
**Purpose**: Ensures that all images have appropriate alternative text for screen readers.
```bash
dotnet test --filter "Test_Alt_Text"
```

#### Test_Landmark_Roles
**Purpose**: Verifies that proper ARIA landmark roles (navigation, main, complementary) are present.
```bash
dotnet test --filter "Test_Landmark_Roles"
```

#### Test_Live_Regions
**Purpose**: Tests that dynamic content updates are announced to screen readers using live regions.
```bash
dotnet test --filter "Test_Live_Regions"
```

### ColorContrastTests

#### Test_Text_Color_Contrast
**Purpose**: Verifies that text meets WCAG 2.1 AA color contrast ratios (4.5:1 for normal text).
```bash
dotnet test --filter "Test_Text_Color_Contrast"
```

#### Test_Link_Color_Contrast
**Purpose**: Ensures that links have sufficient color contrast and are distinguishable from surrounding text.
```bash
dotnet test --filter "Test_Link_Color_Contrast"
```

#### Test_Focus_Indicator_Contrast
**Purpose**: Tests that focus indicators meet contrast requirements and are clearly visible.
```bash
dotnet test --filter "Test_Focus_Indicator_Contrast"
```

#### Test_Error_Message_Contrast
**Purpose**: Verifies that error messages have appropriate contrast and are clearly visible.
```bash
dotnet test --filter "Test_Error_Message_Contrast"
```

#### Test_Vote_Progress_Bar_Contrast
**Purpose**: Ensures that vote percentage progress bars have sufficient contrast for readability.
```bash
dotnet test --filter "Test_Vote_Progress_Bar_Contrast"
```

### SemanticHtmlTests

#### Test_Proper_Html_Structure_Desktop
**Purpose**: Verifies that semantic HTML elements are used correctly on desktop viewports.
```bash
dotnet test --filter "Test_Proper_Html_Structure_Desktop"
```

#### Test_Form_Labels_Desktop
**Purpose**: Ensures that form inputs have proper labels associated with them.
```bash
dotnet test --filter "Test_Form_Labels_Desktop"
```

#### Test_Table_Headers_Desktop
**Purpose**: Verifies that election result tables have proper header elements.
```bash
dotnet test --filter "Test_Table_Headers_Desktop"
```

#### Test_Button_Semantics_Desktop
**Purpose**: Tests that buttons vs links are used appropriately based on their function.
```bash
dotnet test --filter "Test_Button_Semantics_Desktop"
```

#### Test_Heading_Structure_Desktop
**Purpose**: Checks heading hierarchy specifically for desktop layout.
```bash
dotnet test --filter "Test_Heading_Structure_Desktop"
```

#### Test_Semantic_Html_Mobile
**Purpose**: Verifies semantic HTML structure on mobile viewports across different devices.
```bash
dotnet test --filter "Test_Semantic_Html_Mobile"
```

---

## Mobile Tests

Tests for mobile responsiveness, touch interactions, and mobile-specific functionality.

### MobileNavigationTests

#### Test_Mobile_Menu_Functionality
**Purpose**: Tests that the hamburger menu and mobile navigation work properly with touch interactions.
```bash
dotnet test --filter "Test_Mobile_Menu_Functionality"
```

#### Test_County_Filter_Mobile
**Purpose**: Verifies that county search and selection work correctly on mobile devices with touch.
```bash
dotnet test --filter "Test_County_Filter_Mobile"
```

#### Test_Vote_Results_Display_Mobile
**Purpose**: Ensures that election results, progress bars, and candidate information display properly on mobile screens.
```bash
dotnet test --filter "Test_Vote_Results_Display_Mobile"
```

#### Test_Scrolling_Behavior_Mobile
**Purpose**: Tests that all content is accessible through scrolling on mobile devices.
```bash
dotnet test --filter "Test_Scrolling_Behavior_Mobile"
```

#### Test_Touch_Interactions_Mobile
**Purpose**: Verifies that tap targets are appropriately sized for finger navigation (minimum 44x44px).
```bash
dotnet test --filter "Test_Touch_Interactions_Mobile"
```

### MobileLayoutTests

#### Test_Mobile_Layout_Responsive
**Purpose**: Tests that the layout adapts correctly at different mobile screen sizes and breakpoints.
```bash
dotnet test --filter "Test_Mobile_Layout_Responsive"
```

#### Test_Text_Readability_Mobile
**Purpose**: Ensures that font sizes are appropriate for mobile viewing and text remains readable.
```bash
dotnet test --filter "Test_Text_Readability_Mobile"
```

#### Test_Image_Scaling_Mobile
**Purpose**: Verifies that the county map and logos scale properly on mobile devices.
```bash
dotnet test --filter "Test_Image_Scaling_Mobile"
```

#### Test_Table_Mobile_Display
**Purpose**: Ensures that election result tables are readable and usable on mobile screens.
```bash
dotnet test --filter "Test_Table_Mobile_Display"
```

#### Test_Button_Touch_Targets
**Purpose**: Tests that buttons and links have appropriate touch target sizes for mobile use.
```bash
dotnet test --filter "Test_Button_Touch_Targets"
```

### MobileViewportTests

#### Test_Viewport_Configuration
**Purpose**: Tests the application across multiple mobile device viewports (iPhone, Android, iPad).
```bash
dotnet test --filter "Test_Viewport_Configuration"
```

#### Test_Orientation_Support
**Purpose**: Verifies that the layout works in both portrait and landscape orientations.
```bash
dotnet test --filter "Test_Orientation_Support"
```

#### Test_Touch_Interactions
**Purpose**: Tests touch-specific interactions and gestures on mobile devices.
```bash
dotnet test --filter "Test_Touch_Interactions"
```

#### Test_Mobile_Performance
**Purpose**: Checks that the application performs adequately on mobile devices.
```bash
dotnet test --filter "Test_Mobile_Performance"
```

#### Test_Mobile_Scrolling
**Purpose**: Verifies smooth scrolling behavior on mobile viewports.
```bash
dotnet test --filter "Test_Mobile_Scrolling"
```

#### Test_Content_Visibility_Across_Viewports
**Purpose**: Ensures that all content is visible and accessible across different mobile viewport sizes.
```bash
dotnet test --filter "Test_Content_Visibility_Across_Viewports"
```

---

## County Tests

Tests for Pennsylvania county-specific functionality across all 67 counties.

### CountyFilterTests

#### Test_County_Search_Functionality
**Purpose**: Verifies that the county search finds correct counties from all 67 PA counties.
```bash
dotnet test --filter "Test_County_Search_Functionality"
```

#### Test_County_Map_Interactions
**Purpose**: Tests that the county map highlighting and selection work on both mobile and desktop.
```bash
dotnet test --filter "Test_County_Map_Interactions"
```

#### Test_All_Counties_vs_Individual_County_Filter
**Purpose**: Ensures proper data display for statewide vs county-specific results.
```bash
dotnet test --filter "Test_All_Counties_vs_Individual_County_Filter"
```

#### Test_County_Filter_Reset
**Purpose**: Tests that county filters can be reset to show all counties.
```bash
dotnet test --filter "Test_County_Filter_Reset"
```

#### Test_County_Selection_Mobile
**Purpose**: Verifies that county selection works properly on mobile devices.
```bash
dotnet test --filter "Test_County_Selection_Mobile"
```

### CountyDataDisplayTests

#### Test_Individual_County_Displays_Properly
**Purpose**: Parameterized test that verifies each of the 67 PA counties displays properly. Each county runs as a separate test.
```bash
# Test all counties
dotnet test --filter "Test_Individual_County_Displays_Properly"

# Test specific county (example: Adams County)
dotnet test --filter "Test_Individual_County_Displays_Properly and DisplayName~Adams"

# Test Philadelphia County specifically
dotnet test --filter "Test_Individual_County_Displays_Properly and DisplayName~Philadelphia"
```

#### Test_County_Data_Consistency
**Purpose**: Ensures county names match between filter, map, and results for major counties.
```bash
dotnet test --filter "Test_County_Data_Consistency"
```

#### Test_County_Vote_Breakdowns_Mobile
**Purpose**: Verifies that "By County" links work for all election races on mobile.
```bash
dotnet test --filter "Test_County_Vote_Breakdowns_Mobile"
```

#### Test_County_Data_Mobile_Optimization
**Purpose**: Tests that county data displays optimally on mobile devices.
```bash
dotnet test --filter "Test_County_Data_Mobile_Optimization"
```

#### Test_County_Navigation_Breadcrumbs
**Purpose**: Ensures users can navigate back through county selection hierarchy.
```bash
dotnet test --filter "Test_County_Navigation_Breadcrumbs"
```

---

## Navigation Tests

Tests for website navigation and election data display functionality.

### MainNavigationTests

#### Test_Primary_Navigation_Menu
**Purpose**: Verifies that the main navigation menu (Home, Reports, Elections, Counties, Offices, Other Links) works correctly.
```bash
dotnet test --filter "Test_Primary_Navigation_Menu"
```

#### Test_Breadcrumb_Navigation
**Purpose**: Ensures that users can navigate back through the site hierarchy using breadcrumbs.
```bash
dotnet test --filter "Test_Breadcrumb_Navigation"
```

#### Test_Page_Loading
**Purpose**: Verifies that all pages load without errors and display expected content.
```bash
dotnet test --filter "Test_Page_Loading"
```

#### Test_Responsive_Navigation
**Purpose**: Ensures that navigation works consistently across mobile and desktop viewports.
```bash
dotnet test --filter "Test_Responsive_Navigation"
```

#### Test_Secondary_Navigation_Elements
**Purpose**: Tests secondary navigation elements and dropdowns.
```bash
dotnet test --filter "Test_Secondary_Navigation_Elements"
```

#### Test_Page_Load_Across_All_Viewports
**Purpose**: Verifies that pages load successfully across all configured viewports.
```bash
dotnet test --filter "Test_Page_Load_Across_All_Viewports"
```

### ElectionDisplayTests

#### Test_Election_Header_Information_Desktop
**Purpose**: Verifies that election date, type, and status display correctly on desktop.
```bash
dotnet test --filter "Test_Election_Header_Information_Desktop"
```

#### Test_Candidate_Information_Display_Desktop
**Purpose**: Ensures that candidate names, parties, and vote counts are visible and properly formatted.
```bash
dotnet test --filter "Test_Candidate_Information_Display_Desktop"
```

#### Test_Progress_Bar_Functionality_Desktop
**Purpose**: Tests that vote percentage progress bars render correctly and show accurate data.
```bash
dotnet test --filter "Test_Progress_Bar_Functionality_Desktop"
```

#### Test_Unofficial_Results_Messaging_Desktop
**Purpose**: Ensures proper labeling of result status (Official vs Unofficial).
```bash
dotnet test --filter "Test_Unofficial_Results_Messaging_Desktop"
```

#### Test_Election_Display_Mobile
**Purpose**: Verifies that election information displays properly on mobile devices.
```bash
dotnet test --filter "Test_Election_Display_Mobile"
```

---

## How to Run Individual Tests

### Running Specific Tests

#### By Test Name
```bash
# Run a specific test method
dotnet test --filter "Test_Tab_Navigation"

# Run a test for a specific viewport
dotnet test --filter "Test_Tab_Navigation and DisplayName~iPhone"
```

#### By Test Class
```bash
# Run all tests in a specific class
dotnet test --filter "ClassName~KeyboardNavigationTests"

# Run all accessibility color contrast tests
dotnet test --filter "ClassName~ColorContrastTests"
```

#### By Category
```bash
# Run all tests in a category
dotnet test --filter "TestCategory=Accessibility"
dotnet test --filter "TestCategory=Mobile"
dotnet test --filter "TestCategory=County"
dotnet test --filter "TestCategory=Navigation"
```

#### By Viewport/Device
```bash
# Run tests for specific devices
dotnet test --filter "DisplayName~iPhone"
dotnet test --filter "DisplayName~Desktop"
dotnet test --filter "DisplayName~Samsung"

# Run tests for mobile viewports only
dotnet test --filter "DisplayName~iPhone or DisplayName~Samsung or DisplayName~iPad"
```

#### By County
```bash
# Test specific counties
dotnet test --filter "DisplayName~Philadelphia"
dotnet test --filter "DisplayName~Allegheny"
dotnet test --filter "DisplayName~Montgomery"
```

### Advanced Filtering

#### Combine Multiple Filters
```bash
# Run accessibility tests on mobile devices only
dotnet test --filter "TestCategory=Accessibility and (DisplayName~iPhone or DisplayName~Samsung or DisplayName~iPad)"

# Run county tests for specific counties
dotnet test --filter "TestCategory=County and (DisplayName~Philadelphia or DisplayName~Allegheny)"

# Run specific test on desktop viewports
dotnet test --filter "Test_Tab_Navigation and (DisplayName~Desktop or DisplayName~1920 or DisplayName~1366)"
```

#### Exclude Tests
```bash
# Run all tests except mobile tests
dotnet test --filter "TestCategory!=Mobile"

# Run accessibility tests but exclude color contrast tests
dotnet test --filter "TestCategory=Accessibility and ClassName!~ColorContrastTests"
```

### Output Options

#### Verbose Output
```bash
# Get detailed test output
dotnet test --filter "Test_Tab_Navigation" --logger "console;verbosity=detailed"
```

#### Generate Reports
```bash
# Generate TRX report for specific tests
dotnet test --filter "TestCategory=Accessibility" --logger "trx;LogFileName=AccessibilityTests.trx"
```

#### Debug Mode
For debugging individual tests, set in `appsettings.json`:
```json
{
  "BrowserSettings": {
    "Headless": false,
    "SlowMo": 2000
  }
}
```

Then run:
```bash
dotnet test --filter "Test_Tab_Navigation and DisplayName~iPhone"
```

---

## Test Data and Configuration

### Viewport Testing
Each test that supports multiple viewports will run against:
- **Mobile**: iPhone 13, Samsung Galaxy S21, iPad
- **Desktop**: 1920x1080, 1366x768

### County Testing
County-specific tests run against all 67 Pennsylvania counties:
- Adams, Allegheny, Armstrong, Beaver, Bedford, Berks, Blair, Bradford, Bucks, Butler, Cambria, Cameron, Carbon, Centre, Chester, Clarion, Clearfield, Clinton, Columbia, Crawford, Cumberland, Dauphin, Delaware, Elk, Erie, Fayette, Forest, Franklin, Fulton, Greene, Huntingdon, Indiana, Jefferson, Juniata, Lackawanna, Lancaster, Lawrence, Lebanon, Lehigh, Luzerne, Lycoming, McKean, Mercer, Mifflin, Monroe, Montgomery, Montour, Northampton, Northumberland, Perry, Philadelphia, Pike, Potter, Schuylkill, Snyder, Somerset, Sullivan, Susquehanna, Tioga, Union, Venango, Warren, Washington, Wayne, Westmoreland, Wyoming, York

### Test Execution Time
- **Individual Test**: 10-30 seconds
- **Test Class**: 2-10 minutes
- **Category**: 5-30 minutes
- **Full Suite**: 10-20 minutes

This documentation helps you understand exactly what each test does and how to run specific tests for targeted validation of the Pennsylvania Election Returns website functionality.