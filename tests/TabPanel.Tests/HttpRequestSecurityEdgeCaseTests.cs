using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public class HttpRequestSecurityEdgeCaseTests
{
    const int Port = 8765;

    static Dictionary<string, string> Headers(string? host = "localhost:8765",
        string? origin = null, string? contentType = "application/json", string? referer = null)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (host != null) headers["Host"] = host;
        if (origin != null) headers["Origin"] = origin;
        if (contentType != null) headers["Content-Type"] = contentType;
        if (referer != null) headers["Referer"] = referer;
        return headers;
    }

    [Theory]
    [InlineData("localhost:8765/path")]
    [InlineData("user@localhost:8765")]
    [InlineData("localhost:8765?x=1")]
    [InlineData("localhost:8765#fragment")]
    [InlineData("localhost:8765, evil:8765")]
    public void Post_RejectsAmbiguousOrDecoratedHost(string host)
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers(host, "http://localhost:8765"), Port));
    }

    [Fact]
    public void Post_RequiresHostHeader()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers(host: null, origin: "http://localhost:8765"), Port));
    }

    [Theory]
    [InlineData("https://localhost:8765")]
    [InlineData("ftp://localhost:8765")]
    [InlineData("http://user@localhost:8765")]
    [InlineData("http://localhost:8765/path")]
    [InlineData("http://localhost:8765?x=1")]
    [InlineData("http://localhost:8765#fragment")]
    public void Post_RejectsInvalidOriginForms(string origin)
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers(origin: origin), Port));
    }

    [Fact]
    public void Post_RejectsRefererWithDifferentPortOrHost()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers(referer: "http://localhost:9999/control"), Port));
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers(referer: "http://evil.example:8765/control"), Port));
    }

    [Theory]
    [InlineData("application/json; charset=utf-8")]
    [InlineData("APPLICATION/JSON")]
    public void Post_AcceptsJsonMediaTypeWithParametersAndCaseVariation(string contentType)
    {
        Assert.True(HttpRequestSecurity.IsAllowedPost("/api/input",
            Headers(origin: "http://localhost:8765", contentType: contentType), Port));
    }

    [Fact]
    public void PinReset_RejectsNonLoopbackHostEvenWhenOriginMatches()
    {
        Assert.False(HttpRequestSecurity.IsAllowedPost("/api/pin/reset",
            Headers("192.168.1.20:8765", "http://192.168.1.20:8765"), Port));
    }
}
