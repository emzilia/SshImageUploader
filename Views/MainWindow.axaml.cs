using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Interactivity;

namespace SshImageUploader.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

	private async void OnBrowse_Clicked(object? sender, RoutedEventArgs args)
	{
		var file = await this.StorageProvider.OpenFilePickerAsync
			(
				new FilePickerOpenOptions
				{
					Title = "Select an Image", AllowMultiple = false,
					FileTypeFilter = new[] {FilePickerFileTypes.ImageAll}
				}
			);

		if (file.Count == 1) {
			var path = file[0].Path.AbsolutePath;
			FilePathBox.Text = path;
		}
		
	}
}
