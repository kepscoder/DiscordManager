using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Storage.Pickers;
using Windows.System;
using WinRT.Interop;

namespace DiscordManager.Views;

public sealed partial class ArchivePage : Page
{
    public ArchiveViewModel ViewModel { get; }

    public ArchivePage()
    {
        ViewModel = ServiceLocator.ArchiveVm;
        InitializeComponent();
        ViewModel.SyncLiveChannels();
        _ = ViewModel.LoadArchiveReaderAsync();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    private void ReaderSearch_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            _ = ViewModel.SearchArchiveAsync();
        }
    }

    private async void ExportJson_Click(object sender, RoutedEventArgs e)
    {
        var path = await PickSaveFileAsync("discord_archive", "JSON File", ".json");
        if (!string.IsNullOrWhiteSpace(path))
        {
            await ViewModel.ExportToJsonAsync(path);
        }
    }

    private async void ExportTxt_Click(object sender, RoutedEventArgs e)
    {
        var path = await PickSaveFileAsync("discord_archive", "Text File", ".txt");
        if (!string.IsNullOrWhiteSpace(path))
        {
            await ViewModel.ExportToTxtAsync(path);
        }
    }

    private static async Task<string?> PickSaveFileAsync(string suggestedName, string fileTypeLabel, string extension)
    {
        var window = ServiceLocator.MainWindow;
        if (window is null) return null;

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = $"{suggestedName}_{DateTime.Now:yyyyMMdd_HHmm}"
        };
        picker.FileTypeChoices.Add(fileTypeLabel, new List<string> { extension });

        var hwnd = WindowNative.GetWindowHandle(window);
        InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSaveFileAsync();
        return file?.Path;
    }
}
