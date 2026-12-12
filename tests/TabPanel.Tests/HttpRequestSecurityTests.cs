using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public class HttpRequestSecurityTests
{
    const int Port = 8765;

    static Dictionary<string, string> Headers(string host = "localhost:8765",
        string? origin = null, string? contentType = "application/json", string? referer = null)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        headers["Host"] = host;
        if (origin != null) headers["Origin"] = origin;
        if (contentType != null) headers["Content-Type"] = contentType;
        if (referer != null) headers["Referer"] = referer;
        return headers;
    }

    [Fact]
    public void PinReset_AllowsSameOriginLoopbackBrowserRequest()
    {
        Assert.True(HttpRequestSecurity.IsAllowedPost("/api/pin/reset",
            Headers(origin: "http://localhost:8765"), Port));
    }

    [Theory]
    [InlineData("http://evil.example")]
    [InlineData("https://localhost:8765")]
    [InlineData("null")]
    public void PinReset_RejectsForeignOrOpaqueOrigin(string origin)
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/pin/reset",
            Headers(origin: origin), Port));
    }

    [Fact]
    public void PinReset_RejectsLanHostEvenWithMatchingOrigin()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/pin/reset",
            Headers("192.168.1.20:8765", "http://192.168.1.20:8765"), Port));
    }

    [Fact]
    public void PinReset_RequiresOriginRatherThanRefererAlone()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/pin/reset",
            Headers(referer: "http://localhost:8765/pin"), Port));
    }

    [Fact]
    public void PinReset_AllowsIpv6LoopbackOrigin()
    {
        Assert.True(HttpRequestSecurity.IsAllowedPost("/api/pin/reset",
            Headers("[::1]:8765", "http://[::1]:8765"), Port));
    }

    [Fact]
    public void WebViewMutation_AllowsSameOriginLanRequest()
    {
        Assert.True(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers("192.168.1.20:8765", "http://192.168.1.20:8765"), Port));
    }

    [Fact]
    public void WebViewMutation_AllowsSameOriginRefererFallback()
    {
        Assert.True(HttpRequestSecurity.IsAllowedPost("/api/launch",
            Headers("192.168.1.20:8765", referer: "http://192.168.1.20:8765/control"), Port));
    }

    [Fact]
    public void Pair_AllowsNativeAndroidClientWithoutBrowserOrigin()
    {
        Assert.True(HttpRequestSecurity.IsAllowedPost("/api/pair", Headers(), Port));
    }

    [Fact]
    public void OtherMutations_RejectMissingOriginAndReferer()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input", Headers(), Port));
    }

    [Fact]
    public void Pair_RejectsCrossOriginBrowserRequest()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/pair",
            Headers(origin: "http://evil.example"), Port));
    }

    [Theory]
    [InlineData("text/plain")]
    [InlineData("application/x-www-form-urlencoded")]
    [InlineData(null)]
    public void Mutations_RequireJsonContentType(string? contentType)
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/pair",
            Headers(contentType: contentType), Port));
    }

    [Fact]
    public void Mutations_RequireExpectedHostAndPort()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers("evil.example:8765", "http://evil.example:8765"), Port));
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers("evil.example:8765", "http://localhost:8765"), Port));
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers("localhost:9999", "http://localhost:9999"), Port));
    }
}
