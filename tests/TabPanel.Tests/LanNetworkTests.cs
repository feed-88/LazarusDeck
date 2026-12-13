using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public class LanNetworkTests
{
    [Theory]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "Ethernet", "Intel Ethernet Controller", "192.168.1.20", true, true)]
    [InlineData(NetworkInterfaceType.Wireless80211, OperationalStatus.Up, "Wi-Fi", "Wireless Adapter", "10.0.0.5", true, true)]
    [InlineData(NetworkInterfaceType.Tunnel, OperationalStatus.Up, "VPN", "VPN Adapter", "10.8.0.2", true, false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Down, "Ethernet", "Intel Ethernet", "192.168.1.20", true, false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "WireGuard", "WireGuard Tunnel", "10.8.0.2", true, false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "Ethernet", "Intel Ethernet", "8.8.8.8", true, false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "Ethernet", "Intel Ethernet", "192.168.1.20", false, false)]
    public void AdapterSelection_UsesOnlyEligiblePrivateLanInterfaces(
        NetworkInterfaceType type, OperationalStatus status, string name, string description,
        string ip, bool gateway, bool expected)
    {
        bool actual = LanNetwork.IsEligibleAdapter(type, status, name, description,
            IPAddress.Parse(ip), gateway);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void HttpBindings_AlwaysIncludeLoopback()
    {
        Assert.Contains(IPAddress.Loopback, LanNetwork.GetHttpBindAddresses());
    }
}
