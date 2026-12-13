using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace TabPanel;

/// <summary>
/// Selects IPv4 interfaces intended for a trusted private LAN.
/// The selector deliberately rejects common VPN and virtual adapter names.
/// </summary>
internal static class LanNetwork
{
    static readonly string[] ExcludedAdapterMarkers =
    [
        "vpn", "virtual", "tunnel", "tap-", "tap ", "wintun", "wireguard",
        "openvpn", "tailscale", "zerotier", "hamachi", "hyper-v", "vmware",
        "virtualbox", "docker", "wsl", "loopback", "teredo", "isatap"
    ];

    internal static IReadOnlyList<IPAddress> GetLanAddresses()
    {
        var result = new List<IPAddress>();
        try
        {
            foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (adapter.NetworkInterfaceType is not (NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211))
                    continue;

                var properties = adapter.GetIPProperties();
                bool hasGateway = properties.GatewayAddresses.Any(g =>
                    g.Address.AddressFamily == AddressFamily.InterNetwork &&
                    !g.Address.Equals(IPAddress.Any));

                foreach (var unicast in properties.UnicastAddresses)
                {
                    if (IsEligibleAdapter(adapter.NetworkInterfaceType, adapter.OperationalStatus,
                            adapter.Name, adapter.Description, unicast.Address, hasGateway))
                        result.Add(unicast.Address);
                }
            }
        }
        catch (NetworkInformationException) { }

        return result.Distinct().OrderBy(a => a.ToString(), StringComparer.Ordinal).ToArray();
    }

    internal static IReadOnlyList<IPAddress> GetHttpBindAddresses() =>
        new[] { IPAddress.Loopback }.Concat(GetLanAddresses()).Distinct().ToArray();

    internal static bool IsEligibleAdapter(NetworkInterfaceType type, OperationalStatus status,
        string name, string description, IPAddress address, bool hasGateway)
    {
        if (type is not (NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211) ||
            status != OperationalStatus.Up || !hasGateway ||
            address.AddressFamily != AddressFamily.InterNetwork)
            return false;

        string identity = (name + " " + description).ToLowerInvariant();
        if (ExcludedAdapterMarkers.Any(marker => identity.Contains(marker, StringComparison.Ordinal)))
            return false;

        byte[] bytes = address.GetAddressBytes();
        bool privateAddress =
            bytes[0] == 10 ||
            (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
            (bytes[0] == 192 && bytes[1] == 168);

        return privateAddress && !IPAddress.IsLoopback(address);
    }
}
