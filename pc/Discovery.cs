using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace TabPanel;

/// <summary>Answers UDP discovery requests on eligible private LAN interfaces.</summary>
static class Discovery
{
    public const int Port = 8766;
    static readonly object Sync = new();
    static readonly List<Socket> Sockets = new();
    static byte[] _reply = [];

    public static void Start(int httpPort)
    {
        _reply = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(
            new { app = "tabpanel", name = Environment.MachineName, port = httpPort }));
        Rebind();
        NetworkChange.NetworkAddressChanged += (_, _) => Rebind();
    }

    static void Rebind()
    {
        var next = new List<Socket>();
        foreach (var address in LanNetwork.GetLanAddresses())
        {
            try
            {
                var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, true);
                socket.Bind(new IPEndPoint(address, Port));
                next.Add(socket);
            }
            catch (SocketException) { }
        }

        lock (Sync)
        {
            foreach (var previous in Sockets)
                try { previous.Dispose(); } catch { }
            Sockets.Clear();
            Sockets.AddRange(next);
        }

        foreach (var socket in next)
            new Thread(() => ReceiveLoop(socket))
                { IsBackground = true, Name = "TabPanel UDP discovery" }.Start();
    }

    static void ReceiveLoop(Socket socket)
    {
        var buffer = new byte[256];
        while (true)
        {
            try
            {
                EndPoint from = new IPEndPoint(IPAddress.Any, 0);
                int count = socket.ReceiveFrom(buffer, ref from);
                if (Encoding.UTF8.GetString(buffer, 0, count).Trim() == "TABPANEL?")
                    socket.SendTo(_reply, from);
            }
            catch (ObjectDisposedException) { return; }
            catch (SocketException)
            {
                if (!socket.IsBound) return;
                Thread.Sleep(250);
            }
            catch { Thread.Sleep(1000); }
        }
    }
}
