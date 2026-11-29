using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace AndyBox.Host;

public static class LanAddress
{
    public static string? Find() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up
                        && n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
            .Select(n => (Nic: n, Props: n.GetIPProperties()))
            .SelectMany(x => x.Props.UnicastAddresses
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork && !a.Address.ToString().StartsWith("169.254."))
                .Select(a => (x.Nic, x.Props, a.Address)))
            .OrderByDescending(x => x.Props.GatewayAddresses.Any(g => !g.Address.Equals(System.Net.IPAddress.Any)))
            .ThenByDescending(x => x.Nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
            .Select(x => x.Address.ToString())
            .FirstOrDefault();
}
