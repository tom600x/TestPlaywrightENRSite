# Pennsylvania Election Returns Test Suite

A comprehensive .NET 8.0 NUnit test project using Playwright to test the Pennsylvania Election Returns website (https://www.electionreturns.pa.gov/) with focus on mobile responsiveness and accessibility testing.

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code (optional but recommended)
- Internet connection (tests run against live website)
- PowerShell (for Windows) or bash (for Linux/macOS) for Playwright installation

> **Note**: Verify your .NET version with `dotnet --version`. You need .NET 8.0 or later.

### Setup
1. Clone/download the project
2. Navigate to project directory
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. Build the project:
   ```bash
   dotnet build
   ```
5. Install Playwright browsers:
   ```bash
   pwsh bin/Debug/net8.0/playwright.ps1 install
   ```
   Or on Linux/macOS:
   ```bash
   ./bin/Debug/net8.0/playwright.sh install
   ```

### Run All Tests
```bash
dotnet test
```

### 📊 Quick Test Reports
```bash
# Generate basic test report
dotnet test --logger "trx;LogFileName=TestResults.trx"

# Generate detailed HTML report (requires ReportGenerator)
dotnet tool install -g dotnet-reportgenerator-globaltool
dotnet test --logger "trx;LogFileName=TestResults.trx"
reportgenerator -reports:"TestResults.trx" -targetdir:"TestReports" -reporttypes:Html

# Open report: start TestReports/index.html (Windows) or open TestReports/index.html (macOS)
```

> **📋 For comprehensive reporting options**, see the [Test Execution Options & Reports](#-test-execution-options--reports) section below.

## 🧪 Test Areas Overview

> **📖 For detailed test documentation**, see [TEST-DOCUMENTATION.md](./TEST-DOCUMENTATION.md) which contains comprehensive information about each individual test, what it does, and how to run it.

### 1. **Accessibility Tests** (`AccessibilityTests/`)
Tests for WCAG 2.1 AA compliance and accessibility standards.

#### Test Classes:
- **`KeyboardNavigationTests`** - Tab navigation, focus indicators, skip links, escape key functionality
- **`ScreenReaderTests`** - ARIA labels, semantic structure, live regions, heading hierarchy  
- **`ColorContrastTests`** - Color contrast ratios, focus visibility, error message contrast
- **`SemanticHtmlTests`** - HTML structure, headings, form labels, table headers, button semantics

#### Run Accessibility Tests:
```bash
# All accessibility tests
dotnet test --filter "TestCategory=Accessibility"

# Specific accessibility test class
dotnet test --filter "ClassName~KeyboardNavigationTests"

# Individual test example
dotnet test --filter "Test_Tab_Navigation"
```

### 2. **Mobile Tests** (`MobileTests/`)
Tests for mobile responsiveness and touch interactions.

#### Test Classes:
- **`MobileNavigationTests`** - Mobile menu, county filter, touch interactions, scrolling behavior
- **`MobileLayoutTests`** - Responsive design, font sizes, button touch targets, image scaling
- **`MobileViewportTests`** - Multiple device testing, orientation support, performance

#### Run Mobile Tests:
```bash
# All mobile tests
dotnet test --filter "TestCategory=Mobile"

# Specific mobile test class
dotnet test --filter "ClassName~MobileLayoutTests"

# Test specific viewport example
dotnet test --filter "Test_Mobile_Layout_Responsive and DisplayName~iPhone"
```

### 3. **County Tests** (`CountyTests/`)
Tests for all 67 Pennsylvania counties functionality.

#### Test Classes:
- **`CountyFilterTests`** - County search, selection, map interactions, filter reset
- **`CountyDataDisplayTests`** - Individual county data validation, consistency checks, mobile optimization

#### Run County Tests:
```bash
# All county tests
dotnet test --filter "TestCategory=County"

# Test specific county (example: Philadelphia)
dotnet test --filter "Test_Individual_County_Displays_Properly and DisplayName~Philadelphia"

# County filter functionality
dotnet test --filter "Test_County_Search_Functionality"
```

### 4. **Navigation Tests** (`NavigationTests/`)
Tests for website navigation and election data display.

#### Test Classes:
- **`MainNavigationTests`** - Primary navigation, breadcrumbs, page loading, responsive navigation
- **`ElectionDisplayTests`** - Election information, candidate data, progress bars, result messaging

#### Run Navigation Tests:
```bash
# All navigation tests
dotnet test --filter "TestCategory=Navigation"

# Election display tests
dotnet test --filter "ClassName~ElectionDisplayTests"

# Main navigation example
dotnet test --filter "Test_Primary_Navigation_Menu"
```

> **💡 Pro Tip**: For complete details on what each individual test does and specific filter commands, see the comprehensive [TEST-DOCUMENTATION.md](./TEST-DOCUMENTATION.md) file.

## 🔧 Configuration Parameters

All test parameters are configurable via `appsettings.json`:

### Browser Settings
```json
{
  "TestSettings": {
    "BrowserSettings": {
      "Headless": true,           // Run browser in headless mode
      "Browser": "chromium",      // Default browser (chromium/firefox/webkit)
      "MobileBrowser": "chromium", // Browser for mobile tests
      "DesktopBrowser": "chromium", // Browser for desktop tests
      "SlowMo": 0,               // Slow down operations (ms)
      "Timeout": 30000           // Default timeout (ms)
    }
  }
}
```

### Mobile Viewports
Pre-configured mobile device viewports:
```json
{
  "MobileViewports": [
    {
      "Name": "iPhone 13",
      "Width": 390,
      "Height": 844,
      "DeviceScaleFactor": 3,
      "IsMobile": true,
      "HasTouch": true,
      "UserAgent": "Mozilla/5.0 (iPhone; CPU iPhone OS 15_0 like Mac OS X)..."
    },
    {
      "Name": "Samsung Galaxy S21",
      "Width": 360,
      "Height": 800,
      "DeviceScaleFactor": 3,
      "IsMobile": true,
      "HasTouch": true,
      "UserAgent": "Mozilla/5.0 (Linux; Android 11; SM-G991B)..."
    },
    {
      "Name": "iPad",
      "Width": 768,
      "Height": 1024,
      "DeviceScaleFactor": 2,
      "IsMobile": true,
      "HasTouch": true,
      "UserAgent": "Mozilla/5.0 (iPad; CPU OS 15_0 like Mac OS X)..."
    }
  ]
}
```

### Desktop Viewports
```json
{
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
  ]
}
```

### Pennsylvania Counties
All 67 PA counties are configured for testing:
```json
{
  "Counties": [
    "Adams", "Allegheny", "Armstrong", "Beaver", "Bedford", "Berks",
    "Blair", "Bradford", "Bucks", "Butler", "Cambria", "Cameron",
    // ... (complete list of all 67 counties)
  ]
}
```

## 📚 Documentation

### Quick Reference
- **[README.md](./README.md)** - This file: Setup, overview, and quick start guide
- **[TEST-DOCUMENTATION.md](./TEST-DOCUMENTATION.md)** - 📖 **Detailed test documentation**: Complete list of all tests, what each test does, and individual filter commands

### What's in the Test Documentation
The [TEST-DOCUMENTATION.md](./TEST-DOCUMENTATION.md) file contains:
- **Purpose of each test** - What functionality each test validates
- **Individual test filters** - Exact commands to run specific tests
- **Viewport-specific testing** - How to test on specific devices
- **County-specific testing** - How to test individual PA counties
- **Advanced filtering examples** - Complex filter combinations
- **Performance expectations** - How long tests take to run

## 🎯 Running Specific Test Scenarios

### Test Individual Counties
```bash
# Test Adams County specifically
dotnet test --filter "DisplayName~Adams"

# Test Allegheny County data
dotnet test --filter "Test_County_Data_Display and DisplayName~Allegheny"
```

### Test Specific Viewports
```bash
# Test iPhone 13 viewport
dotnet test --filter "DisplayName~iPhone"

# Test desktop 1920x1080
dotnet test --filter "DisplayName~Desktop"
```

### Test Accessibility Features
```bash
# Test keyboard navigation
dotnet test --filter "Test_Tab_Navigation"

# Test color contrast
dotnet test --filter "Test_Color_Contrast"

# Test screen reader support
dotnet test --filter "Test_ARIA_Labels"
```

### Test Performance
```bash
# Test mobile performance
dotnet test --filter "Test_Mobile_Performance"

# Test page load times
dotnet test --filter "Test_Page_Load"
```

## 📊 Test Execution Options

### Verbose Output
```bash
dotnet test --logger "console;verbosity=detailed"
```

## 📊 Test Execution Options & Reports

### Verbose Output
```bash
# Detailed console output
dotnet test --logger "console;verbosity=detailed"

# Minimal output
dotnet test --logger "console;verbosity=minimal"

# Normal output (default)
dotnet test --logger "console;verbosity=normal"
```

### 📋 Generate Test Reports

#### TRX Reports (Visual Studio Test Results)
```bash
# Generate TRX report for all tests
dotnet test --logger "trx;LogFileName=TestResults.trx"

# Generate TRX report for specific category
dotnet test --filter "TestCategory=Accessibility" --logger "trx;LogFileName=AccessibilityTests.trx"

# Generate TRX report with custom path
dotnet test --logger "trx;LogFileName=reports/TestResults_$(date +%Y%m%d_%H%M%S).trx"
```

#### HTML Reports
```bash
# Install ReportGenerator tool (one-time setup)
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate HTML report from TRX
dotnet test --logger "trx;LogFileName=TestResults.trx"
reportgenerator -reports:"TestResults.trx" -targetdir:"TestReports" -reporttypes:Html

# Open the HTML report
# Windows: start TestReports/index.html
# macOS: open TestReports/index.html
# Linux: xdg-open TestReports/index.html
```

#### JSON Reports
```bash
# Generate JSON format report
dotnet test --logger "json;LogFileName=TestResults.json"
```

#### JUnit XML Reports (for CI/CD)
```bash
# Install JUnitTestLogger (one-time setup)
dotnet add package JUnitTestLogger

# Generate JUnit XML report
dotnet test --logger "junit;LogFileName=TestResults.xml"
```

#### Combined Reports
```bash
# Generate multiple report formats at once
dotnet test --logger "trx;LogFileName=TestResults.trx" --logger "json;LogFileName=TestResults.json" --logger "console;verbosity=detailed"
```

### 📈 Test Coverage Reports

#### Generate Code Coverage
```bash
# Generate coverage data
dotnet test --collect:"XPlat Code Coverage"

# Generate coverage with specific output
dotnet test --collect:"XPlat Code Coverage" --results-directory:"coverage"
```

#### Coverage HTML Reports
```bash
# Generate coverage and convert to HTML
dotnet test --collect:"XPlat Code Coverage" --results-directory:"coverage"
reportgenerator -reports:"coverage/**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

# Open coverage report
# Windows: start coverage-report/index.html
```

### 📊 Category-Specific Reports

#### Accessibility Report
```bash
# Generate detailed accessibility test report
dotnet test --filter "TestCategory=Accessibility" \
  --logger "trx;LogFileName=reports/AccessibilityReport.trx" \
  --logger "console;verbosity=detailed" \
  --results-directory:"reports/accessibility"
```

#### Mobile Testing Report
```bash
# Generate mobile responsiveness report
dotnet test --filter "TestCategory=Mobile" \
  --logger "trx;LogFileName=reports/MobileReport.trx" \
  --logger "json;LogFileName=reports/MobileReport.json"
```

#### County Testing Report
```bash
# Generate county-specific functionality report
dotnet test --filter "TestCategory=County" \
  --logger "trx;LogFileName=reports/CountyReport.trx" \
  --results-directory:"reports/county"
```

### 🔧 Advanced Reporting Options

#### Custom Report Directory Structure
```bash
# Create organized report structure
mkdir -p reports/{accessibility,mobile,county,navigation}

# Run tests with organized reports
dotnet test --filter "TestCategory=Accessibility" --logger "trx;LogFileName=reports/accessibility/results.trx"
dotnet test --filter "TestCategory=Mobile" --logger "trx;LogFileName=reports/mobile/results.trx"
dotnet test --filter "TestCategory=County" --logger "trx;LogFileName=reports/county/results.trx"
dotnet test --filter "TestCategory=Navigation" --logger "trx;LogFileName=reports/navigation/results.trx"
```

#### Timestamped Reports
```bash
# PowerShell (Windows)
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
dotnet test --logger "trx;LogFileName=TestResults_$timestamp.trx"

# Bash (Linux/macOS)
timestamp=$(date +%Y%m%d_%H%M%S)
dotnet test --logger "trx;LogFileName=TestResults_$timestamp.trx"
```

#### CI/CD Pipeline Reports
```bash
# Generate reports suitable for CI/CD systems
dotnet test \
  --logger "trx;LogFileName=results.trx" \
  --logger "junit;LogFileName=results.xml" \
  --collect:"XPlat Code Coverage" \
  --results-directory:"test-results"
```

### 📱 Viewport-Specific Reports

#### Mobile Device Reports
```bash
# Generate reports for specific mobile devices
dotnet test --filter "DisplayName~iPhone" --logger "trx;LogFileName=iPhone_Report.trx"
dotnet test --filter "DisplayName~Samsung" --logger "trx;LogFileName=Samsung_Report.trx"
dotnet test --filter "DisplayName~iPad" --logger "trx;LogFileName=iPad_Report.trx"
```

#### Desktop Reports
```bash
# Generate desktop viewport reports
dotnet test --filter "DisplayName~Desktop" --logger "trx;LogFileName=Desktop_Report.trx"
```

### 🏛️ County-Specific Reports

#### Major Counties Report
```bash
# Generate reports for major PA counties
dotnet test --filter "DisplayName~Philadelphia" --logger "trx;LogFileName=Philadelphia_Report.trx"
dotnet test --filter "DisplayName~Allegheny" --logger "trx;LogFileName=Allegheny_Report.trx"
dotnet test --filter "DisplayName~Montgomery" --logger "trx;LogFileName=Montgomery_Report.trx"
```

### 📺 Viewing Reports

#### TRX Reports
- **Visual Studio**: File → Open → Open File → Select `.trx` file
- **VS Code**: Install "Test Results Viewer" extension
- **Command Line**: Use `reportgenerator` to convert to HTML

#### HTML Reports
```bash
# Open HTML reports in default browser
# Windows
start TestReports/index.html

# macOS  
open TestReports/index.html

# Linux
xdg-open TestReports/index.html
```

#### Report Content Includes
- ✅ **Test Results**: Pass/Fail status for each test
- ⏱️ **Execution Time**: Duration for individual tests and categories
- 🖼️ **Screenshots**: Automatic screenshots on test failures
- 📊 **Summary Statistics**: Total tests, pass rate, failure rate
- 🏷️ **Test Categories**: Organized by Accessibility, Mobile, County, Navigation
- 📱 **Viewport Details**: Results broken down by device/screen size
- 🏛️ **County Coverage**: Results for all 67 PA counties
- 📋 **Detailed Logs**: Console output and error messages
- 📈 **Trends**: When running reports over time

### 🔄 Automated Reporting (PowerShell Script Example)

Create `generate-reports.ps1`:
```powershell
# Create report directories
New-Item -ItemType Directory -Force -Path "reports/accessibility"
New-Item -ItemType Directory -Force -Path "reports/mobile" 
New-Item -ItemType Directory -Force -Path "reports/county"
New-Item -ItemType Directory -Force -Path "reports/navigation"

$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"

# Run tests and generate reports
Write-Host "Running Accessibility Tests..." -ForegroundColor Green
dotnet test --filter "TestCategory=Accessibility" --logger "trx;LogFileName=reports/accessibility/results_$timestamp.trx"

Write-Host "Running Mobile Tests..." -ForegroundColor Green  
dotnet test --filter "TestCategory=Mobile" --logger "trx;LogFileName=reports/mobile/results_$timestamp.trx"

Write-Host "Running County Tests..." -ForegroundColor Green
dotnet test --filter "TestCategory=County" --logger "trx;LogFileName=reports/county/results_$timestamp.trx"

Write-Host "Running Navigation Tests..." -ForegroundColor Green
dotnet test --filter "TestCategory=Navigation" --logger "trx;LogFileName=reports/navigation/results_$timestamp.trx"

Write-Host "All reports generated in /reports directory" -ForegroundColor Yellow
```

Run with: `powershell .\generate-reports.ps1`

### Run Tests in Parallel
```bash
dotnet test --parallel
```

### Run Tests with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Debug Mode (Non-Headless)
Modify `appsettings.json`:
```json
{
  "BrowserSettings": {
    "Headless": false,
    "SlowMo": 1000
  }
}
```

## 🔍 Test Categories

Tests are organized by categories for easy filtering using NUnit's `[Category]` attribute:

| Category | Description | Test Count |
|----------|-------------|------------|
| `Accessibility` | WCAG compliance, keyboard nav, screen readers | ~88 tests |
| `Mobile` | Mobile responsiveness, touch interactions | ~60 tests |
| `County` | Pennsylvania county-specific functionality | ~80 tests |
| `Navigation` | Website navigation, election data display | ~25 tests |

### Run by Category
```bash
# Run all accessibility tests
dotnet test --filter "TestCategory=Accessibility"

# Run all mobile tests  
dotnet test --filter "TestCategory=Mobile"

# Run all county-specific tests
dotnet test --filter "TestCategory=County"

# Run all navigation tests
dotnet test --filter "TestCategory=Navigation"
```

> **📖 For individual test details**: See [TEST-DOCUMENTATION.md](./TEST-DOCUMENTATION.md) for the complete list of all tests with their specific purposes and filter commands.

> **Note**: Test counts are approximate and may vary based on the number of viewports and counties configured.

## 🛠 Customization

### Adding New Viewports
Add to `appsettings.json`:
```json
{
  "MobileViewports": [
    {
      "Name": "Custom Device",
      "Width": 414,
      "Height": 896,
      "DeviceScaleFactor": 2,
      "IsMobile": true,
      "HasTouch": true,
      "UserAgent": "Your custom user agent"
    }
  ]
}
```

### Changing Target URL
```json
{
  "TestSettings": {
    "BaseUrl": "https://your-test-environment.example.com/"
  }
}
```

### Browser Configuration
```json
{
  "BrowserSettings": {
    "Browser": "firefox",      // Switch to Firefox
    "Headless": false,         // Show browser window
    "SlowMo": 2000,           // Slow down for debugging
    "Timeout": 60000          // Increase timeout
  }
}
```

## 📈 Expected Test Results

### Successful Test Execution
- **Build**: Should complete without errors
- **Test Execution**: ~250+ total tests across all categories and viewports
- **Performance**: Tests complete in 10-20 minutes depending on network and system performance
- **Coverage**: Tests verify mobile responsiveness, accessibility, and functionality across all PA counties

### Common Test Scenarios
1. **Page Load**: Verifies PA election website loads successfully
2. **Mobile Navigation**: Confirms touch interactions work on mobile devices
3. **County Selection**: Validates all 67 PA counties are selectable
4. **Accessibility**: Ensures WCAG 2.1 AA compliance
5. **Data Display**: Verifies election results display correctly

## 🐛 Troubleshooting

### Common Issues

#### Playwright Browsers Not Installed
```bash
Error: Browser not found or Playwright executable not found
Solution: 
# After building the project, run:
pwsh bin/Debug/net8.0/playwright.ps1 install

# On Linux/macOS:
./bin/Debug/net8.0/playwright.sh install

# Alternative if above fails:
npx playwright install chromium
```

#### Network Timeouts
```bash
Increase timeout in appsettings.json:
"Timeout": 60000
```

#### Headless Browser Issues
```bash
Set "Headless": false for debugging
```

### Debug Mode
For debugging failed tests:
1. Set `"Headless": false` in appsettings.json
2. Add `"SlowMo": 2000` to slow down execution
3. Use `TestContext.WriteLine()` for additional logging

## 📋 Test Documentation

Each test class includes:
- **Purpose**: What functionality is being tested
- **Scope**: Which viewports/devices are covered
- **Assertions**: What conditions must be met for success
- **Logging**: Detailed output via TestContext.WriteLine

### Example Test Output
```
Test: Test_Mobile_Layout_Responsive(iPhone 13)
Found 15 interactive elements on iPhone 13
Button 1 on iPhone 13: 44x48px (meets minimum touch target)
Mobile iPhone 13: main=1, nav=2
Result: PASSED
```

This comprehensive test suite ensures the Pennsylvania Election Returns website meets modern web standards for accessibility, mobile responsiveness, and functionality across all Pennsylvania counties.