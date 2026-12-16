using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace DiscordManager.Views;

public sealed partial class SettingsPage : Page
{
    private static readonly SolidColorBrush PresetActiveBg = new(Color.FromArgb(0x28, 0x58, 0x65, 0xF2));
    private static readonly SolidColorBrush PresetInactiveBg = new(Color.FromArgb(0xFF, 0x11, 0x14, 0x20));
    private static readonly SolidColorBrush PresetActiveBorder = new(Color.FromArgb(0xAA, 0x58, 0x65, 0xF2));
    private static readonly SolidColorBrush PresetInactiveBorder = new(Color.FromArgb(0xFF, 0x1E, 0x23, 0x36));
    private static readonly SolidColorBrush PresetActiveFg = new(Color.FromArgb(0xFF, 0x8F, 0x9B, 0xFF));
    private static readonly SolidColorBrush PresetInactiveFg = new(Color.FromArgb(0xFF, 0x98, 0xA1, 0xB8));

    public SettingsViewModel ViewModel { get; }

    public SettingsPage()
    {
        ViewModel = ServiceLocator.SettingsVm;
        InitializeComponent();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    public Brush GetPresetBg(bool isActive) => isActive ? PresetActiveBg : PresetInactiveBg;
    public Brush GetPresetBorder(bool isActive) => isActive ? PresetActiveBorder : PresetInactiveBorder;
    public Brush GetPresetFg(bool isActive) => isActive ? PresetActiveFg : PresetInactiveFg;

    private void RemoveWhitelist_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is WhitelistEntry entry)
        {
            ViewModel.RemoveWhitelist(entry);
        }
    }
}
