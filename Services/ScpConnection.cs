using Renci.SshNet;
using System.IO;

namespace SshImageUploader.Services;

public class ScpConnection
{
    private ScpClient _client;

    public ScpConnection()
    {
        // These values will be filled from a json config
        _client = new("", "", RemotePathTransformation.None, new PrivateKeyFile(""));
    }

    public void UploadImage(string imagePath)
    {
        var file = File.Open(imagePath, FileMode.Open);

        _client.Connect();
        _client.Upload(file, $"/var/www/images/{Path.GetFileName(file.Name)}");
        _client.Disconnect();
    }
}
