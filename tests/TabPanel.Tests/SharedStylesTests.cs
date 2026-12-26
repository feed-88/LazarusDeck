using System.Text;
using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public class SharedStylesTests
{
    static readonly string[] Pages = { "panel.html", "control.html", "games.html", "settings.html", "info.html" };

    static string ReadResource(string name)
    {
        using var s = typeof(HttpServer).Assembly.GetManifestResourceStream(name)
                      ?? throw new FileNotFoundException(name);
        using var r = new StreamReader(s, Encoding.UTF8);
        return r.ReadToEnd();
    }

    [Fact]
    public void BuildPage_ReplacesAllPlaceholders()
    {
        const string template = "<head><!-- TP_SHARED_STYLES --><!-- TP_DASHBOARD_STYLES --></head><body><!-- SIDEBAR -->x</body>";
        string html = Encoding.UTF8.GetString(HttpServer.BuildPage(template, "<nav>S</nav>", "body{color:red}", ".dashboard{color:blue}"));

        Assert.Contains("<style id=\"tp-shared-styles\">body{color:red}</style>", html);
        Assert.Contains("<style id=\"tp-dashboard-styles\">.dashboard{color:blue}</style>", html);
        Assert.Contains("<nav>S</nav>", html);
        Assert.DoesNotContain("<!-- TP_SHARED_STYLES -->", html);
        Assert.DoesNotContain("<!-- TP_DASHBOARD_STYLES -->", html);
        Assert.DoesNotContain("<!-- SIDEBAR -->", html);
    }

    [Theory]
    [InlineData("panel.html")]
    [InlineData("control.html")]
    [InlineData("games.html")]
    [InlineData("settings.html")]
    [InlineData("info.html")]
    public void EveryPage_DeclaresSharedStylesPlaceholderOnce(string page)
    {
        string html = ReadResource(page);
        Assert.Equal(1, CountOccurrences(html, "<!-- TP_SHARED_STYLES -->"));
    }

    [Fact]
    public void DashboardStylesPlaceholder_IsDeclaredOnlyOnDashboardPage()
    {
        Assert.Equal(1, CountOccurrences(ReadResource("panel.html"), "<!-- TP_DASHBOARD_STYLES -->"));
        foreach (string page in Pages.Where(page => page != "panel.html"))
            Assert.Equal(0, CountOccurrences(ReadResource(page), "<!-- TP_DASHBOARD_STYLES -->"));
    }

    [Fact]
    public void DashboardAndSettings_UseTheSharedPageStructure()
    {
        string dashboard = ReadResource("panel.html");
        string settings = ReadResource("settings.html");
        Assert.DoesNotContain("gap:", settings);

        Assert.Contains("tp-page-shell", dashboard);
        Assert.Contains("tp-page-header", dashboard);
        Assert.Contains("tp-page-actions", dashboard);
        Assert.DoesNotContain("tp-page-intro", dashboard);
        Assert.Contains("tp-page-card", dashboard);
        Assert.Contains("id=\"tp-connection\"", dashboard);
        Assert.DoesNotContain("$('title').textContent", dashboard);
        Assert.Contains("function setConnection(online,host)", dashboard);
        Assert.DoesNotContain("id=\"clock\"", dashboard);
        Assert.Contains("id=\"bReset\"", dashboard);
        Assert.Contains("id=\"sum\"", dashboard);
        Assert.Contains("id=\"detail\"", dashboard);
        Assert.Contains("tp-page-shell", settings);
        Assert.Contains("tp-page-header", settings);
        Assert.DoesNotContain("tp-page-intro", settings);
        Assert.Contains("tp-page-card", settings);
        Assert.Contains("id=\"dark\"", settings);
        Assert.Contains("id=\"light\"", settings);
        Assert.Contains("id=\"card-options\"", settings);
        Assert.Contains("data-card=\"dsk\"", settings);
        Assert.DoesNotContain("PERSONALIZZAZIONE", settings);
    }

    [Fact]
    public void EverySection_ShowsPcConnectionAndDeviceInTheHeader()
    {
        foreach (string page in Pages)
        {
            string html = ReadResource(page);
            Assert.Contains("id=\"tp-connection\"", html);
            Assert.Contains("id=\"tp-device\"", html);
            Assert.Contains("/api/stats", html);
        }
    }

    [Fact]
    public void DashboardStyles_AreSeparatedFromTheSharedStylesheet()
    {
        string shared = ReadResource("shared.css");
        string dashboard = ReadResource("dashboard.css");
        string panel = ReadResource("panel.html");
        Assert.DoesNotContain(".tp-dashboard-summary", shared);
        Assert.Contains(".tp-dashboard-summary", dashboard);
        Assert.Equal(1, CountOccurrences(panel, "<!-- TP_DASHBOARD_STYLES -->"));
    }

    [Fact]
    public void MainPages_UseTheSharedBannerInspiredBackground()
    {
        string shared = ReadResource("shared.css");
        Assert.Contains("linear-gradient(105deg,#113053 0%,#0c192b 58%,#0a1321 100%)", shared);
        Assert.Contains("linear-gradient(110deg,#d9eaff 0%,#eaf2fb 55%,#f6f9fd 100%)", shared);

        foreach (string page in new[] { "panel.html", "games.html", "settings.html", "info.html" })
        {
            string html = ReadResource(page);
            Assert.Contains("<!-- TP_SHARED_STYLES -->", html);
            Assert.DoesNotContain("Shared ambient background", html);
        }
    }

    [Fact]
    public void EmbeddedWebAssets_AvoidCssUnsupportedByAndroid44WebView()
    {
        // Android 4.4 (API 19) is the documented minimum and ships a Chromium 30 WebView,
        // which ignores these properties. Use top/right/bottom/left and max-width/max-height instead.
        string[] forbidden = { "inset:", "object-fit" };
        foreach (string asset in Pages.Append("shared.css").Append("dashboard.css"))
        {
            string content = ReadResource(asset);
            foreach (string token in forbidden)
                Assert.False(content.Contains(token, StringComparison.Ordinal),
                    $"{asset} uses '{token}', not supported by Android 4.4 WebView");
        }
    }

    static int CountOccurrences(string text, string value)
    {
        int count = 0, index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0) { count++; index += value.Length; }
        return count;
    }
}
