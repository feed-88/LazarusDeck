using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using TabPanel;
using Xunit;

namespace TabPanel.Tests;

public class LanNetworkTests
{
    [Theory]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "192.168.1.20", true)]
    [InlineData(NetworkInterfaceType.Wireless80211, OperationalStatus.Up, "192.168.1.20", true)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "10.8.0.2", true)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "172.16.0.2", true)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "172.31.255.254", true)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "172.32.0.1", false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "8.8.8.8", false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "169.254.1.2", false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "127.0.0.1", false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "::1", false)]
    [InlineData(NetworkInterfaceType.Tunnel, OperationalStatus.Up, "10.8.0.2", false)]
    [InlineData(NetworkInterfaceType.Ethernet, OperationalStatus.Down, "192.168.1.20", false)]
    public void AddressSelection_UsesActiveEthernetOrWifiWithPrivateIpv4(
        NetworkInterfaceType type, OperationalStatus status, string ip, bool expected)
    {
        bool actual = LanNetwork.IsEligibleAddress(type, status, IPAddress.Parse(ip));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void HttpBindings_AlwaysIncludeLoopback()
    {
        Assert.Contains(IPAddress.Loopback, LanNetwork.GetHttpBindAddresses());
    }
}
