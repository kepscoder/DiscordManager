using System.ComponentModel;

namespace DiscordManager.Services;

public sealed class LocalizationService : INotifyPropertyChanged
{
    private string _currentLanguage = "tr-TR";

    private static readonly Dictionary<string, string> Tr = new(StringComparer.Ordinal)
    {
        // App & Navigation
        ["AppTitle"] = "DM Deleter",
        ["AppSubtitle"] = "DiscordManager v1.0.0",
        ["MenuSectionMain"] = "ANA MENÜ",
        ["MenuSectionSystem"] = "SİSTEM",
        ["NavDashboard"] = "Dashboard",
        ["NavDmCleaner"] = "DM Kanalları",
        ["NavGroupDms"] = "Grup DM'ler",
        ["NavMyGroups"] = "Gruplarım",
        ["NavFriends"] = "Arkadaşlar",
        ["NavFriendRequests"] = "İstekler",
        ["NavBlocked"] = "Engelliler",
        ["NavGuilds"] = "Sunucular",
        ["NavArchive"] = "Arşiv",
        ["NavSessions"] = "Oturumlar",
        ["NavSettings"] = "Ayarlar",
        ["NavLogout"] = "Çıkış Yap",
        ["LangSwitchTooltip"] = "Dili Değiştir (Türkçe / English)",
        ["LangBadge"] = "TR",
        ["ConnectedStatus"] = "Bağlı",
        ["DisconnectedStatus"] = "Bağlı Değil",
        ["AuthRequiredTitle"] = "Oturum Gerekli",
        ["AuthRequiredDesc"] = "Bu modülü kullanmak için lütfen Discord tokeniniz ile giriş yapın.",
        ["GoToDashboard"] = "Giriş Ekranına Git",
        ["Refresh"] = "Yenile",
        ["Search"] = "Ara...",
        ["Cancel"] = "İptal",
        ["Stop"] = "Durdur",
        ["Confirm"] = "Onayla",
        ["Close"] = "Kapat",
        ["Success"] = "Başarılı",
        ["Error"] = "Hata",
        ["Warning"] = "Uyarı",
        ["Loading"] = "Yükleniyor...",

        // Login Screen (Image 1)
        ["LoginSubtitle"] = "Token ile giriş yapın",
        ["LoginSecurityNotice"] = "Token yalnızca yerel olarak şifreli saklanır.",
        ["LoginTokenLabel"] = "Discord Token",
        ["TokenPlaceholder"] = "Token'inizi buraya yapıştırın...",
        ["RememberMeLabel"] = "Beni Hatırla (DPAPI Şifreli)",
        ["LoginButton"] = "Giriş Yap",
        ["HowToGetTokenTitle"] = "TOKEN NASIL ALINIR?",
        ["HowToStep1"] = "Discord'u web tarayıcısında aç",
        ["HowToStep2"] = "F12 ile geliştirici araçlarını aç",
        ["HowToStep3"] = "Network sekmesine git",
        ["HowToStep4"] = "Herhangi bir isteği tıkla",
        ["HowToStep5"] = "Headers Authorization değerini kopyala",

        // Right Profile Sidebar (Images 2 & 3)
        ["ProfileAccountInfoHeader"] = "HESAP BİLGİLERİ",
        ["ProfileCreatedHeader"] = "HESAP OLUŞTURMA",
        ["ProfileIdLabel"] = "ID",
        ["ProfileEmailLabel"] = "E-posta",
        ["ProfilePhoneLabel"] = "Telefon",
        ["ProfileVerifiedLabel"] = "Doğrulanmış",
        ["ProfileLocaleLabel"] = "Locale",
        ["ProfileAgeLabel"] = "Hesap Yaşı",
        ["PhoneLinked"] = "Bağlı ✓",
        ["PhoneNotLinked"] = "Bağlı Değil",
        ["VerifiedYes"] = "Evet",
        ["VerifiedNo"] = "Hayır",
        ["MfaActive"] = "Aktif",
        ["MfaInactive"] = "Pasif",
        ["NitroBadge"] = "Nitro",
        ["TwoFaBadge"] = "2FA",

        // Dashboard (Image 3)
        ["WelcomeBack"] = "Hoş geldin",
        ["StatsSectionTitle"] = "İSTATİSTİKLER",
        ["AccountSummaryTitle"] = "HESAP ÖZETİ",
        ["AccountIdLabel"] = "Hesap ID",
        ["AccountAgeLabel"] = "Hesap Yaşı",
        ["TwoFaLabel"] = "2FA",
        ["PhoneLabel"] = "Telefon",
        ["QuickActionsTitle"] = "HIZLI İŞLEMLER",
        ["QuickActionDeleteTitle"] = "DM Mesajlarını Sil",
        ["QuickActionDeleteDesc"] = "Kanallarınızı seçip mesajları temizleyin",
        ["QuickActionArchiveTitle"] = "Mesajları Arşivle",
        ["QuickActionArchiveDesc"] = "Tüm DM geçmişini yerel veritabanına kaydet",
        ["QuickActionMyGroupsTitle"] = "Gruplarımı Yönet",
        ["QuickActionMyGroupsDesc"] = "Sahibi olduğunuz grup DM'leri düzenleyin ve üye yönetin",
        ["DashboardHeader"] = "Dashboard",
        ["DashboardSubheader"] = "Discord hesabınızın canlı istatistikleri ve hızlı yönetim araçları.",
        ["LogoutButton"] = "Çıkış Yap",
        ["ClearSavedTokenButton"] = "Token'ı Temizle ve Çıkış Yap",
        ["RefreshStatsButton"] = "Yenile",
        ["ValidatingToken"] = "Token doğrulanıyor...",
        ["LoginSuccess"] = "Başarıyla giriş yapıldı: {0}",
        ["LoginFailed"] = "Giriş başarısız: {0}",
        ["TokenEmptyError"] = "Lütfen geçerli bir Discord tokeni girin.",
        ["LoggedOutMessage"] = "Oturum kapatıldı.",
        ["SavedTokenCleared"] = "Kayıtlı şifreli token temizlendi ve çıkış yapıldı.",
        ["SavedTokenLoaded"] = "Şifreli kayıtlı token yüklendi, doğrulanıyor...",
        ["StatTotalDms"] = "DM Kanalları",
        ["StatGroupDms"] = "Grup DM'ler",
        ["StatFriends"] = "Arkadaşlar",
        ["StatBlocked"] = "Engelliler",
        ["StatArchived"] = "Arşivli Mesaj",

        // Auto DM Deleter
        ["DmCleanerHeader"] = "DM Kanalları",
        ["DmCleanerSubheader"] = "Açık DM ve Grup DM kanallarındaki kendi mesajlarınızı güvenli gecikme ve hız sınırı korumasıyla silin.",
        ["DmSearchPlaceholder"] = "Kullanıcı adı, grup adı veya kanal ID ile ara...",
        ["SelectAll"] = "Tümünü Seç",
        ["ClearSelection"] = "Seçimi Temizle",
        ["StartBatchDelete"] = "Seçilenleri Temizle",
        ["DeleteSingleTooltip"] = "Bu kanaldaki mesajlarımı temizle",
        ["StopOperation"] = "İşlemi Durdur",
        ["ClearConsole"] = "Günlüğü Temizle",
        ["ConsoleTitle"] = "Canlı İşlem Konsolu",
        ["DeletedCounterLabel"] = "Silinen",
        ["ScannedCounterLabel"] = "Taranan",
        ["SelectedCounterLabel"] = "Seçili Kanal",
        ["WhitelistedBadge"] = "İSTİSNA",
        ["CurrentDelayLabel"] = "Gecikme",
        ["DmNoChannels"] = "Görüntülenecek DM kanalı bulunamadı.",
        ["DmSelectAtLeastOne"] = "Lütfen temizlemek için en az bir kanal seçin.",
        ["DmConfirmTitle"] = "Mesaj Silme Onayı",
        ["DmConfirmMessage"] = "{0} kanaldaki size ait tüm mesajlar kalıcı olarak silinecektir. Bu işlem geri alınamaz. Devam etmek istiyor musunuz?",
        ["LogStartBatch"] = "[BAŞLATILDI] {0} kanal için temizleme başlıyor (Gecikme: {1} ms)...",
        ["LogSkippingWhitelist"] = "[ATLANDI] '{0}' ({1}) istisna listesinde olduğu için atlandı.",
        ["LogScanningChannel"] = "[TARAMA] '{0}' ({1}) kanalı taranıyor...",
        ["LogPageFetched"] = "[SAYFA] {0} mesaj okundu, silinebilir mesaj sayısı: {1}.",
        ["LogDeletedMessage"] = "[SİLİNDİ] #{0} • Kanal: {1} • Mesaj ID: {2}",
        ["LogDeleteFailed"] = "[UYARI] Mesaj silinemedi ({0}): {1}",
        ["LogRateLimit"] = "[HIZ SINIRI] Discord 429 döndü. {0:F2} saniye bekleniyor...",
        ["LogChannelDone"] = "[TAMAMLANDI] '{0}' kanalında toplam {1} mesaj silindi.",
        ["LogBatchComplete"] = "[BİTTİ] İşlem tamamlandı. Toplam {0} mesaj silindi.",
        ["LogCancelled"] = "[DURDURULDU] İşlem kullanıcı tarafından iptal edildi. Silinen: {0}",
        ["LogError"] = "[HATA] {0}",
        ["StatusIdle"] = "Hazır",
        ["StatusRunning"] = "Çalışıyor: {0}",
        ["StatusStopping"] = "Durduruluyor...",
        ["StatusDone"] = "Tamamlandı ({0} silindi)",

        // Group DM Manager & My Groups
        ["GroupDmHeader"] = "Grup DM'ler",
        ["GroupDmSubheader"] = "Üyesi olduğunuz tüm Grup DM kanallarını görüntüleyin, yeniden adlandırın, üye çıkarın veya ayrılın.",
        ["MyGroupsHeader"] = "Gruplarım",
        ["MyGroupsSubheader"] = "Yalnızca sahibi olduğunuz Grup DM kanalları — grup adını değiştirin ve üyeleri doğrudan yönetin.",
        ["NoOwnedGroupsFound"] = "Sahibi olduğunuz bir Grup DM bulunamadı.",
        ["GroupSearchPlaceholder"] = "Grup adı veya ID ile ara...",
        ["OwnerBadge"] = "SAHİP",
        ["MemberCountFormat"] = "{0} Üye",
        ["MembersTitle"] = "Grup Üyeleri",
        ["RenameGroupLabel"] = "Grup Adını Değiştir",
        ["RenamePlaceholder"] = "Yeni grup adı...",
        ["RenameButton"] = "Yeniden Adlandır",
        ["LeaveGroupButton"] = "Gruptan Ayrıl",
        ["KickButton"] = "Çıkar",
        ["SelectGroupPrompt"] = "Detayları görmek için soldan bir Grup DM seçin.",
        ["NoGroupsFound"] = "Hiç Grup DM bulunamadı.",
        ["GroupOwnerOnlyNote"] = "Yalnızca grup sahibi üye çıkarabilir veya grubu yeniden adlandırabilir.",
        ["GroupRenamedSuccess"] = "Grup adı '{0}' olarak güncellendi.",
        ["GroupLeftSuccess"] = "'{0}' grubundan ayrılındı.",
        ["MemberKickedSuccess"] = "'{0}' gruptan çıkarıldı.",
        ["LeaveGroupConfirmTitle"] = "Gruptan Ayrıl",
        ["LeaveGroupConfirmMsg"] = "'{0}' grubundan ayrılmak istediğinize emin misiniz?",
        ["KickMemberConfirmTitle"] = "Üyeyi Çıkar",
        ["KickMemberConfirmMsg"] = "'{0}' kullanıcısını gruptan çıkarmak istiyor musunuz?",

        // Friends Manager
        ["FriendsHeader"] = "Arkadaşlar",
        ["FriendsSubheader"] = "Arkadaşlarınızı arayın, hızlıca DM başlatın, arkadaşlıktan çıkarın veya engelleyin.",
        ["FriendsSearchPlaceholder"] = "Kullanıcı adı, görünen ad veya ID ile ara...",
        ["OpenDmButton"] = "DM Aç",
        ["RemoveFriendButton"] = "Çıkar",
        ["BlockButton"] = "Engelle",
        ["NoFriendsFound"] = "Arkadaş bulunamadı.",
        ["DmOpenedSuccess"] = "'{0}' ile DM kanalı açıldı (ID: {1}).",
        ["FriendRemovedSuccess"] = "'{0}' arkadaşlıktan çıkarıldı.",
        ["UserBlockedSuccess"] = "'{0}' engellendi.",
        ["RemoveFriendConfirmTitle"] = "Arkadaşlıktan Çıkar",
        ["RemoveFriendConfirmMsg"] = "'{0}' kullanıcısını arkadaş listenizden çıkarmak istiyor musunuz?",
        ["BlockUserConfirmTitle"] = "Kullanıcıyı Engelle",
        ["BlockUserConfirmMsg"] = "'{0}' kullanıcısını engellemek istediğinize emin misiniz?",

        // Blocked Users Manager
        ["BlockedHeader"] = "Engelliler",
        ["BlockedSubheader"] = "Engellediğiniz kullanıcıları görüntüleyin, tek tıkla veya toplu olarak engeli kaldırın.",
        ["BlockedSearchPlaceholder"] = "Engellenen kullanıcı ara...",
        ["UnblockButton"] = "Engeli Kaldır",
        ["UnblockAllButton"] = "Tüm Engelleri Kaldır",
        ["NoBlockedFound"] = "Engellenmiş kullanıcı bulunmuyor.",
        ["UnblockSuccess"] = "'{0}' kullanıcısının engeli kaldırıldı.",
        ["UnblockAllConfirmTitle"] = "Tüm Engelleri Kaldır",
        ["UnblockAllConfirmMsg"] = "{0} kullanıcının tamamının engeli kaldırılacak. Devam etmek istiyor musunuz?",
        ["UnblockAllProgress"] = "Engel kaldırılıyor ({0}/{1}): {2}",
        ["UnblockAllDone"] = "{0} kullanıcının engeli başarıyla kaldırıldı.",

        // Local Message Archiver
        ["ArchiveHeader"] = "Arşiv",
        ["ArchiveSubheader"] = "DM ve Grup DM sohbet geçmişini yerel SQLite veritabanına (archive.db) yedekleyin ve çevrimdışı okuyun.",
        ["ArchiveTabBackup"] = "Yedekleme (Canlı)",
        ["ArchiveTabReader"] = "Çevrimdışı Arşiv Okuyucu",
        ["StartBackupButton"] = "Seçilenleri Yedekle",
        ["StopBackupButton"] = "Yedeklemeyi Durdur",
        ["ArchiveChannelFilter"] = "Kanal Filtresi",
        ["AllChannelsOption"] = "Tüm Arşivlenen Kanallar",
        ["ArchiveKeywordPlaceholder"] = "Mesaj içeriği, yazar veya ek URL içinde ara...",
        ["SearchArchiveButton"] = "Ara",
        ["ExportJsonButton"] = "JSON Dışa Aktar",
        ["ExportTxtButton"] = "TXT Dışa Aktar",
        ["DeleteArchiveButton"] = "Kanal Arşivini Sil",
        ["ArchivedCountLabel"] = "Toplam Arşivli Mesaj",
        ["BackupLogTitle"] = "Yedekleme Günlüğü",
        ["ArchiveNoResults"] = "Kriterlere uygun arşivlenmiş mesaj bulunamadı.",
        ["ArchiveBackupStarted"] = "[YEDEKLEME] {0} kanal yedekleniyor...",
        ["ArchiveChannelProgress"] = "[YEDEKLEME] '{0}': {1} mesaj kaydedildi...",
        ["ArchiveChannelCompleted"] = "[TAMAMLANDI] '{0}': Toplam {1} mesaj SQLite veritabanına kaydedildi.",
        ["ArchiveBackupDone"] = "[BİTTİ] Yedekleme tamamlandı. Toplam {0} mesaj arşivlendi.",
        ["ArchiveExportSuccess"] = "{0} mesaj başarıyla dışa aktarıldı: {1}",
        ["ArchiveChannelDeleted"] = "'{0}' kanalının yerel arşivi silindi.",
        ["ArchiveSelectAtLeastOne"] = "Yedeklemek için en az bir kanal seçin.",
        ["AttachmentsLabel"] = "Ekler",

        // Settings (Image 2)
        ["SettingsHeader"] = "Ayarlar",
        ["SettingsSubheader"] = "Silme hızı, istisna listesi, token güvenliği ve uygulama dili ayarlarını yönetin.",
        ["DelayCardTitle"] = "Silme Ayarları",
        ["DelayCardDesc"] = "Her silme isteği arasındaki bekleme süresi (500ms – 5000ms).",
        ["DelayMsUnit"] = "ms",
        ["WhitelistCardTitle"] = "İstisna Listesi",
        ["WhitelistCardDesc"] = "Bu kullanıcılar ve kanallar toplu silmeden korunur (isteğe bağlı olarak tüm listelerde gizlenir).",
        ["HideWhitelistedToggle"] = "İstisna listesindekileri tüm listelerde gizle",
        ["WhitelistIdPlaceholder"] = "Kullanıcı veya Kanal ID (17-19 haneli)",
        ["WhitelistLabelPlaceholder"] = "Etiket (isteğe bağlı)",
        ["WhitelistKindChannel"] = "Kanal ID",
        ["WhitelistKindUser"] = "Kullanıcı ID",
        ["AddWhitelistButton"] = "+ Ekle",
        ["RemoveButton"] = "Kaldır",
        ["WhitelistEmpty"] = "Liste boş",
        ["WhitelistAdded"] = "İstisna listesine eklendi: {0}",
        ["WhitelistInvalidId"] = "Lütfen geçerli bir sayısal ID (17-19 haneli) girin.",
        ["WhitelistDuplicate"] = "Bu ID zaten istisna listesinde mevcut.",
        ["TokenManagementTitle"] = "Token Yönetimi",
        ["TokenSavedTitle"] = "Token Kayıtlı",
        ["TokenNotSavedTitle"] = "Kayıtlı Token Yok (Yalnızca Oturum)",
        ["SaveSettingsButton"] = "Ayarları Kaydet",
        ["LanguageCardTitle"] = "Uygulama Dili / Language",
        ["LanguageCardDesc"] = "Dil değişikliği yeniden başlatmadan anında uygulanır.",
        ["TurkishOption"] = "Türkçe (TR)",
        ["EnglishOption"] = "English (EN)",
        ["AboutSectionTitle"] = "UYGULAMA HAKKINDA",
        ["AboutVersionLabel"] = "Versiyon",
        ["AboutApiLabel"] = "Discord API",
        ["AboutPlatformLabel"] = "Platform",
        ["AboutDataDirLabel"] = "Yerel Veri",
        ["OpenDataFolderButton"] = "Veri Klasörünü Aç",
        ["SettingsSavedToast"] = "Ayarlar kaydedildi.",

        // Friend Requests Module
        ["FriendRequestsHeader"] = "Arkadaşlık İstekleri",
        ["FriendRequestsSubheader"] = "Gelen arkadaşlık isteklerini kabul/reddedin veya biriken giden istekleri toplu iptal edin.",
        ["IncomingTabTitle"] = "Gelen İstekler",
        ["OutgoingTabTitle"] = "Giden İstekler",
        ["AcceptButton"] = "Kabul Et",
        ["DeclineButton"] = "Reddet",
        ["CancelRequestButton"] = "İptal Et",
        ["AcceptAllButton"] = "Tümünü Kabul Et",
        ["CancelAllOutgoingButton"] = "Tüm Gidenleri İptal Et",
        ["NoIncomingRequests"] = "Bekleyen gelen arkadaşlık isteği yok.",
        ["NoOutgoingRequests"] = "Bekleyen giden arkadaşlık isteği yok.",
        ["RequestAcceptedSuccess"] = "'{0}' kullanıcısının isteği kabul edildi.",
        ["RequestDeclinedSuccess"] = "'{0}' isteği reddedildi/iptal edildi.",
        ["RequestsBatchConfirmTitle"] = "Toplu İstek İşlemi",
        ["AcceptAllConfirmMsg"] = "{0} gelen arkadaşlık isteğinin tamamı kabul edilecek. Devam etmek istiyor musunuz?",
        ["CancelAllOutgoingConfirmMsg"] = "{0} giden arkadaşlık isteğinin tamamı iptal edilecek. Devam etmek istiyor musunuz?",
        ["RequestsBatchProgress"] = "İşleniyor ({0}/{1}): {2}",
        ["RequestsBatchDone"] = "Toplam {0} istek başarıyla işlendi.",

        // Guilds (Server) Manager Module
        ["GuildsHeader"] = "Sunucu Yöneticisi",
        ["GuildsSubheader"] = "Üyesi olduğunuz sunucuları yönetin, toplu ayrılın veya sunucu kanallarındaki kendi mesajlarınızı temizleyin.",
        ["GuildSearchPlaceholder"] = "Sunucu adı veya ID ile ara...",
        ["LeaveGuildButton"] = "Ayrıl",
        ["LeaveSelectedGuildsButton"] = "Seçilenlerden Ayrıl",
        ["GuildOwnerProtectedNote"] = "Sahibi olduğunuz sunuculardan güvenlik nedeniyle ayrılınmaz.",
        ["NoGuildsFound"] = "Görüntülenecek sunucu bulunamadı.",
        ["GuildChannelsTitle"] = "Sunucu Kanalları & Mesaj Temizleyici",
        ["SelectGuildPrompt"] = "Metin kanallarını görmek için soldan bir sunucu seçin.",
        ["LoadChannelsButton"] = "Kanalları Yükle",
        ["CleanSelectedChannelButton"] = "Seçili Kanalı Temizle",
        ["LeaveGuildConfirmTitle"] = "Sunucudan Ayrıl",
        ["LeaveGuildConfirmMsg"] = "{0} sunucudan ayrılmak istediğinize emin misiniz?",
        ["GuildLeftSuccess"] = "'{0}' sunucusundan ayrılındı.",
        ["GuildLeaveBatchDone"] = "Toplam {0} sunucudan başarıyla ayrılındı.",
        ["GuildChannelCleanConfirmMsg"] = "'{0}' sunucusundaki #{1} kanalından size ait tüm mesajlar kalıcı olarak silinecek. Devam edilsin mi?",
        ["NoTextChannelsFound"] = "Bu sunucuda erişilebilir metin kanalı bulunamadı.",
        ["WhitelistKindServer"] = "Sunucu ID",

        // Multi-Account Switcher
        ["SwitchAccountTooltip"] = "Hesap Değiştir / Hesap Ekle",
        ["SavedAccountsTitle"] = "KAYITLI HESAPLAR (DPAPI ŞİFRELİ)",
        ["AddAccountButton"] = "+ Yeni Hesap Ekle",
        ["AddAccountDialogTitle"] = "Yeni Discord Hesabı Ekle",
        ["AddAccountDialogDesc"] = "Yeni hesabınızın tokenini yapıştırın. Token doğrulanıp Windows DPAPI ile şifrelenerek hesap listesine eklenir.",
        ["SwitchingAccountStatus"] = "Hesap değiştiriliyor: {0}...",
        ["ActiveAccountBadge"] = "AKTİF",
        ["RemoveAccountTooltip"] = "Kayıtlı hesaplardan kaldır",
        ["SavedAccountsQuickLogin"] = "KAYITLI HESAPLARLA HIZLI GİRİŞ",
        ["StatGuilds"] = "Sunucular",
        ["StatPendingRequests"] = "Bekleyen İstek",
        ["QuickActionGuildsTitle"] = "Sunucuları Yönet",
        ["QuickActionGuildsDesc"] = "Toplu sunucudan ayrıl veya sunucu kanallarındaki mesajlarını sil",

        // Friend Profile Inspector
        ["InspectProfileTooltip"] = "Profili incele",
        ["ProfileInspectorBio"] = "HAKKINDA",
        ["ProfileInspectorNoBio"] = "Biyografi eklenmemiş.",
        ["ProfileInspectorBadges"] = "ROZETLER",
        ["ProfileInspectorConnections"] = "BAĞLI HESAPLAR",
        ["ProfileInspectorMutualGuilds"] = "ORTAK SUNUCULAR",
        ["ProfileInspectorMutualFriends"] = "Ortak Arkadaş",
        ["ProfileInspectorMutualGuildsCount"] = "Ortak Sunucu",
        ["ProfileInspectorNitroSince"] = "Nitro Başlangıç",
        ["ProfileInspectorCopyId"] = "ID Kopyala",
        ["ProfileInspectorIdCopied"] = "Kullanıcı ID panoya kopyalandı: {0}",
        ["ProfileInspectorLoading"] = "Detaylı profil bilgileri yükleniyor...",

        // Sessions & Device Security Module
        ["SessionsHeader"] = "Aktif Oturumlar & Cihaz Güvenliği",
        ["SessionsSubheader"] = "Discord hesabınızın açık olduğu tüm cihazları, platformları ve konumları denetleyin; şüpheli oturumları anında kapatın.",
        ["SessionsSearchPlaceholder"] = "Cihaz, işletim sistemi, platform veya konum ara...",
        ["StatActiveSessions"] = "Aktif Oturum",
        ["StatUniqueLocations"] = "Farklı Konum",
        ["StatSecurity2FA"] = "2FA Koruması",
        ["SessionMostRecentBadge"] = "EN SON AKTİF",
        ["LogoutSessionButton"] = "Oturumu Kapat",
        ["LogoutAllOtherSessionsButton"] = "Diğer Tüm Oturumları Kapat",
        ["NoSessionsFound"] = "Aktif oturum bilgisi bulunamadı.",
        ["SessionLocationLabel"] = "Konum",
        ["SessionLastSeenLabel"] = "Son Görülme",
        ["SessionLogoutConfirmTitle"] = "Oturumu Sonlandır",
        ["SessionLogoutConfirmMsg"] = "'{0}' ({1}) cihazındaki oturum kapatılacak. Devam etmek istiyor musunuz?",
        ["SessionLogoutAllConfirmMsg"] = "En son aktif cihaz hariç diğer {0} oturumun tamamı kapatılacak. Devam etmek istiyor musunuz?",
        ["SessionLogoutSuccess"] = "Seçilen oturum başarıyla sonlandırıldı.",
        ["SessionLogoutAllSuccess"] = "{0} diğer oturum başarıyla kapatıldı.",
        ["SessionVerifyTitle"] = "Discord Güvenlik Doğrulaması",
        ["SessionVerifyPasswordDesc"] = "Discord bu oturumu sonlandırmak için hesap şifrenizi doğrulamanızı istiyor.",
        ["SessionVerifyMfaDesc"] = "Discord bu işlem için doğrulama gerektiriyor. Hesap şifrenizi veya 6 haneli 2FA (TOTP) kodunuzu girin.",
        ["SessionPasswordPlaceholder"] = "Discord hesap şifreniz...",
        ["SessionTotpPlaceholder"] = "6 haneli 2FA kodu (isteğe bağlı, şifre yerine)",
        ["SessionVerifyFailed"] = "Doğrulama başarısız: {0}",
        ["FilterAll"] = "Tümü",
        ["FilterDesktop"] = "Masaüstü",
        ["FilterMobile"] = "Mobil",
        ["FilterBrowser"] = "Tarayıcı"
    };

