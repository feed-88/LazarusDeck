using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public class HttpRequestParsingEdgeCaseTests
{
    [Theory]
    [InlineData("GET /path\tname HTTP/1.1")]
    [InlineData("GET /path\nname HTTP/1.1")]
    [InlineData("GE(T / HTTP/1.1")]
    [InlineData("GET / HTTP/1.1 extra")]
    [InlineData("GET * HTTP/1.1")]
    public void RequestLine_RejectsWhitespaceControlsAndInvalidTargets(string line)
    {
        Assert.False(HttpRequestParsing.TryParseRequestLine(line, out _, out _, out _));
    }

    [Theory]
    [InlineData("X-Test: value\u0001")]
    [InlineData(": missing-name")]
    [InlineData("Bad Name: value")]
    public void Header_RejectsControlCharactersAndInvalidNames(string line)
    {
        Assert.False(HttpRequestParsing.TryParseHeader(line, new Dictionary<string, string>()));
    }

    [Fact]
    public void Header_CombinesRepeatedNonFramingHeadersCaseInsensitively()
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Assert.True(HttpRequestParsing.TryParseHeader("Accept: application/json", headers));
        Assert.True(HttpRequestParsing.TryParseHeader("accept: text/plain", headers));
        Assert.Equal("application/json, text/plain", headers["ACCEPT"]);
    }

    [Fact]
    public void Header_RejectsDuplicateTransferEncodingRegardlessOfCase()
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Assert.True(HttpRequestParsing.TryParseHeader("Transfer-Encoding: identity", headers));
        Assert.False(HttpRequestParsing.TryParseHeader("transfer-encoding: chunked", headers));
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("16384", 16384)]
    public void ContentLength_AllowsInclusiveBounds(string raw, int expected)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["Content-Length"] = raw };
        Assert.True(HttpRequestParsing.TryGetContentLength(headers, 16384, out var actual));
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("+1")]
    [InlineData(" 1")]
    [InlineData("2147483648")]
    [InlineData("")]
    public void ContentLength_RejectsNonCanonicalOrOverflowValues(string raw)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["Content-Length"] = raw };
        Assert.False(HttpRequestParsing.TryGetContentLength(headers, 16384, out _));
    }

    [Fact]
    public void DeviceIdOf_ReturnsNullWhenCookieIsAbsent()
    {
        Assert.Null(HttpRequestParsing.DeviceIdOf(new Dictionary<string, string>()));
    }

    [Fact]
    public void QueryValue_UsesFirstMatchingKeyAndDecodesPlusLiterally()
    {
        Assert.Equal("first+value", HttpRequestParsing.QueryValue("id=first%2Bvalue&id=second", "id"));
    }
}
