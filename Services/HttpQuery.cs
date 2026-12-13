using System.Net.Http;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace SshImageUploader.Services;

public class HttpQuery
{
    private HttpClient _client { get; }
    private string? _serverHostname { get; }
    private IPAddress? _serverIP { get; }

    public HttpQuery(Config config)
    {
        _client = new();
        (_serverHostname, _serverIP) = ParseHostnameOrIP(config.Server);
    }

    private (string?, IPAddress?) ParseHostnameOrIP(string configServer)
    {
        string? hostname;
        IPAddress? ip;

        if (IPAddress.TryParse(configServer, out ip))
        {
            return (null, ip);
        }
        else
        {
            hostname = configServer;
            return (hostname, null);
        }
    }

    public async Task<bool> CheckServerAvailability()
    {
        if (_serverIP is not null)
        {
            var address = _serverIP;
            using Ping ping = new();
            var reply = await ping.SendPingAsync(address, 500);
            if (reply.Status == IPStatus.Success) return true;
        }
        else if (_serverHostname is not null)
        {
            var address = _serverHostname;
            using Ping ping = new();
            var reply = await ping.SendPingAsync(address, 500);
            if (reply.Status == IPStatus.Success) return true;
        }

        return false;
    }
}