    private static readonly Dictionary<string, string> En = new(StringComparer.Ordinal)
    {
        // App & Navigation
        ["AppTitle"] = "DM Deleter",
        ["AppSubtitle"] = "DiscordManager v1.0.0",
        ["MenuSectionMain"] = "MAIN MENU",
        ["MenuSectionSystem"] = "SYSTEM",
        ["NavDashboard"] = "Dashboard",
        ["NavDmCleaner"] = "DM Channels",
        ["NavGroupDms"] = "Group DMs",
        ["NavMyGroups"] = "My Groups",
        ["NavFriends"] = "Friends",
        ["NavFriendRequests"] = "Requests",
        ["NavBlocked"] = "Blocked",
        ["NavGuilds"] = "Servers",
        ["NavArchive"] = "Archive",
        ["NavSessions"] = "Sessions",
        ["NavSettings"] = "Settings",
        ["NavLogout"] = "Sign Out",
        ["LangSwitchTooltip"] = "Switch Language (Turkish / English)",
        ["LangBadge"] = "EN",
        ["ConnectedStatus"] = "Connected",
        ["DisconnectedStatus"] = "Disconnected",
        ["AuthRequiredTitle"] = "Authentication Required",
        ["AuthRequiredDesc"] = "Please sign in with your Discord token to use this module.",
        ["GoToDashboard"] = "Go to Sign In",
        ["Refresh"] = "Refresh",
        ["Search"] = "Search...",
        ["Cancel"] = "Cancel",
        ["Stop"] = "Stop",
        ["Confirm"] = "Confirm",
        ["Close"] = "Close",
        ["Success"] = "Success",
        ["Error"] = "Error",
        ["Warning"] = "Warning",
        ["Loading"] = "Loading...",

        // Login Screen
        ["LoginSubtitle"] = "Sign in with your token",
        ["LoginSecurityNotice"] = "Your token is stored locally with DPAPI encryption only.",
        ["LoginTokenLabel"] = "Discord Token",
        ["TokenPlaceholder"] = "Paste your token here...",
        ["RememberMeLabel"] = "Remember Me (DPAPI Encrypted)",
        ["LoginButton"] = "Sign In",
        ["HowToGetTokenTitle"] = "HOW TO GET YOUR TOKEN?",
        ["HowToStep1"] = "Open Discord in your web browser",
        ["HowToStep2"] = "Press F12 to open Developer Tools",
        ["HowToStep3"] = "Switch to the Network tab",
        ["HowToStep4"] = "Click on any API request",
        ["HowToStep5"] = "Copy the Authorization header value",

        // Right Profile Sidebar
        ["ProfileAccountInfoHeader"] = "ACCOUNT INFO",
        ["ProfileCreatedHeader"] = "ACCOUNT CREATED",
        ["ProfileIdLabel"] = "ID",
        ["ProfileEmailLabel"] = "Email",
        ["ProfilePhoneLabel"] = "Phone",
        ["ProfileVerifiedLabel"] = "Verified",
        ["ProfileLocaleLabel"] = "Locale",
        ["ProfileAgeLabel"] = "Account Age",
        ["PhoneLinked"] = "Linked ✓",
        ["PhoneNotLinked"] = "Not Linked",
        ["VerifiedYes"] = "Yes",
        ["VerifiedNo"] = "No",
        ["MfaActive"] = "Active",
        ["MfaInactive"] = "Inactive",
        ["NitroBadge"] = "Nitro",
        ["TwoFaBadge"] = "2FA",

        // Dashboard
        ["WelcomeBack"] = "Welcome back",
        ["StatsSectionTitle"] = "STATISTICS",
        ["AccountSummaryTitle"] = "ACCOUNT SUMMARY",
        ["AccountIdLabel"] = "Account ID",
        ["AccountAgeLabel"] = "Account Age",
        ["TwoFaLabel"] = "2FA",
        ["PhoneLabel"] = "Phone",
        ["QuickActionsTitle"] = "QUICK ACTIONS",
        ["QuickActionDeleteTitle"] = "Delete DM Messages",
        ["QuickActionDeleteDesc"] = "Select your channels and clean your messages",
        ["QuickActionArchiveTitle"] = "Archive Messages",
        ["QuickActionArchiveDesc"] = "Save complete DM history to local SQLite database",
        ["QuickActionMyGroupsTitle"] = "Manage My Groups",
        ["QuickActionMyGroupsDesc"] = "Rename and manage members in Group DMs you own",
        ["DashboardHeader"] = "Dashboard",
        ["DashboardSubheader"] = "Live metrics and quick management actions for your Discord account.",
        ["LogoutButton"] = "Sign Out",
        ["ClearSavedTokenButton"] = "Clear Token & Sign Out",
        ["RefreshStatsButton"] = "Refresh",
        ["ValidatingToken"] = "Validating token...",
        ["LoginSuccess"] = "Successfully signed in as {0}",
        ["LoginFailed"] = "Sign-in failed: {0}",
        ["TokenEmptyError"] = "Please enter a valid Discord token.",
        ["LoggedOutMessage"] = "Signed out.",
        ["SavedTokenCleared"] = "Encrypted saved token cleared and signed out.",
        ["SavedTokenLoaded"] = "Loaded encrypted saved token, validating...",
        ["StatTotalDms"] = "DM Channels",
        ["StatGroupDms"] = "Group DMs",
        ["StatFriends"] = "Friends",
        ["StatBlocked"] = "Blocked",
        ["StatArchived"] = "Archived Messages",

        // Auto DM Deleter
        ["DmCleanerHeader"] = "DM Channels",
        ["DmCleanerSubheader"] = "Delete your own messages from open DM and Group DM channels with configurable delay and rate-limit protection.",
        ["DmSearchPlaceholder"] = "Search by username, group name, or channel ID...",
        ["SelectAll"] = "Select All",
        ["ClearSelection"] = "Clear Selection",
        ["StartBatchDelete"] = "Clean Selected",
        ["DeleteSingleTooltip"] = "Clean my messages in this channel",
        ["StopOperation"] = "Stop Task",
        ["ClearConsole"] = "Clear Log",
        ["ConsoleTitle"] = "Live Operation Console",
        ["DeletedCounterLabel"] = "Deleted",
        ["ScannedCounterLabel"] = "Scanned",
        ["SelectedCounterLabel"] = "Selected Channels",
        ["WhitelistedBadge"] = "EXCLUDED",
        ["CurrentDelayLabel"] = "Delay",
        ["DmNoChannels"] = "No DM channels found.",
        ["DmSelectAtLeastOne"] = "Please select at least one channel to clean.",
        ["DmConfirmTitle"] = "Confirm Message Deletion",
        ["DmConfirmMessage"] = "All of your own messages in {0} channel(s) will be permanently deleted. This action cannot be undone. Continue?",
        ["LogStartBatch"] = "[STARTED] Starting cleanup for {0} channel(s) (Delay: {1} ms)...",
        ["LogSkippingWhitelist"] = "[SKIPPED] '{0}' ({1}) is protected by the exclusion list.",
        ["LogScanningChannel"] = "[SCANNING] Scanning channel '{0}' ({1})...",
        ["LogPageFetched"] = "[PAGE] Fetched {0} messages, deletable messages found: {1}.",
        ["LogDeletedMessage"] = "[DELETED] #{0} • Channel: {1} • Message ID: {2}",
        ["LogDeleteFailed"] = "[WARN] Failed to delete message ({0}): {1}",
        ["LogRateLimit"] = "[RATE LIMIT] Discord returned 429. Waiting {0:F2}s...",
        ["LogChannelDone"] = "[DONE] Channel '{0}' finished — {1} message(s) deleted.",
        ["LogBatchComplete"] = "[COMPLETED] Cleanup finished. Total deleted: {0} message(s).",
        ["LogCancelled"] = "[STOPPED] Operation cancelled by user. Deleted so far: {0}",
        ["LogError"] = "[ERROR] {0}",
        ["StatusIdle"] = "Ready",
        ["StatusRunning"] = "Running: {0}",
        ["StatusStopping"] = "Stopping...",
        ["StatusDone"] = "Finished ({0} deleted)",

        // Group DM Manager & My Groups
        ["GroupDmHeader"] = "Group DMs",
        ["GroupDmSubheader"] = "Inspect all Group DM channels you belong to, rename groups, kick members, or leave groups.",
        ["MyGroupsHeader"] = "My Groups",
        ["MyGroupsSubheader"] = "Group DMs owned by your account — rename groups and manage members directly.",
        ["NoOwnedGroupsFound"] = "You do not own any Group DMs.",
        ["GroupSearchPlaceholder"] = "Search by group name or ID...",
        ["OwnerBadge"] = "OWNER",
        ["MemberCountFormat"] = "{0} Members",
        ["MembersTitle"] = "Group Members",
        ["RenameGroupLabel"] = "Rename Group",
        ["RenamePlaceholder"] = "New group name...",
        ["RenameButton"] = "Rename",
        ["LeaveGroupButton"] = "Leave Group",
        ["KickButton"] = "Kick",
        ["SelectGroupPrompt"] = "Select a Group DM from the left list to view details.",
        ["NoGroupsFound"] = "No Group DMs found.",
        ["GroupOwnerOnlyNote"] = "Only the group owner can kick members or rename the group.",
        ["GroupRenamedSuccess"] = "Group renamed to '{0}'.",
        ["GroupLeftSuccess"] = "Left group '{0}'.",
        ["MemberKickedSuccess"] = "Kicked '{0}' from the group.",
        ["LeaveGroupConfirmTitle"] = "Leave Group DM",
        ["LeaveGroupConfirmMsg"] = "Are you sure you want to leave '{0}'?",
        ["KickMemberConfirmTitle"] = "Kick Member",
        ["KickMemberConfirmMsg"] = "Remove '{0}' from this Group DM?",

        // Friends Manager
        ["FriendsHeader"] = "Friends",
        ["FriendsSubheader"] = "Search friends, open/create DMs instantly, remove friends, or block users.",
        ["FriendsSearchPlaceholder"] = "Search by username, display name, or ID...",
        ["OpenDmButton"] = "Open DM",
        ["RemoveFriendButton"] = "Remove",
        ["BlockButton"] = "Block",
        ["NoFriendsFound"] = "No friends found.",
        ["DmOpenedSuccess"] = "Opened DM channel with '{0}' (ID: {1}).",
        ["FriendRemovedSuccess"] = "Removed '{0}' from friends.",
        ["UserBlockedSuccess"] = "Blocked '{0}'.",
        ["RemoveFriendConfirmTitle"] = "Remove Friend",
        ["RemoveFriendConfirmMsg"] = "Remove '{0}' from your friends list?",
        ["BlockUserConfirmTitle"] = "Block User",
        ["BlockUserConfirmMsg"] = "Are you sure you want to block '{0}'?",

        // Blocked Users Manager
        ["BlockedHeader"] = "Blocked Users",
        ["BlockedSubheader"] = "View all blocked accounts and unblock individually or in a single batch.",
        ["BlockedSearchPlaceholder"] = "Search blocked users...",
        ["UnblockButton"] = "Unblock",
        ["UnblockAllButton"] = "Unblock All",
        ["NoBlockedFound"] = "No blocked users found.",
        ["UnblockSuccess"] = "Unblocked '{0}'.",
        ["UnblockAllConfirmTitle"] = "Unblock All Users",
        ["UnblockAllConfirmMsg"] = "All {0} blocked user(s) will be unblocked. Do you want to continue?",
        ["UnblockAllProgress"] = "Unblocking ({0}/{1}): {2}",
        ["UnblockAllDone"] = "Successfully unblocked {0} user(s).",

        // Local Message Archiver
        ["ArchiveHeader"] = "Archive",
        ["ArchiveSubheader"] = "Back up full DM and Group DM chat history into local SQLite (archive.db) and browse offline.",
        ["ArchiveTabBackup"] = "Backup (Live)",
        ["ArchiveTabReader"] = "Offline Archive Reader",
        ["StartBackupButton"] = "Backup Selected",
        ["StopBackupButton"] = "Stop Backup",
        ["ArchiveChannelFilter"] = "Channel Filter",
        ["AllChannelsOption"] = "All Archived Channels",
        ["ArchiveKeywordPlaceholder"] = "Search message content, author, or attachment URL...",
        ["SearchArchiveButton"] = "Search",
        ["ExportJsonButton"] = "Export JSON",
        ["ExportTxtButton"] = "Export TXT",
        ["DeleteArchiveButton"] = "Delete Channel Archive",
        ["ArchivedCountLabel"] = "Total Archived Messages",
        ["BackupLogTitle"] = "Backup Console",
        ["ArchiveNoResults"] = "No archived messages matched your filter.",
        ["ArchiveBackupStarted"] = "[BACKUP] Starting backup for {0} channel(s)...",
        ["ArchiveChannelProgress"] = "[BACKUP] '{0}': saved {1} messages...",
        ["ArchiveChannelCompleted"] = "[DONE] '{0}': saved {1} messages to SQLite.",
        ["ArchiveBackupDone"] = "[COMPLETED] Backup finished. Total archived: {0} messages.",
        ["ArchiveExportSuccess"] = "Exported {0} messages to {1}",
        ["ArchiveChannelDeleted"] = "Deleted local archive for '{0}'.",
        ["ArchiveSelectAtLeastOne"] = "Please select at least one channel to back up.",
        ["AttachmentsLabel"] = "Attachments",

        // Settings
        ["SettingsHeader"] = "Settings",
        ["SettingsSubheader"] = "Manage deletion delay, exclusion list, encrypted token storage, and app language.",
        ["DelayCardTitle"] = "Deletion Settings",
        ["DelayCardDesc"] = "Delay between each message deletion request (500ms – 5000ms).",
        ["DelayMsUnit"] = "ms",
        ["WhitelistCardTitle"] = "Exclusion List",
        ["WhitelistCardDesc"] = "These users and channels are protected from bulk deletion (and optionally hidden from all lists).",
        ["HideWhitelistedToggle"] = "Hide excluded users/channels in all lists",
        ["WhitelistIdPlaceholder"] = "User or Channel ID (17-19 digits)",
        ["WhitelistLabelPlaceholder"] = "Label (optional)",
        ["WhitelistKindChannel"] = "Channel ID",
        ["WhitelistKindUser"] = "User ID",
        ["AddWhitelistButton"] = "+ Add",
        ["RemoveButton"] = "Remove",
        ["WhitelistEmpty"] = "List is empty",
        ["WhitelistAdded"] = "Added to exclusion list: {0}",
        ["WhitelistInvalidId"] = "Please enter a valid numeric ID (17-19 digits).",
        ["WhitelistDuplicate"] = "This ID is already in the exclusion list.",
        ["TokenManagementTitle"] = "Token Management",
        ["TokenSavedTitle"] = "Token Saved",
        ["TokenNotSavedTitle"] = "No Saved Token (Session Only)",
        ["SaveSettingsButton"] = "Save Settings",
        ["LanguageCardTitle"] = "Application Language / Dil",
        ["LanguageCardDesc"] = "Switching language updates the entire UI immediately without restarting.",
        ["TurkishOption"] = "Türkçe (TR)",
        ["EnglishOption"] = "English (EN)",
        ["AboutSectionTitle"] = "ABOUT",
        ["AboutVersionLabel"] = "Version",
        ["AboutApiLabel"] = "Discord API",
        ["AboutPlatformLabel"] = "Platform",
        ["AboutDataDirLabel"] = "Local Data",
        ["OpenDataFolderButton"] = "Open Data Folder",
        ["SettingsSavedToast"] = "Settings saved.",

        // Friend Requests Module
        ["FriendRequestsHeader"] = "Friend Requests",
        ["FriendRequestsSubheader"] = "Accept or decline incoming friend requests, or cancel outgoing requests in bulk.",
        ["IncomingTabTitle"] = "Incoming Requests",
        ["OutgoingTabTitle"] = "Outgoing Requests",
        ["AcceptButton"] = "Accept",
        ["DeclineButton"] = "Decline",
        ["CancelRequestButton"] = "Cancel",
        ["AcceptAllButton"] = "Accept All",
        ["CancelAllOutgoingButton"] = "Cancel All Outgoing",
        ["NoIncomingRequests"] = "No incoming friend requests.",
        ["NoOutgoingRequests"] = "No outgoing friend requests.",
        ["RequestAcceptedSuccess"] = "Accepted friend request from '{0}'.",
        ["RequestDeclinedSuccess"] = "Declined/cancelled request for '{0}'.",
        ["RequestsBatchConfirmTitle"] = "Batch Request Action",
        ["AcceptAllConfirmMsg"] = "All {0} incoming friend request(s) will be accepted. Continue?",
        ["CancelAllOutgoingConfirmMsg"] = "All {0} outgoing friend request(s) will be cancelled. Continue?",
        ["RequestsBatchProgress"] = "Processing ({0}/{1}): {2}",
        ["RequestsBatchDone"] = "Successfully processed {0} request(s).",

        // Guilds (Server) Manager Module
        ["GuildsHeader"] = "Server Manager",
        ["GuildsSubheader"] = "Browse your Discord servers, leave in bulk, or clean your own messages in server channels.",
        ["GuildSearchPlaceholder"] = "Search by server name or ID...",
        ["LeaveGuildButton"] = "Leave",
        ["LeaveSelectedGuildsButton"] = "Leave Selected",
        ["GuildOwnerProtectedNote"] = "Servers you own cannot be left directly for safety.",
        ["NoGuildsFound"] = "No servers found.",
        ["GuildChannelsTitle"] = "Server Channels & Message Cleaner",
        ["SelectGuildPrompt"] = "Select a server on the left to inspect its text channels.",
        ["LoadChannelsButton"] = "Load Channels",
        ["CleanSelectedChannelButton"] = "Clean Selected Channel",
        ["LeaveGuildConfirmTitle"] = "Leave Server",
        ["LeaveGuildConfirmMsg"] = "Are you sure you want to leave {0} server(s)?",
        ["GuildLeftSuccess"] = "Left server '{0}'.",
        ["GuildLeaveBatchDone"] = "Successfully left {0} server(s).",
        ["GuildChannelCleanConfirmMsg"] = "All of your own messages in #{1} ({0}) will be permanently deleted. Continue?",
        ["NoTextChannelsFound"] = "No accessible text channels found in this server.",
        ["WhitelistKindServer"] = "Server ID",

        // Multi-Account Switcher
        ["SwitchAccountTooltip"] = "Switch Account / Add Account",
        ["SavedAccountsTitle"] = "SAVED ACCOUNTS (DPAPI ENCRYPTED)",
        ["AddAccountButton"] = "+ Add New Account",
        ["AddAccountDialogTitle"] = "Add New Discord Account",
        ["AddAccountDialogDesc"] = "Paste your Discord token below. It will be validated and saved encrypted via Windows DPAPI.",
        ["SwitchingAccountStatus"] = "Switching account to {0}...",
        ["ActiveAccountBadge"] = "ACTIVE",
        ["RemoveAccountTooltip"] = "Remove from saved accounts",
        ["SavedAccountsQuickLogin"] = "QUICK SIGN-IN WITH SAVED ACCOUNTS",
        ["StatGuilds"] = "Servers",
        ["StatPendingRequests"] = "Pending Requests",
        ["QuickActionGuildsTitle"] = "Manage Servers",
        ["QuickActionGuildsDesc"] = "Leave servers in bulk or clean your messages in server channels",

        // Friend Profile Inspector
        ["InspectProfileTooltip"] = "Inspect profile",
        ["ProfileInspectorBio"] = "ABOUT ME",
        ["ProfileInspectorNoBio"] = "No bio set.",
        ["ProfileInspectorBadges"] = "BADGES",
        ["ProfileInspectorConnections"] = "CONNECTED ACCOUNTS",
        ["ProfileInspectorMutualGuilds"] = "MUTUAL SERVERS",
        ["ProfileInspectorMutualFriends"] = "Mutual Friends",
        ["ProfileInspectorMutualGuildsCount"] = "Mutual Servers",
        ["ProfileInspectorNitroSince"] = "Nitro Since",
        ["ProfileInspectorCopyId"] = "Copy ID",
        ["ProfileInspectorIdCopied"] = "User ID copied to clipboard: {0}",
        ["ProfileInspectorLoading"] = "Loading detailed profile...",

        // Sessions & Device Security Module
        ["SessionsHeader"] = "Active Sessions & Device Security",
        ["SessionsSubheader"] = "Inspect every device, platform, and location currently signed into your Discord account and revoke suspicious sessions.",
        ["SessionsSearchPlaceholder"] = "Search by OS, platform, or location...",
        ["StatActiveSessions"] = "Active Sessions",
        ["StatUniqueLocations"] = "Unique Locations",
        ["StatSecurity2FA"] = "2FA Protection",
        ["SessionMostRecentBadge"] = "MOST RECENT",
        ["LogoutSessionButton"] = "Log Out",
        ["LogoutAllOtherSessionsButton"] = "Log Out All Other Devices",
        ["NoSessionsFound"] = "No active sessions found.",
        ["SessionLocationLabel"] = "Location",
        ["SessionLastSeenLabel"] = "Last Active",
        ["SessionLogoutConfirmTitle"] = "Revoke Session",
        ["SessionLogoutConfirmMsg"] = "Terminate the session on '{0}' ({1})?",
        ["SessionLogoutAllConfirmMsg"] = "All {0} other session(s) except the most recent device will be logged out. Continue?",
        ["SessionLogoutSuccess"] = "Session terminated successfully.",
        ["SessionLogoutAllSuccess"] = "Successfully logged out {0} other session(s).",
        ["SessionVerifyTitle"] = "Discord Security Verification",
        ["SessionVerifyPasswordDesc"] = "Discord requires your account password to revoke this session.",
        ["SessionVerifyMfaDesc"] = "Discord requires security verification. Enter your account password or 6-digit 2FA (TOTP) code.",
        ["SessionPasswordPlaceholder"] = "Discord account password...",
        ["SessionTotpPlaceholder"] = "6-digit 2FA code (optional, instead of password)",
        ["SessionVerifyFailed"] = "Verification failed: {0}",
        ["FilterAll"] = "All",
        ["FilterDesktop"] = "Desktop",
        ["FilterMobile"] = "Mobile",
        ["FilterBrowser"] = "Browser"
    };

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler? LanguageChanged;

