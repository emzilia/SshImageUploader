namespace SshImageUploader.Models;

public class ConfigModel
{
    public required string Server { get; init; }
    public required string User { get; init; }
    public required string KeyPath { get; init; }
    public required string DirPath { get; init; }
}
