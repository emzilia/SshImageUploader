using System.Reflection;
using System.Text.Json;
using System.IO;
using SshImageUploader.Models;

namespace SshImageUploader.Services;

public class Config
{
    private string _embeddedJson { get; }

    public string Server { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string KeyPath { get; set; } = string.Empty;
    public string DirPath { get; set; } = string.Empty;

    public Config()
    {
        _embeddedJson = ReadEmbeddedJson();
        ParseJson();
    }

    private string ReadEmbeddedJson()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = "SshImageUploader.Resources.config.json";
        string jsonFile;

        using (Stream stream = assembly.GetManifestResourceStream(resourceName))
        using (StreamReader reader = new StreamReader(stream))
        {
            jsonFile = reader.ReadToEnd(); //Make string equal to full file
        }

        return jsonFile;
    }

    private void ParseJson()
    {
        ConfigModel? config = JsonSerializer.Deserialize<ConfigModel>(_embeddedJson);

        if (config is null) return;

        Server = config.Server;
        User = config.User;
        KeyPath = config.KeyPath;
        DirPath = config.DirPath;
    }
}
