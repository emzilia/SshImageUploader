using Renci.SshNet;
using System.IO;

namespace SshImageUploader.Services;

public class ScpConnection
{
    private ScpClient _client;

    private string _configDirPath;

    public ScpConnection(Config config)
    {
        // These values will be filled from a json config
        _client = new(config.Server, config.User, RemotePathTransformation.None, new PrivateKeyFile(config.KeyPath));

        _configDirPath = config.DirPath;
    }

    public void UploadImage(string imagePath)
    {
        var file = File.Open(imagePath, FileMode.Open);

        _client.Connect();
        _client.Upload(file, $"{_configDirPath}{Path.GetFileName(file.Name)}");
        _client.Disconnect();
    }
}
