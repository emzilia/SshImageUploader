using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SshImageUploader.Services;

namespace SshImageUploader.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private Config config;
    private ScpConnection client;

    [ObservableProperty]
    public partial string FilePath { get; set; } = string.Empty;

    public MainViewModel()
    {
        config = new();
        client = new(config);
    }

    [RelayCommand]
    public void Upload()
    {
        client.UploadImage(FilePath);
    }
}
