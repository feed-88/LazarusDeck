using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace TabPanel;

/// <summary>
/// Selects active Ethernet/Wi-Fi interfaces that have an RFC 1918 private IPv4 address.
/// No adapter-name, VPN or default-gateway heuristics are applied.
/// </summary>
internal static class LanNetwork
{
    internal static IReadOnlyList<IPAddress> GetLanAddresses()
    {
        var result = new List<IPAddress>();
        NetworkInterface[] adapters;
        try { adapters = NetworkInterface.GetAllNetworkInterfaces(); }
        catch (NetworkInformationException) { return result; }

        foreach (var adapter in adapters)
        {
            if (adapter.NetworkInterfaceType is not (NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211) ||
                adapter.OperationalStatus != OperationalStatus.Up)
                continue;

            try
            {
                foreach (var unicast in adapter.GetIPProperties().UnicastAddresses)
                {
                    if (IsEligibleAddress(adapter.NetworkInterfaceType, adapter.OperationalStatus, unicast.Address))
                        result.Add(unicast.Address);
                }
            }
            catch (NetworkInformationException) { }
        }

        return result.Distinct().OrderBy(a => a.ToString(), StringComparer.Ordinal).ToArray();
    }

    internal static IReadOnlyList<IPAddress> GetHttpBindAddresses() =>
        new[] { IPAddress.Loopback }.Concat(GetLanAddresses()).Distinct().ToArray();

    internal static bool IsEligibleAddress(NetworkInterfaceType type, OperationalStatus status, IPAddress address)
    {
        if (type is not (NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211) ||
            status != OperationalStatus.Up ||
            address.AddressFamily != AddressFamily.InterNetwork ||
            IPAddress.IsLoopback(address))
            return false;

        byte[] bytes = address.GetAddressBytes();
        return bytes[0] == 10 ||
               (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
               (bytes[0] == 192 && bytes[1] == 168);
    }
}