    public string CurrentLanguage => _currentLanguage;
    public bool IsTurkish => _currentLanguage.StartsWith("tr", StringComparison.OrdinalIgnoreCase);
    public bool IsEnglish => !IsTurkish;

    public string this[string key] => Get(key);

    public string Get(string key)
    {
        var dict = IsTurkish ? Tr : En;
        if (dict.TryGetValue(key, out var value))
            return value;
        if (En.TryGetValue(key, out var fallback))
            return fallback;
        return key;
    }

    public string Format(string key, params object[] args) => string.Format(Get(key), args);

    public void SetLanguage(string languageCode)
    {
        var normalized = languageCode.StartsWith("en", StringComparison.OrdinalIgnoreCase)
            ? "en-US"
            : "tr-TR";

        if (string.Equals(_currentLanguage, normalized, StringComparison.OrdinalIgnoreCase))
            return;

        _currentLanguage = normalized;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ToggleLanguage() => SetLanguage(IsTurkish ? "en-US" : "tr-TR");

    // Navigation & Chrome
    public string AppTitle => Get("AppTitle");
    public string AppSubtitle => Get("AppSubtitle");
    public string MenuSectionMain => Get("MenuSectionMain");
    public string MenuSectionSystem => Get("MenuSectionSystem");
    public string NavDashboard => Get("NavDashboard");
    public string NavDmCleaner => Get("NavDmCleaner");
    public string NavGroupDms => Get("NavGroupDms");
    public string NavMyGroups => Get("NavMyGroups");
    public string NavFriends => Get("NavFriends");
    public string NavFriendRequests => Get("NavFriendRequests");
    public string NavBlocked => Get("NavBlocked");
    public string NavGuilds => Get("NavGuilds");
    public string NavArchive => Get("NavArchive");
    public string NavSessions => Get("NavSessions");
    public string NavSettings => Get("NavSettings");
    public string NavLogout => Get("NavLogout");
    public string LangSwitchTooltip => Get("LangSwitchTooltip");
    public string LangBadge => Get("LangBadge");
    public string ConnectedStatus => Get("ConnectedStatus");
    public string DisconnectedStatus => Get("DisconnectedStatus");
    public string AuthRequiredTitle => Get("AuthRequiredTitle");
    public string AuthRequiredDesc => Get("AuthRequiredDesc");
    public string GoToDashboard => Get("GoToDashboard");
    public string Refresh => Get("Refresh");
    public string Search => Get("Search");
    public string Cancel => Get("Cancel");
    public string Stop => Get("Stop");
    public string Confirm => Get("Confirm");
    public string Close => Get("Close");
    public string Loading => Get("Loading");

    // Login Screen
    public string LoginSubtitle => Get("LoginSubtitle");
    public string LoginSecurityNotice => Get("LoginSecurityNotice");
    public string LoginTokenLabel => Get("LoginTokenLabel");
    public string TokenPlaceholder => Get("TokenPlaceholder");
    public string RememberMeLabel => Get("RememberMeLabel");
    public string LoginButton => Get("LoginButton");
    public string HowToGetTokenTitle => Get("HowToGetTokenTitle");
    public string HowToStep1 => Get("HowToStep1");
    public string HowToStep2 => Get("HowToStep2");
    public string HowToStep3 => Get("HowToStep3");
    public string HowToStep4 => Get("HowToStep4");
    public string HowToStep5 => Get("HowToStep5");

    // Right Profile Panel
    public string ProfileAccountInfoHeader => Get("ProfileAccountInfoHeader");
    public string ProfileCreatedHeader => Get("ProfileCreatedHeader");
    public string ProfileIdLabel => Get("ProfileIdLabel");
    public string ProfileEmailLabel => Get("ProfileEmailLabel");
    public string ProfilePhoneLabel => Get("ProfilePhoneLabel");
    public string ProfileVerifiedLabel => Get("ProfileVerifiedLabel");
    public string ProfileLocaleLabel => Get("ProfileLocaleLabel");
    public string ProfileAgeLabel => Get("ProfileAgeLabel");
    public string NitroBadge => Get("NitroBadge");
    public string TwoFaBadge => Get("TwoFaBadge");

    // Dashboard
    public string WelcomeBack => Get("WelcomeBack");
    public string StatsSectionTitle => Get("StatsSectionTitle");
    public string AccountSummaryTitle => Get("AccountSummaryTitle");
    public string AccountIdLabel => Get("AccountIdLabel");
    public string AccountAgeLabel => Get("AccountAgeLabel");
    public string TwoFaLabel => Get("TwoFaLabel");
    public string PhoneLabel => Get("PhoneLabel");
    public string QuickActionsTitle => Get("QuickActionsTitle");
    public string QuickActionDeleteTitle => Get("QuickActionDeleteTitle");
    public string QuickActionDeleteDesc => Get("QuickActionDeleteDesc");
    public string QuickActionArchiveTitle => Get("QuickActionArchiveTitle");
    public string QuickActionArchiveDesc => Get("QuickActionArchiveDesc");
    public string QuickActionMyGroupsTitle => Get("QuickActionMyGroupsTitle");
    public string QuickActionMyGroupsDesc => Get("QuickActionMyGroupsDesc");
    public string DashboardHeader => Get("DashboardHeader");
    public string DashboardSubheader => Get("DashboardSubheader");
    public string LogoutButton => Get("LogoutButton");
    public string ClearSavedTokenButton => Get("ClearSavedTokenButton");
    public string RefreshStatsButton => Get("RefreshStatsButton");
    public string StatTotalDms => Get("StatTotalDms");
    public string StatGroupDms => Get("StatGroupDms");
    public string StatFriends => Get("StatFriends");
    public string StatBlocked => Get("StatBlocked");
    public string StatArchived => Get("StatArchived");

    // DM Cleaner
    public string DmCleanerHeader => Get("DmCleanerHeader");
    public string DmCleanerSubheader => Get("DmCleanerSubheader");
    public string DmSearchPlaceholder => Get("DmSearchPlaceholder");
    public string SelectAll => Get("SelectAll");
    public string ClearSelection => Get("ClearSelection");
    public string StartBatchDelete => Get("StartBatchDelete");
    public string DeleteSingleTooltip => Get("DeleteSingleTooltip");
    public string StopOperation => Get("StopOperation");
    public string ClearConsole => Get("ClearConsole");
    public string ConsoleTitle => Get("ConsoleTitle");
    public string DeletedCounterLabel => Get("DeletedCounterLabel");
    public string ScannedCounterLabel => Get("ScannedCounterLabel");
    public string SelectedCounterLabel => Get("SelectedCounterLabel");
    public string WhitelistedBadge => Get("WhitelistedBadge");
    public string CurrentDelayLabel => Get("CurrentDelayLabel");
    public string DmNoChannels => Get("DmNoChannels");

    // Group DMs & My Groups
    public string GroupDmHeader => Get("GroupDmHeader");
    public string GroupDmSubheader => Get("GroupDmSubheader");
    public string MyGroupsHeader => Get("MyGroupsHeader");
    public string MyGroupsSubheader => Get("MyGroupsSubheader");
    public string NoOwnedGroupsFound => Get("NoOwnedGroupsFound");
    public string GroupSearchPlaceholder => Get("GroupSearchPlaceholder");
    public string OwnerBadge => Get("OwnerBadge");
    public string MembersTitle => Get("MembersTitle");
    public string RenameGroupLabel => Get("RenameGroupLabel");
    public string RenamePlaceholder => Get("RenamePlaceholder");
    public string RenameButton => Get("RenameButton");
    public string LeaveGroupButton => Get("LeaveGroupButton");
    public string KickButton => Get("KickButton");
    public string SelectGroupPrompt => Get("SelectGroupPrompt");
    public string NoGroupsFound => Get("NoGroupsFound");
    public string GroupOwnerOnlyNote => Get("GroupOwnerOnlyNote");

    // Friends
    public string FriendsHeader => Get("FriendsHeader");
    public string FriendsSubheader => Get("FriendsSubheader");
    public string FriendsSearchPlaceholder => Get("FriendsSearchPlaceholder");
    public string OpenDmButton => Get("OpenDmButton");
    public string RemoveFriendButton => Get("RemoveFriendButton");
    public string BlockButton => Get("BlockButton");
    public string NoFriendsFound => Get("NoFriendsFound");

    // Blocked Users
    public string BlockedHeader => Get("BlockedHeader");
    public string BlockedSubheader => Get("BlockedSubheader");
    public string BlockedSearchPlaceholder => Get("BlockedSearchPlaceholder");
    public string UnblockButton => Get("UnblockButton");
    public string UnblockAllButton => Get("UnblockAllButton");
    public string NoBlockedFound => Get("NoBlockedFound");

    // Archive
    public string ArchiveHeader => Get("ArchiveHeader");
    public string ArchiveSubheader => Get("ArchiveSubheader");
    public string ArchiveTabBackup => Get("ArchiveTabBackup");
    public string ArchiveTabReader => Get("ArchiveTabReader");
    public string StartBackupButton => Get("StartBackupButton");
    public string StopBackupButton => Get("StopBackupButton");
    public string ArchiveChannelFilter => Get("ArchiveChannelFilter");
    public string AllChannelsOption => Get("AllChannelsOption");
    public string ArchiveKeywordPlaceholder => Get("ArchiveKeywordPlaceholder");
    public string SearchArchiveButton => Get("SearchArchiveButton");
    public string ExportJsonButton => Get("ExportJsonButton");
    public string ExportTxtButton => Get("ExportTxtButton");
    public string DeleteArchiveButton => Get("DeleteArchiveButton");
    public string ArchivedCountLabel => Get("ArchivedCountLabel");
    public string BackupLogTitle => Get("BackupLogTitle");
    public string ArchiveNoResults => Get("ArchiveNoResults");
    public string AttachmentsLabel => Get("AttachmentsLabel");

    // Settings
    public string SettingsHeader => Get("SettingsHeader");
    public string SettingsSubheader => Get("SettingsSubheader");
    public string DelayCardTitle => Get("DelayCardTitle");
    public string DelayCardDesc => Get("DelayCardDesc");
    public string DelayMsUnit => Get("DelayMsUnit");
    public string WhitelistCardTitle => Get("WhitelistCardTitle");
    public string WhitelistCardDesc => Get("WhitelistCardDesc");
    public string HideWhitelistedToggle => Get("HideWhitelistedToggle");
    public string WhitelistIdPlaceholder => Get("WhitelistIdPlaceholder");
    public string WhitelistLabelPlaceholder => Get("WhitelistLabelPlaceholder");
    public string WhitelistKindChannel => Get("WhitelistKindChannel");
    public string WhitelistKindUser => Get("WhitelistKindUser");
    public string AddWhitelistButton => Get("AddWhitelistButton");
    public string RemoveButton => Get("RemoveButton");
    public string WhitelistEmpty => Get("WhitelistEmpty");
    public string TokenManagementTitle => Get("TokenManagementTitle");
    public string SaveSettingsButton => Get("SaveSettingsButton");
    public string LanguageCardTitle => Get("LanguageCardTitle");
    public string LanguageCardDesc => Get("LanguageCardDesc");
    public string TurkishOption => Get("TurkishOption");
    public string EnglishOption => Get("EnglishOption");
    public string AboutSectionTitle => Get("AboutSectionTitle");
    public string AboutVersionLabel => Get("AboutVersionLabel");
    public string AboutApiLabel => Get("AboutApiLabel");
    public string AboutPlatformLabel => Get("AboutPlatformLabel");
    public string AboutDataDirLabel => Get("AboutDataDirLabel");
    public string OpenDataFolderButton => Get("OpenDataFolderButton");

    // Friend Requests
    public string FriendRequestsHeader => Get("FriendRequestsHeader");
    public string FriendRequestsSubheader => Get("FriendRequestsSubheader");
    public string IncomingTabTitle => Get("IncomingTabTitle");
    public string OutgoingTabTitle => Get("OutgoingTabTitle");
    public string AcceptButton => Get("AcceptButton");
    public string DeclineButton => Get("DeclineButton");
    public string CancelRequestButton => Get("CancelRequestButton");
    public string AcceptAllButton => Get("AcceptAllButton");
    public string CancelAllOutgoingButton => Get("CancelAllOutgoingButton");
    public string NoIncomingRequests => Get("NoIncomingRequests");
    public string NoOutgoingRequests => Get("NoOutgoingRequests");

    // Guilds
    public string GuildsHeader => Get("GuildsHeader");
    public string GuildsSubheader => Get("GuildsSubheader");
    public string GuildSearchPlaceholder => Get("GuildSearchPlaceholder");
    public string LeaveGuildButton => Get("LeaveGuildButton");
    public string LeaveSelectedGuildsButton => Get("LeaveSelectedGuildsButton");
    public string GuildOwnerProtectedNote => Get("GuildOwnerProtectedNote");
    public string NoGuildsFound => Get("NoGuildsFound");
    public string GuildChannelsTitle => Get("GuildChannelsTitle");
    public string SelectGuildPrompt => Get("SelectGuildPrompt");
    public string LoadChannelsButton => Get("LoadChannelsButton");
    public string CleanSelectedChannelButton => Get("CleanSelectedChannelButton");
    public string NoTextChannelsFound => Get("NoTextChannelsFound");
    public string WhitelistKindServer => Get("WhitelistKindServer");

    // Multi-Account Switcher
    public string SwitchAccountTooltip => Get("SwitchAccountTooltip");
    public string SavedAccountsTitle => Get("SavedAccountsTitle");
    public string AddAccountButton => Get("AddAccountButton");
    public string ActiveAccountBadge => Get("ActiveAccountBadge");
    public string RemoveAccountTooltip => Get("RemoveAccountTooltip");
    public string SavedAccountsQuickLogin => Get("SavedAccountsQuickLogin");
    public string StatGuilds => Get("StatGuilds");
    public string StatPendingRequests => Get("StatPendingRequests");
    public string QuickActionGuildsTitle => Get("QuickActionGuildsTitle");
    public string QuickActionGuildsDesc => Get("QuickActionGuildsDesc");

    // Friend Profile Inspector
    public string InspectProfileTooltip => Get("InspectProfileTooltip");
    public string ProfileInspectorBio => Get("ProfileInspectorBio");
    public string ProfileInspectorNoBio => Get("ProfileInspectorNoBio");
    public string ProfileInspectorBadges => Get("ProfileInspectorBadges");
    public string ProfileInspectorConnections => Get("ProfileInspectorConnections");
    public string ProfileInspectorMutualGuilds => Get("ProfileInspectorMutualGuilds");
    public string ProfileInspectorMutualFriends => Get("ProfileInspectorMutualFriends");
    public string ProfileInspectorMutualGuildsCount => Get("ProfileInspectorMutualGuildsCount");
    public string ProfileInspectorNitroSince => Get("ProfileInspectorNitroSince");
    public string ProfileInspectorCopyId => Get("ProfileInspectorCopyId");
    public string ProfileInspectorLoading => Get("ProfileInspectorLoading");

    // Sessions & Device Security
    public string SessionsHeader => Get("SessionsHeader");
    public string SessionsSubheader => Get("SessionsSubheader");
    public string SessionsSearchPlaceholder => Get("SessionsSearchPlaceholder");
    public string StatActiveSessions => Get("StatActiveSessions");
    public string StatUniqueLocations => Get("StatUniqueLocations");
    public string StatSecurity2FA => Get("StatSecurity2FA");
    public string SessionMostRecentBadge => Get("SessionMostRecentBadge");
    public string LogoutSessionButton => Get("LogoutSessionButton");
    public string LogoutAllOtherSessionsButton => Get("LogoutAllOtherSessionsButton");
    public string NoSessionsFound => Get("NoSessionsFound");
    public string SessionLocationLabel => Get("SessionLocationLabel");
    public string SessionLastSeenLabel => Get("SessionLastSeenLabel");
    public string FilterAll => Get("FilterAll");
    public string FilterDesktop => Get("FilterDesktop");
    public string FilterMobile => Get("FilterMobile");
    public string FilterBrowser => Get("FilterBrowser");
}
