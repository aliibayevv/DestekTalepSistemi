# Destek Talep Sistemi (Teknik Destek / Ticket Sistemi)

Web Programlama 2. Proje — ASP.NET Core 8 MVC + Entity Framework Core (Code-First, SQLite).

## Özellikler (proje gereksinimleri)

- **EF Core Code-First + Migrations** (SQLite, `ticket.db` otomatik oluşur)
- **Kimlik doğrulama & yetkilendirme**: cookie tabanlı giriş + rol bazlı erişim (2 rol: **Müşteri**, **Destek**)
- **_Layout.cshtml** ortak header/footer + **ViewModel** kullanımı
- **Data Annotations** ile sunucu + istemci doğrulama
- **Enum** (`TicketStatus`: Açık/Çözüldü/Kapandı) + **LINQ ile filtreleme**

## Çalıştırma

### Yol 1 — Visual Studio 2022
1. `DestekTalepSistemi.sln` dosyasını aç.
2. Paketler otomatik geri yüklenir (ilk açılışta NuGet restore birkaç saniye sürebilir).
3. **F5** ile çalıştır. Veritabanı ilk açılışta otomatik oluşturulur ve demo veriler eklenir.

### Yol 2 — Komut satırı
```bash
cd DestekTalepSistemi
dotnet run
```
Ardından tarayıcıda `https://localhost:7080` adresine git.

> HTTPS sertifika uyarısı alırsan bir kez şu komutu çalıştır: `dotnet dev-certs https --trust`
> (veya VS'te profil olarak **http**'yi seçip `http://localhost:5080` kullan.)

## Demo hesaplar

| Rol     | E-posta            | Şifre      |
|---------|--------------------|------------|
| Destek  | destek@firma.com   | Destek123  |
| Müşteri | musteri@firma.com  | Musteri123 |

Yeni kayıt olan kullanıcılar otomatik olarak **Müşteri** rolü alır.

## Notlar

- Veritabanını sıfırlamak için proje klasöründeki `ticket.db` dosyasını silip tekrar çalıştırman yeterli.
- Modeli değiştirip migration'ı yeniden üretmek istersen: `Migrations` klasörünü silip
  `dotnet ef migrations add InitialCreate` çalıştır (veya VS Package Manager Console'da `Add-Migration InitialCreate`).
