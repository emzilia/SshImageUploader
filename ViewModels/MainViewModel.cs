using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SshImageUploader.Services;

namespace SshImageUploader.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private ScpConnection client = new();

    [ObservableProperty]
    public partial string FilePath { get; set; } = string.Empty;

    [RelayCommand]
    public void Upload()
    {
        client.UploadImage(FilePath);
    }
}
