using System.Net;
namespace TabPanel;

/// <summary>Origin and media-type checks for state-changing HTTP requests.</summary>
internal static class HttpRequestSecurity
{
    internal static bool IsAllowedPost(string path, Dictionary<string, string> headers, int port)
    {
        if (!headers.TryGetValue("Host", out var hostHeader) ||
            !TryGetHost(hostHeader, port, out var host)) return false;

        if (!headers.TryGetValue("Content-Type", out var contentType) ||
            !contentType.Split(';', 2)[0].Trim().Equals("application/json", StringComparison.OrdinalIgnoreCase))
            return false;

        bool hasOrigin = headers.TryGetValue("Origin", out var origin);
        bool hasReferer = headers.TryGetValue("Referer", out var referer);

        // PIN rotation is browser-admin functionality: require an explicit same-origin
        // Origin and a loopback Host. A remote website cannot use localhost as proof.
        if (path == "/api/pin/reset")
        {
            if (!IsLoopbackHost(host) || !hasOrigin || !MatchesOrigin(origin!, host, port))
                return false;
            return true;
        }

        if (hasOrigin) return MatchesOrigin(origin!, host, port);
        if (hasReferer) return MatchesReferer(referer!, host, port);

        // The native Android pairing client uses HttpURLConnection and sends no
        // Origin/Referer. It is the only unauthenticated exception; the PIN remains
        // mandatory and rate-limited in Remote.Pair.
        return path == "/api/pair";
    }

    static bool TryGetHost(string value, int port, out string host)
    {
        host = "";
        if (string.IsNullOrWhiteSpace(value) || value.Contains(',') ||
            !Uri.TryCreate("http://" + value, UriKind.Absolute, out var uri) ||
            uri.UserInfo.Length != 0 || uri.AbsolutePath != "/" ||
            uri.Query.Length != 0 || uri.Fragment.Length != 0 || uri.Port != port)
            return false;
        host = uri.Host.Trim('[', ']');
        // The listener is a local service. Accept loopback names and literal IP
        // addresses (including LAN addresses used by Android), never arbitrary DNS
        // hostnames: otherwise an attacker-controlled hostname could be same-origin
        // with its own Origin while resolving to the local machine (DNS rebinding).
        return host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
            IPAddress.TryParse(host, out _);
    }

    static bool MatchesOrigin(string value, string host, int port)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttp || uri.UserInfo.Length != 0 ||
            uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            return false;
        return uri.Port == port && uri.Host.Trim('[', ']').Equals(host, StringComparison.OrdinalIgnoreCase);
    }

    static bool MatchesReferer(string value, string host, int port)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttp || uri.UserInfo.Length != 0)
            return false;
        return uri.Port == port && uri.Host.Trim('[', ']').Equals(host, StringComparison.OrdinalIgnoreCase);
    }

    static bool IsLoopbackHost(string host)
    {
        if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return true;
        return IPAddress.TryParse(host, out var address) && IPAddress.IsLoopback(address);
    }
}
