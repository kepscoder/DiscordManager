using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics;
using Windows.UI;
using WinRT.Interop;

namespace DiscordManager.Views;

public sealed partial class MainWindow : Window
{
    private static readonly SolidColorBrush NavActiveBg = new(Color.FromArgb(0xFF, 0x16, 0x1A, 0x30));
    private static readonly SolidColorBrush NavInactiveBg = new(Colors.Transparent);
    private static readonly SolidColorBrush NavActiveFg = new(Color.FromArgb(0xFF, 0x7C, 0x89, 0xFF));
    private static readonly SolidColorBrush NavInactiveFg = new(Color.FromArgb(0xFF, 0x93, 0x9C, 0xB2));
    private static readonly SolidColorBrush StatusGreen = new(Color.FromArgb(0xFF, 0x22, 0xC5, 0x5E));
    private static readonly SolidColorBrush StatusMuted = new(Color.FromArgb(0xFF, 0x88, 0x91, 0xA6));

    public MainViewModel ViewModel { get; }
    public DashboardViewModel LoginVm { get; }
    public ImageSource? AppLogoImage { get; }

    private static readonly Dictionary<string, Type> PageMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["dashboard"] = typeof(DashboardPage),
        ["dmcleaner"] = typeof(DmCleanerPage),
        ["groupdms"] = typeof(GroupDmPage),
        ["mygroups"] = typeof(MyGroupsPage),
        ["guilds"] = typeof(GuildsPage),
        ["friends"] = typeof(FriendsPage),
        ["requests"] = typeof(FriendRequestsPage),
        ["blocked"] = typeof(BlockedUsersPage),
        ["archive"] = typeof(ArchivePage),
        ["sessions"] = typeof(SessionsPage),
        ["settings"] = typeof(SettingsPage)
    };

    public MainWindow()
    {
        ViewModel = ServiceLocator.MainVm;
        LoginVm = ServiceLocator.DashboardVm;

        var logoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "app_logo.png");
        if (File.Exists(logoPath))
        {
            AppLogoImage = new BitmapImage(new Uri(logoPath));
        }

        InitializeComponent();
        ConfigureWindowChrome();

        ServiceLocator.AppState.NavigationRequested += (_, tag) => NavigateByTag(tag);
        ServiceLocator.AppState.AuthenticationChanged += (_, _) =>
        {
            if (ServiceLocator.AppState.IsAuthenticated)
            {
                NavigateByTag("dashboard");
            }
        };

        NavigateByTag("dashboard");
    }

    private void ConfigureWindowChrome()
    {
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        var hwnd = WindowNative.GetWindowHandle(this);
        var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);
        appWindow.Resize(new SizeInt32(1380, 860));

        var icoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico");
        if (File.Exists(icoPath))
        {
            appWindow.SetIcon(icoPath);
        }

        if (AppWindowTitleBar.IsCustomizationSupported())
        {
            var titleBar = appWindow.TitleBar;
            titleBar.ButtonBackgroundColor = Colors.Transparent;
            titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            titleBar.ButtonForegroundColor = Color.FromArgb(0xFF, 0xA0, 0xA8, 0xBC);
            titleBar.ButtonHoverBackgroundColor = Color.FromArgb(0xFF, 0x1A, 0x1E, 0x2E);
            titleBar.ButtonHoverForegroundColor = Colors.White;
        }
    }

    private void NavItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            NavigateByTag(tag);
        }
    }

    private async void SwitchAccount_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is AccountProfileItem profile)
        {
            AccountSwitcherFlyout.Hide();
            await ViewModel.SwitchToAccountAsync(profile);
        }
    }

    private void RemoveSavedAccount_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is AccountProfileItem profile)
        {
            ViewModel.RemoveSavedAccount(profile);
        }
    }

    private async void AddNewAccount_Click(object sender, RoutedEventArgs e)
    {
        AccountSwitcherFlyout.Hide();

        var tokenBox = new PasswordBox
        {
            PlaceholderText = ViewModel.Loc.TokenPlaceholder,
            PasswordRevealMode = PasswordRevealMode.Peek
        };

        var errorText = new TextBlock
        {
            Foreground = new SolidColorBrush(Color.FromArgb(0xFF, 0xE0, 0x48, 0x4D)),
            TextWrapping = TextWrapping.Wrap,
            Visibility = Visibility.Collapsed,
            FontSize = 12
        };

        var panel = new StackPanel { Spacing = 10, MinWidth = 360 };
        panel.Children.Add(new TextBlock
        {
            Text = ViewModel.Loc.Get("AddAccountDialogDesc"),
            TextWrapping = TextWrapping.Wrap,
            FontSize = 12,
            Foreground = StatusMuted
        });
        panel.Children.Add(tokenBox);
        panel.Children.Add(errorText);

        var dialog = new ContentDialog
        {
            XamlRoot = AuthenticatedRoot.XamlRoot,
            Title = ViewModel.Loc.Get("AddAccountDialogTitle"),
            Content = panel,
            PrimaryButtonText = ViewModel.Loc.LoginButton,
            CloseButtonText = ViewModel.Loc.Cancel,
            DefaultButton = ContentDialogButton.Primary
        };

        dialog.PrimaryButtonClick += async (_, args) =>
        {
            var deferral = args.GetDeferral();
            try
            {
                var err = await ViewModel.AddAccountWithTokenAsync(tokenBox.Password);
                if (!string.IsNullOrWhiteSpace(err))
                {
                    args.Cancel = true;
                    errorText.Text = err;
                    errorText.Visibility = Visibility.Visible;
                }
            }
            finally
            {
                deferral.Complete();
            }
        };

        await dialog.ShowAsync();
    }

    public void NavigateByTag(string tag)
    {
        if (!PageMap.TryGetValue(tag, out var pageType))
            return;

        ViewModel.SelectedTag = tag;
        if (ContentFrame.CurrentSourcePageType != pageType)
        {
            ContentFrame.Navigate(pageType, null, new EntranceNavigationTransitionInfo());
        }
    }

    // x:Bind helpers
    public Visibility BoolToVis(bool value) => value ? Visibility.Visible : Visibility.Collapsed;
    public Visibility InvBoolToVis(bool value) => value ? Visibility.Collapsed : Visibility.Visible;
    public Visibility IntGtZeroToVis(int count) => count > 0 ? Visibility.Visible : Visibility.Collapsed;
    public bool InvBool(bool value) => !value;
    public InfoBarSeverity GetSeverity(bool isError) => isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;
    public Brush GetNavBg(bool isActive) => isActive ? NavActiveBg : NavInactiveBg;
    public Brush GetNavFg(bool isActive) => isActive ? NavActiveFg : NavInactiveFg;
    public Brush GetBoolStatusBrush(bool isTrue) => isTrue ? StatusGreen : StatusMuted;

    public ImageSource? StrToImg(string? url)
    {
        if (!string.IsNullOrWhiteSpace(url) && Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            try
            {
                return new BitmapImage(uri);
            }
            catch
            {
                return null;
            }
        }
        return null;
    }
}
