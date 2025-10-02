namespace TestPlaywrightENRSite.Configuration;

public class TestSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public BrowserSettings BrowserSettings { get; set; } = new();
    public List<ViewportSettings> MobileViewports { get; set; } = new();
    public List<ViewportSettings> DesktopViewports { get; set; } = new();
    public List<string> Counties { get; set; } = new();
}

public class BrowserSettings
{
    public bool Headless { get; set; }
    public string Browser { get; set; } = "chromium";
    public string MobileBrowser { get; set; } = "chromium";
    public string DesktopBrowser { get; set; } = "chromium";
    public int SlowMo { get; set; }
    public int Timeout { get; set; }
}

public class ViewportSettings
{
    public string Name { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
    public float DeviceScaleFactor { get; set; }
    public bool IsMobile { get; set; }
    public bool HasTouch { get; set; }
    public string UserAgent { get; set; } = string.Empty;
}