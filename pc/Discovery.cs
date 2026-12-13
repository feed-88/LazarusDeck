using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace TabPanel;

/// <summary>Answers the tablet's UDP broadcast discovery on eligible private LAN interfaces.</summary>
static class Discovery
{
    public const int Port = 8766;

    public static void Start(int httpPort)
    {
        var reply = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(
            new { app = "tabpanel", name = Environment.MachineName, port = httpPort }));

        foreach (var address in LanNetwork.GetLanAddresses())
        {
            try
            {
                var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, true);
                socket.Bind(new IPEndPoint(address, Port));
                new Thread(() => ReceiveLoop(socket, reply))
                    { IsBackground = true, Name = "TabPanel UDP discovery" }.Start();
            }
            catch (SocketException) { }
        }
    }

    static void ReceiveLoop(Socket socket, byte[] reply)
    {
        var buffer = new byte[256];
        while (true)
        {
            try
            {
                EndPoint from = new IPEndPoint(IPAddress.Any, 0);
                int count = socket.ReceiveFrom(buffer, ref from);
                if (Encoding.UTF8.GetString(buffer, 0, count).Trim() == "TABPANEL?")
                    socket.SendTo(reply, from);
            }
            catch { Thread.Sleep(1000); }
        }
    }
}
