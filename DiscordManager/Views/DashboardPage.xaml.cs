using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace DiscordManager.Views;

public sealed partial class DashboardPage : Page
{
    private static readonly SolidColorBrush GreenBrush = new(Color.FromArgb(0xFF, 0x22, 0xC5, 0x5E));
    private static readonly SolidColorBrush MutedBrush = new(Color.FromArgb(0xFF, 0x88, 0x91, 0xA6));

    public DashboardViewModel ViewModel { get; }

    public DashboardPage()
    {
        ViewModel = ServiceLocator.DashboardVm;
        InitializeComponent();
    }

    public Brush GetStatusBrush(bool isActive) => isActive ? GreenBrush : MutedBrush;
}
