using System.Text;
using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public class HttpRoutesTests
{
    const int Port = 8765;

    static HttpRoutes CreateRoutes() => new(Port, new Stats(), new Dictionary<string, byte[]>());

    static string Invoke(HttpRoutes routes, string method, string path, string body = "",
        Dictionary<string, string>? headers = null, bool local = false)
    {
        using var output = new MemoryStream();
        bool close = false;
        bool keep = routes.Route(output, method, path, "", Encoding.UTF8.GetBytes(body),
            headers ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
            local, "127.0.0.1", ref close);
        Assert.True(keep);
        return Encoding.UTF8.GetString(output.ToArray());
    }

    static Dictionary<string, string> SameOriginHeaders() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["Host"] = $"localhost:{Port}",
        ["Origin"] = $"http://localhost:{Port}",
        ["Content-Type"] = "application/json"
    };

    [Theory]
    [InlineData("GET", "/api/games")]
    [InlineData("GET", "/api/cover")]
    [InlineData("POST", "/api/launch")]
    [InlineData("POST", "/api/input")]
    public void ProtectedEndpoints_Return401WithoutDeviceCredentials(string method, string path)
    {
        var headers = method == "POST" ? SameOriginHeaders() : new Dictionary<string, string>();
        string response = Invoke(CreateRoutes(), method, path, "{}", headers);
        Assert.StartsWith("HTTP/1.1 401 Unauthorized", response);
        Assert.Contains("\"error\":\"unauthorized\"", response);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("\"text\"")]
    public void Post_RejectsMalformedOrNonObjectJsonAndClosesConnection(string body)
    {
        var response = Invoke(CreateRoutes(), "POST", "/api/pair", body, SameOriginHeaders());
        Assert.StartsWith("HTTP/1.1 400 Bad Request", response);
        Assert.Contains("Connection: close", response);
    }

    [Fact]
    public void Pair_RejectsMissingDeviceIdAsBadRequestWithoutCreatingCredentials()
    {
        var response = Invoke(CreateRoutes(), "POST", "/api/pair", "{\"pin\":\"123456\"}", SameOriginHeaders());
        Assert.StartsWith("HTTP/1.1 400 Bad Request", response);
        Assert.Contains("\"error\":\"invalid-device\"", response);
    }

    [Fact]
    public void Post_RejectsCrossOriginBeforeParsingBody()
    {
        var headers = SameOriginHeaders();
        headers["Origin"] = "http://attacker.example";
        var response = Invoke(CreateRoutes(), "POST", "/api/pair", "{", headers);
        Assert.StartsWith("HTTP/1.1 403 Forbidden", response);
    }

    [Fact]
    public void UnknownPostRoute_Returns404ForValidJson()
    {
        var response = Invoke(CreateRoutes(), "POST", "/api/not-real", "{}", SameOriginHeaders());
        Assert.StartsWith("HTTP/1.1 404 Not Found", response);
    }
}
