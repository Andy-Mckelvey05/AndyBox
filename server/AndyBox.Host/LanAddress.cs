using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

public static class LanAddress
{
    public static string? Find()
    {
        string? bestAddress = null;
        var bestScore = -1;

        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (!IsUsableInterface(nic))
            {
                continue;
            }

            var props = nic.GetIPProperties();
            var score = Score(nic, props);

            foreach (var unicast in props.UnicastAddresses)
            {
                if (!IsUsableAddress(unicast.Address))
                {
                    continue;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestAddress = unicast.Address.ToString();
                }
            }
        }

        return bestAddress;
    }

    private static bool IsUsableInterface(NetworkInterface nic)
    {
        if (
            nic.OperationalStatus != OperationalStatus.Up 
            || nic.NetworkInterfaceType == NetworkInterfaceType.Loopback 
            || nic.NetworkInterfaceType == NetworkInterfaceType.Tunnel
            )
        {
            return false;
        }

        return true;
    }

    private static bool IsUsableAddress(IPAddress address)
    {
        if (address.AddressFamily != AddressFamily.InterNetwork)
        {
            return false;
        }

        if (address.ToString().StartsWith("169.254."))
        {
            return false;
        }

        return true;
    }

    private static int Score(NetworkInterface nic, IPInterfaceProperties props)
    {
        var score = 0;

        if (HasGateway(props))
        {
            score += 2;
        }

        if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
        {
            score += 1;
        }

        return score;
    }

    private static bool HasGateway(IPInterfaceProperties props)
    {
        foreach (var gateway in props.GatewayAddresses)
        {
            if (!gateway.Address.Equals(IPAddress.Any))
            {
                return true;
            }
        }

        return false;
    }
}