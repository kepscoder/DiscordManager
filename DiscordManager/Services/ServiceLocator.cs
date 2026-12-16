using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;

namespace DiscordManager.Services;

public static class ServiceLocator
{
    public static LocalizationService Localization { get; }
    public static SettingsService Settings { get; }
    public static TokenStorageService TokenStorage { get; }
    public static DiscordApiService DiscordApi { get; }
    public static ArchiveDatabaseService ArchiveDb { get; }
    public static AppStateService AppState { get; }

    public static MainViewModel MainVm { get; }
    public static DashboardViewModel DashboardVm { get; }
    public static DmCleanerViewModel DmCleanerVm { get; }
    public static GroupDmViewModel GroupDmVm { get; }
    public static GroupDmViewModel MyGroupsVm { get; }
    public static FriendsViewModel FriendsVm { get; }
    public static FriendRequestsViewModel FriendRequestsVm { get; }
    public static BlockedUsersViewModel BlockedUsersVm { get; }
    public static GuildsViewModel GuildsVm { get; }
    public static SessionsViewModel SessionsVm { get; }
    public static ArchiveViewModel ArchiveVm { get; }
    public static SettingsViewModel SettingsVm { get; }

    public static Window? MainWindow { get; set; }

    static ServiceLocator()
    {
        Settings = new SettingsService();
        Localization = new LocalizationService();
        Localization.SetLanguage(Settings.Settings.Language);

        TokenStorage = new TokenStorageService(Settings);
        DiscordApi = new DiscordApiService();
        ArchiveDb = new ArchiveDatabaseService(Settings);
        AppState = new AppStateService(DiscordApi, ArchiveDb);

        MainVm = new MainViewModel(Localization, Settings, TokenStorage, DiscordApi, AppState);
        DashboardVm = new DashboardViewModel(Localization, Settings, TokenStorage, DiscordApi, AppState);
        DmCleanerVm = new DmCleanerViewModel(Localization, Settings, DiscordApi, AppState);
        GroupDmVm = new GroupDmViewModel(Localization, DiscordApi, AppState, ownedOnly: false);
        MyGroupsVm = new GroupDmViewModel(Localization, DiscordApi, AppState, ownedOnly: true);
        FriendsVm = new FriendsViewModel(Localization, Settings, DiscordApi, AppState);
        FriendRequestsVm = new FriendRequestsViewModel(Localization, Settings, DiscordApi, AppState);
        BlockedUsersVm = new BlockedUsersViewModel(Localization, Settings, DiscordApi, AppState);
        GuildsVm = new GuildsViewModel(Localization, Settings, DiscordApi, AppState);
        SessionsVm = new SessionsViewModel(Localization, DiscordApi, AppState);
        ArchiveVm = new ArchiveViewModel(Localization, DiscordApi, ArchiveDb, AppState);
        SettingsVm = new SettingsViewModel(Localization, Settings, TokenStorage, AppState);
    }

    public static async Task InitializeAsync()
    {
        await ArchiveDb.InitializeAsync();
        await AppState.RefreshArchivedCountAsync();
        await ArchiveVm.LoadArchiveReaderAsync();
        await DashboardVm.TryAutoLoginAsync();
    }
}
