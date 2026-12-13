using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Threading;
using System;
using SshImageUploader.Services;

namespace SshImageUploader.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private Config config;
    private ScpConnection scpClient;
    private HttpQuery httpClient;

    private DispatcherTimer _timer;

    [ObservableProperty]
    public partial string FilePath { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool ServerOnline { get; set; } = false;

    public MainViewModel()
    {
        config = new();
        httpClient = new(config);
        scpClient = new(config);

        _timer = new DispatcherTimer(
            TimeSpan.FromSeconds(5), DispatcherPriority.Normal, CheckServerTick
        );
    }

    public async void CheckServerTick(object? sender, EventArgs e)
    {
        ServerOnline = await httpClient.CheckServerAvailability();
    }

    [RelayCommand]
    public void Upload()
    {
        scpClient.UploadImage(FilePath);
    }
}
