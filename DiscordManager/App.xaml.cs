using DiscordManager.Helpers;
using DiscordManager.Services;
using DiscordManager.Views;
using Microsoft.UI.Xaml;

namespace DiscordManager;

public partial class App : Application
{
    private Window? _window;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        ServiceLocator.MainWindow = _window;
        DispatcherHelper.MainDispatcher = _window.DispatcherQueue;
        _window.Activate();

        _ = ServiceLocator.InitializeAsync();
    }
}
