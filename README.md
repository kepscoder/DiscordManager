<div align="center">

<img src="DiscordManager/Assets/app_logo.png" width="88" height="88" alt="DM Deleter Logo" />

# DiscordManager (DM Deleter)

**Modern WinUI 3 + .NET 8 Discord Hesap, DM Temizleme, Mesaj Arşivleme & Oturum Güvenliği Masaüstü Uygulaması**

*Modern Windows 10/11 desktop manager built with WinUI 3, .NET 8 (C# 12 / MVVM), SQLite archiving, DPAPI encrypted local token storage, and instant Turkish/English switching.*

<br />

[![Son Sürüm](https://img.shields.io/github/v/release/kepscoder/DiscordManager?style=for-the-badge&label=S%C3%BCr%C3%BCm&color=5865F2)](https://github.com/kepscoder/DiscordManager/releases/latest)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20(x64)-0078D4?style=for-the-badge&logo=windows)](https://github.com/kepscoder/DiscordManager/releases/latest)
[![Framework](https://img.shields.io/badge/.NET%208-WinUI%203%20%7C%20C%23%2012-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com)
[![Storage](https://img.shields.io/badge/Depolama-SQLite%20%2B%20DPAPI-10B981?style=for-the-badge)](https://github.com/kepscoder/DiscordManager)
[![License](https://img.shields.io/badge/Lisans-MIT-F59E0B?style=for-the-badge)](LICENSE)

<br />

<h3>
  <a href="https://github.com/kepscoder/DiscordManager/releases/latest">
    ⬇️ Son Sürümü İndir (DiscordManager v1.0.0 — Windows x64)
  </a>
</h3>

</div>

---

## Ekran Görüntüleri

> *Gizlilik amacıyla ekran görüntülerindeki hesap bilgileri, kullanıcı adları, avatarlar, ID'ler ve konumlar bulanıklaştırılmıştır.*

<div align="center">
  <p><b>Dashboard & Hesap Özeti</b></p>
  <img src="screenshots/dashboard.png" width="820" alt="DiscordManager Dashboard" />
  <br /><br />
  <p><b>DM Kanalları & Canlı İşlem Konsolu</b></p>
  <img src="screenshots/dm-cleaner.png" width="820" alt="DiscordManager DM Kanalları" />
  <br /><br />
  <p><b>Arkadaş Yönetimi</b></p>
  <img src="screenshots/friends.png" width="820" alt="DiscordManager Arkadaşlar" />
  <br /><br />
  <p><b>Aktif Oturumlar & Cihaz Güvenliği</b></p>
  <img src="screenshots/sessions.png" width="820" alt="DiscordManager Aktif Oturumlar" />
  <br /><br />
  <p><b>Ayarlar, Gecikme, İstisna Listesi & Token Yönetimi</b></p>
  <img src="screenshots/settings.png" width="820" alt="DiscordManager Ayarlar" />
</div>

---

## Öne Çıkan Özellikler

- **💬 DM & Grup DM Mesaj Temizleyici:** Açık DM ve grup DM kanallarındaki kendi mesajlarınızı özelleştirilebilir gecikme (`800ms` – `3000ms`), hız sınırı (rate-limit) koruması ve canlı işlem konsoluyla güvenle temizleyin.
- **🛡️ İstisna (Whitelist) Listesi:** Belirli kullanıcı veya kanal ID'lerini toplu silme işlemlerinden kalıcı olarak koruyun (isteğe bağlı olarak listelerden gizleyebilirsiniz).
- **🗄️ Yerel SQLite Mesaj Arşivi:** Önemli DM konuşmalarınızı cihazınızda yerel SQLite veritabanına arşivleyin ve istediğiniz zaman arayın.
- **👥 Arkadaşlar, İstekler & Engelliler Yönetimi:** Arkadaş listenizi filtreleyin, tek tıkla DM açın, toplu arkadaşlık isteklerini ve engellenen kullanıcıları yönetin.
- **🌐 Sunucular & Gruplarım:** Bulunduğunuz sunucuları ve sahip olduğunuz grup DM'leri tek ekrandan yönetin (sahibi olduğunuz sunucular güvenlik amacıyla ayrılma işleminden korunur).
- **🔒 Aktif Oturumlar & Cihaz Güvenliği:** Hesabınızın açık olduğu tüm cihazları (Windows, macOS, Linux, iOS, Android ve tarayıcılar) platform/konum bazında denetleyin ve şüpheli oturumları anında kapatın.
- **🔐 Yerel DPAPI Şifreli Çoklu Hesap Desteği:** Token verileri yalnızca kendi bilgisayarınızda Windows DPAPI (`ProtectedData`) ile şifreli olarak saklanır, hiçbir harici sunucuya gönderilmez.
- **🌍 Anında Türkçe / İngilizce Dil Değişimi:** Yeniden başlatmaya gerek kalmadan tek tıkla **TR / EN** arayüz geçişi.

---

## Hızlı Kurulum & Kullanım

1. [Releases](https://github.com/kepscoder/DiscordManager/releases/latest) sayfasından **`DiscordManager-v1.0.0-win-x64.zip`** dosyasını indirin ve bir klasöre çıkarın.
2. **`DiscordManager.exe`** dosyasına çift tıklayın (self-contained .NET 8 + WinUI 3 paketidir, ek kurulum gerektirmez).
3. Uygulama içindeki güvenli giriş ekranından devam edin ve üst çubuktan dilediğiniz zaman dil seçimi yapın.

---

## Mimari & Klasör Yapısı

```text
DiscordManager/
├── DiscordManager.sln
├── screenshots/                     # Bulanıklaştırılmış uygulama ekran görüntüleri
└── DiscordManager/
    ├── Assets/                      # Uygulama logosu, .ico ve platform/tarayıcı ikonları
    ├── Helpers/                     # XAML değer dönüştürücüleri & UI Dispatcher yardımcıları
    ├── Models/                      # Hesap, DM, Sunucu, Oturum, Arşiv & Ayar modelleri
    ├── Services/
    │   ├── DiscordApiService.cs     # Rate-limit korumalı Discord API istemcisi
    │   ├── TokenStorageService.cs   # Windows DPAPI şifreli yerel çoklu hesap saklama
    │   ├── ArchiveDatabaseService.cs# Yerel SQLite mesaj arşivi servisi
    │   ├── LocalizationService.cs   # Canlı Türkçe / İngilizce yerelleştirme
    │   └── SettingsService.cs       # Gecikme & istisna listesi ayarları
    ├── ViewModels/                  # CommunityToolkit.Mvvm tabanlı 11 ViewModel
    └── Views/                       # Obsidian koyu temalı WinUI 3 XAML sayfaları
```

---

## Kaynaktan Derleme (Build from Source)

**Gereksinimler:** Windows 10 (1809+) / Windows 11 (x64), [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```powershell
# Self-contained Release derleme (win-x64)
dotnet build DiscordManager\DiscordManager.csproj -c Release -p:Platform=x64
```

Çıktı klasörü: `DiscordManager\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\`

---

## Sorumluluk Reddi (Disclaimer)

Bu yazılım yalnızca **kişisel kullanım ve eğitim amacıyla** geliştirilmiştir. Kullanıcı token'ı ile üçüncü parti otomasyon kullanımı Discord'un Hizmet Şartları (Terms of Service) kapsamında kısıtlamalara tabi olabilir. Uygulamanın kullanımından doğabilecek tüm sorumluluk kullanıcıya aittir.

---

## Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.
