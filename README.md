# VetKlinik: Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| | |
|---|---|
| **Öğrenci No** | b241210094 |
| **Ad Soyad** | Yaren Naz Kahyaoğlu |
| **Ders Grubu** | 1. Öğretim A Grubu |
| **GitHub** | https://github.com/yarenzkahyaoglu/VetKlinik |

Sakarya Üniversitesi BSM311 Web Programlama dersi, 2026-2027 Güz dönemi proje ödevi.

![Açılış sayfası](docs/ekran-goruntuleri/01-acilis.png)

## İçindekiler

1. [Proje tanıtımı](#1-proje-tanıtımı)
2. [Kullanılan teknolojiler](#2-kullanılan-teknolojiler)
3. [Kurulum ve çalıştırma](#3-kurulum-ve-çalıştırma)
4. [Roller ve test hesapları](#4-roller-ve-test-hesapları)
5. [Proje yapısı](#5-proje-yapısı)
6. [Veritabanı modeli (ER diyagramı)](#6-veritabanı-modeli-er-diyagramı)
7. [İş kuralları](#7-iş-kuralları)
8. [Yetkilendirme ve güvenlik](#8-yetkilendirme-ve-güvenlik)
9. [Doğrulama (validation)](#9-doğrulama-validation)
10. [REST API](#10-rest-api)
11. [MCP sunucusu (yapay zekâ asistanı)](#11-mcp-sunucusu-yapay-zekâ-asistanı)
12. [Web Sitesinin Resimleri](#12-web-sitesinin-resimleri)


## 1. Proje tanıtımı

VetKlinik, bir veteriner kliniğinin hizmetlerini, veteriner hekimlerini, evcil hayvanların aşı ve muayene geçmişini ve hayvan sahiplerinin randevularını yöneten bir ASP.NET Core MVC uygulamasıdır. Tek bir klinik üzerinde çalışır.

Sistemde üç rol vardır:

- **Hayvan sahibi (Üye):** Kayıt olur, birden fazla evcil hayvan ekler, aşı kayıtlarını tutar, hizmet ve veteriner seçip boş saatlerden randevu alır, randevusunu iptal eder, tamamlanan muayeneyi puanlar.
- **Veteriner:** Sadece kendi randevularını görür, onaylar ya da reddeder, muayene bittiğinde not ve kilo girer, haftalık takvimini görür.
- **Admin:** Hizmetleri ve veterinerleri yönetir. Üst menüdeki *Veterinerler* sayfasından yeni veteriner ekler (ad, e-posta, şifre, uzmanlık, mesai saatleri, verdiği hizmetler); kaydederken veterinerin giriş hesabı açılır ve Veteriner rolü verilir. Tüm randevular listesinden bekleyen randevuyu onaylar ya da sebep yazarak reddeder; sebep üyenin Randevularım sayfasında görünür. Ayrıca kliniğin tüm randevularını liste ve haftalık takvim olarak görür, özet kartlarda üye, hayvan, randevu sayılarını ve aylık ciroyu izler.

Bunlara ek olarak:

- **REST API:** Veteriner listesi, uygun veteriner ve boş saat arama, üyenin hayvanları ve aşı geçmişi, hizmet bazlı randevu ve ciro raporu.
- **MCP sunucusu:** Claude Desktop gibi bir yapay zekâ asistanı üyenin hesabına bağlanıp hizmetleri listeleyebilir, aşıları sorgulayabilir ve randevu talebi oluşturabilir.
- **Ek özellikler:** Ana sayfada "şu an açığız" kartı ve bugünün ilk boş saatleri, aşı hatırlatmaları, kilo grafiği, yazdırılabilir Pati Karnesi, veteriner puanlama ve kaybolan hayvanlar için QR künye.

## 2. Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Uygulama | ASP.NET Core MVC (.NET 10), C# |
| Veritabanı | SQLite, Entity Framework Core 10 (Code First, Migration), LINQ |
| Kimlik | ASP.NET Core Identity (rol bazlı yetkilendirme) |
| Yapay zekâ | ModelContextProtocol.AspNetCore (MCP C# SDK) |
| Arayüz | Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery, jQuery Validation |
| Grafik ve QR | Chart.js (kilo grafiği), qrcodejs (künye QR kodu) |

Arayüz Bootstrap 5 üzerine kurulu. `wwwroot/css/site.css` içinde Bootstrap'in renk değişkenleri ezilerek kendi renk paleti (pembe, şeftali, leylak tonları), yazı tipleri (başlıklarda Young Serif, metinde Rethink Sans) ve CSS animasyonları (`@keyframes`, `transition`) eklendi. `wwwroot/js/site.js` birkaç satır jQuery ile sayfadaki kartları sırayla kaydırarak getirir, admin panelindeki sayıları sayarak artırır ve menüde bulunulan sayfanın altını çizer. Hareket azaltma ayarı açık olan kullanıcılarda animasyonlar kapanır (`prefers-reduced-motion`).

## 3. Kurulum ve çalıştırma

Gereken: .NET 10 SDK.

```bash
git clone https://github.com/yarenzkahyaoglu/VetKlinik.git
cd VetKlinik
dotnet run --project VetKlinik
```

- `VetKlinik/appsettings.json` içindeki bağlantı cümlesi sadece SQLite dosyasının adıdır, parola içermez:

  ```json
  {
    "ConnectionStrings": { "Default": "Data Source=vetklinik.db" }
  }
  ```

- Uygulama açılırken `DbSeeder` bekleyen migration'ları uygular (`MigrateAsync`), rolleri ve admin hesabını oluşturur. Örnek veri daha önce eklenmediyse örnek veterinerleri, üyeleri, hayvanları, aşıları ve randevuları da ekler. Bu yüzden ayrıca `dotnet ef database update` çalıştırmaya gerek yoktur.
- Adres: `https://localhost:7180` veya `http://localhost:5180`.
- Yeni migration eklemek için: `dotnet ef migrations add <Ad> --project VetKlinik.Data --startup-project VetKlinik`

## 4. Roller ve test hesapları

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | b241210094@sakarya.edu.tr | sau |
| Veteriner | zeynep.arslan@vetklinik.com (Dahiliye, 09:00-17:00) | 123 |
| Veteriner | can.yilmaz@vetklinik.com (Cerrahi, 10:00-18:00) | 123 |
| Veteriner | elif.demir@vetklinik.com (Dermatoloji, 08:00-16:00) | 123 |
| Veteriner | burak.sahin@vetklinik.com (Egzotik Hayvanlar, 12:00-20:00) | 123 |
| Veteriner | veteriner@vetklinik.com | vet123 |
| Üye | ayse.kaya@gmail.com (Pamuk, Zeytin) | 123 |
| Üye | mert.ozturk@gmail.com (Karabaş, Limon) | 123 |
| Üye | selin.aydin@gmail.com (Tarçın, Fıstık) | 123 |
| Üye | emre.celik@gmail.com (Max) | 123 |
| Üye | deniz.koc@gmail.com (Duman, Bal, Kaplan) | 123 |
| Üye | gizem.yildiz@gmail.com (Mia, Çakıl) | 123 |
| Üye | oguz.aksoy@gmail.com (Boncuk) | 123 |
| Üye | yaren@gmail.com (Pamuk, Leo) | 123 |
| Üye | uye@vetklinik.com | uye123 |

Ana sayfada üç giriş kartı vardır. Girişte seçilen rol de kontrol edilir: bir üye "Admin girişi" sayfasından giriş yapamaz. Kayıt sayfasından kayıt olan herkes otomatik olarak Üye rolü alır.

Örnek veriler `VetKlinik.Data/Seed/DbSeeder.cs` içindeki `OrnekVeriAsync` metodunda oluşturulur: 9 hizmet (aşı, tıraş, muayene, kısırlaştırma, diş taşı temizliği vb.), 4 veteriner (her birinin hizmetleri ve mesaisi farklı), 8 üye, 15 evcil hayvan, her hayvana 1-3 aşı kaydı ve son 75 gün ile önümüzdeki 14 gün arasında farklı durumlarda yaklaşık 290 randevu. Geçmiş randevular Tamamlandı, İptal edildi ya da Reddedildi durumundadır; tamamlananlarda muayene notu, ölçülen kilo ve çoğunda puan vardır. Gelecek randevular Bekliyor ya da Onaylandı durumundadır. `new Random(2024)` sabit bir sayıyla başlatıldığı için her kurulumda aynı veri oluşur.

## 5. Proje yapısı

```
VetKlinik.slnx
├── VetKlinik.Core      Entity sınıfları, RandevuDurumu enum'u, rol adları (Roller)
├── VetKlinik.Data      AppDbContext, Migrations, Seed/DbSeeder
└── VetKlinik           Web uygulaması
    ├── Areas/Admin     Dashboard, Hizmetler, Veterinerler, Randevular (liste ve takvim)
    ├── Controllers     Account, Home, HayvanSahibi, EvcilHayvanlar, AsiKayitlari, Randevular,
    │                   VeterinerPanel, Veterinerlerimiz, PatiKarnesi, Puanlar, Kunye, McpAnahtari
    ├── Controllers/Api VeterinerApi, HayvanApi, RaporApi
    ├── Dtos            API'nin döndürdüğü DTO sınıfları
    ├── Mcp             KlinikAraclari (MCP araçları), McpAnahtar, McpAnahtarDogrulama
    ├── Services        UygunlukServisi (boş saat ve çakışma hesabı; MVC, API ve MCP ortak)
    ├── Models          ViewModel sınıfları
    └── Views, wwwroot  Razor sayfaları, site.css, site.js
```

## 6. Veritabanı modeli (ER diyagramı)

```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvanlar : "sahibidir"
    AspNetUsers |o--o| Veterinerler : "giriş hesabı"
    Veterinerler }o--o{ Hizmetler : "VeterinerHizmetleri"
    EvcilHayvanlar ||--o{ AsiKayitlari : "aşıları"
    EvcilHayvanlar ||--o{ Randevular : "randevuları"
    Veterinerler ||--o{ Randevular : "verir"
    Hizmetler ||--o{ Randevular : "için"

    AspNetUsers {
        string Id PK
        string Email
        string AdSoyad
    }
    Veterinerler {
        int Id PK
        string AdSoyad
        string Uzmanlik
        time MesaiBaslangic
        time MesaiBitis
        string UserId FK
    }
    Hizmetler {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
    }
    EvcilHayvanlar {
        int Id PK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        decimal Kilo
        string KunyeKodu "benzersiz"
        string KunyeIletisim
        string KunyeNotu
        string SahipId FK
    }
    AsiKayitlari {
        int Id PK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
        int EvcilHayvanId FK
    }
    Randevular {
        int Id PK
        datetime Tarih
        int Durum "Bekliyor, Onaylandi, Reddedildi, IptalEdildi, Tamamlandi"
        string MuayeneNotu
        decimal Kilo
        int Puan "1-5"
        bool AsistanlaAlindi
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
    }
```

- Veteriner ile Hizmet arasında çoka çok ilişki vardır, ara tablo `VeterinerHizmetleri`.
- Randevusu olan veteriner ya da hizmet silinemez (`OnDelete(DeleteBehavior.Restrict)`), böylece geçmiş randevular sahipsiz kalmaz.
- Veterinerin giriş hesabı silinirse veteriner kaydı kalır, `UserId` boşalır (`SetNull`).
- Ücret ve kilo alanlarının ondalık hassasiyeti `HasPrecision` ile verildi. `KunyeKodu` benzersiz indekslidir.
- Kullanıcılar ve roller ASP.NET Core Identity tablolarında (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`) tutulur. MCP anahtarlarının hash'i `AspNetUserTokens` tablosunda saklanır.

**Migration'lar** (`VetKlinik.Data/Migrations`):

| Migration | Ne yaptı |
|---|---|
| `InitialCreate` | Tüm tablolar, ilişkiler ve Identity tabloları |
| `RandevuAsistanlaAlindi` | Randevunun asistanla alındığını gösteren alan |
| `RandevuKilo` | Muayenede ölçülen kilo |
| `RandevuPuan` | Tamamlanan randevu için 1-5 puan |
| `HayvanKunye` | QR künye kodu, iletişim ve not alanları |

## 7. İş kuralları

**Randevu çakışma ve mesai kontrolü** (`Services/UygunlukServisi.cs`, `BosMu` metodu):

1. Geçmiş bir saate randevu alınamaz.
2. Randevu, veterinerin mesai başlangıcı ile bitişi arasında kalmalıdır. Bitiş saati = başlangıç + hizmet süresi.
3. Aynı veterinerin o günkü Bekliyor ya da Onaylandı randevularıyla çakışmamalıdır. İki aralık şu durumda çakışır: `yeniBaslangic < eskiBitis && eskiBaslangic < yeniBitis`. Hizmet süresi bu hesaba dahildir.

Randevu alma sayfası boş saatleri bu servisle hesaplayıp 15 dakikalık aralıklarla gösterir. Kullanıcı tarayıcıda bu kontrolü atlatsa bile sunucu kaydetmeden önce aynı kontrolü tekrar yapar ve uygun değilse hata mesajı gösterir. Aynı servis REST API'de ve MCP aracı `randevu_olustur`'da da kullanılır, yani kural tek yerde yazılıdır.

**Randevu durumları:**

```
Bekliyor ──(veteriner ya da admin onaylar)──> Onaylandı ──(muayene notu girilir)──> Tamamlandı
   │                                  │
   ├──(veteriner ya da admin reddeder)──> Reddedildi
   └──(üye iptal eder)──────> İptal edildi <──(üye, saatinden en az 2 saat önce)
```

- Randevu her zaman **Bekliyor** olarak açılır, ilgili veteriner ya da admin onaylar ya da reddeder. Admin reddederken sebep yazmak zorundadır.
- Tamamlarken muayene notu zorunludur, kilo isteğe bağlıdır. Kilo girilirse hayvanın kilosu da güncellenir ve kilo grafiğine eklenir.
- Üye, tamamlanan randevuya bir kez 1-5 arası puan verebilir.

## 8. Yetkilendirme ve güvenlik

- Sayfalar `[Authorize(Roles = Roller.Uye)]`, `[Authorize(Roles = Roller.Veteriner)]` ve `[Authorize(Roles = Roller.Admin)]` ile rol bazlı korunur. Admin sayfaları ayrı bir Area'dadır (`/Admin/...`).
- **Başkasının verisi id ile görülemez.** Üyenin hayvan, aşı ve randevu sorgularında her zaman `SahipId == giriş yapan kullanıcı` şartı vardır, kayıt bulunamazsa 404 döner. Örnek: `yaren@gmail.com` olarak giriş yapıp Ayşe Kaya'nın kedisi Pamuk'un adresine (`/EvcilHayvanlar/Detay/1`) gidilince 404 alınır. API'de `/api/hayvanlarim/1/asilar` için `404 {"mesaj":"Bu id ile size ait bir evcil hayvan bulunamadı."}` döner.
- Veteriner sadece kendi randevularını görür ve onlar üzerinde işlem yapar (`r.Veteriner.UserId == giriş yapan kullanıcı`).
- Tüm form POST işlemlerinde `[ValidateAntiForgeryToken]` vardır (CSRF koruması).
- `/api` adreslerine giriş yapmadan gelinirse giriş sayfasına yönlendirme yerine 401, yetki yoksa 403 döner.
- QR künye sayfası (`/k/{kod}`) herkese açıktır ama tahmin edilemeyen 32 haneli bir `Guid` kodla açılır. Sahibin adını ya da e-postasını göstermez, sadece üyenin yazdığı iletişim bilgisini gösterir.
- MCP anahtarları veritabanında SHA256 hash olarak saklanır.
- Depoda parola ya da API anahtarı yoktur. Veritabanı dosyaları (`*.db`) `.gitignore` ile depo dışında tutulur.

## 9. Doğrulama (validation)

- **Sunucu tarafı:** Entity ve ViewModel'lerde `[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`, `[Compare]` attribute'ları vardır. Controller'lar kaydetmeden önce `ModelState.IsValid` kontrol eder. İş kuralları (çakışma, mesai, geçmiş tarih, iptal süresi, yanlış rol ile giriş) da sunucuda kontrol edilir ve `ModelState.AddModelError` ya da uyarı mesajıyla kullanıcıya gösterilir.
- **İstemci tarafı:** Formlarda `_ValidationScriptsPartial` ile jQuery Validation ve Unobtrusive Validation yüklüdür. Aynı attribute'lar tarayıcıda da kontrol edilir, form gönderilmeden hata gösterilir.
- Hata mesajları Türkçedir. ASP.NET'in sayı alanlarındaki hazır İngilizce mesajları `Program.cs` içinde `ModelBindingMessageProvider` ile Türkçeye çevrildi.

## 10. REST API

Tüm uçlar JSON döner, entity yerine `Dtos/` klasöründeki DTO sınıflarını kullanır ve filtrelemeyi LINQ ile yapar.

| Metot ve adres | Açıklama | Yetki | Durum kodları |
|---|---|---|---|
| `GET /api/veterinerler?uzmanlik=&hizmetId=` | Veteriner listesi (uzmanlığa ve hizmete göre filtre) | Herkes | 200 |
| `GET /api/veterinerler/{id}` | Tek veteriner | Herkes | 200, 404 |
| `GET /api/veterinerler/uygun?hizmetId=&tarih=&saat=` | Seçilen tarihte o hizmeti verebilen veterinerler ve boş saatleri | Herkes | 200, 400, 404 |
| `GET /api/hayvanlarim?tur=` | Giriş yapan üyenin hayvanları | Üye | 200, 401 |
| `GET /api/hayvanlarim/{id}/asilar` | Bir hayvanın aşı geçmişi ve yaklaşan dozları | Üye (sadece kendi hayvanı) | 200, 404 |
| `POST /api/hayvanlarim/{id}/asilar` | Hayvana yeni aşı kaydı ekler | Üye (sadece kendi hayvanı) | 201, 400, 404 |
| `GET /api/raporlar/hizmetler?baslangic=&bitis=` | Hizmet türüne göre randevu sayısı ve ciro raporu | Admin | 200, 400, 403 |

**Örnek 1: Uygun veterinerler**

```http
GET /api/veterinerler/uygun?hizmetId=3&tarih=2026-12-21
```

```json
200 OK
[
  {
    "id": 5,
    "adSoyad": "Dr. Burak Şahin",
    "uzmanlik": "Egzotik Hayvanlar",
    "bosSaatler": ["12:00", "12:15", "12:30", "13:30", "13:45", "..."]
  },
  {
    "id": 3,
    "adSoyad": "Dr. Can Yılmaz",
    "uzmanlik": "Cerrahi",
    "bosSaatler": ["10:00", "10:15", "10:30", "10:45", "..."]
  }
]
```

**Örnek 2: Hizmet raporu (Admin)**

```http
GET /api/raporlar/hizmetler
```

```json
200 OK
[
  { "hizmetId": 5, "hizmetAdi": "Kısırlaştırma", "ucret": 3000, "toplamRandevu": 24, "onaylananVeTamamlanan": 13, "iptalVeRed": 9, "ciro": 39000 },
  { "hizmetId": 7, "hizmetAdi": "Kan Tahlili", "ucret": 600, "toplamRandevu": 46, "onaylananVeTamamlanan": 35, "iptalVeRed": 8, "ciro": 21000 },
  "..."
]
```

**Örnek 3: Aşı geçmişi (Üye)**

```http
GET /api/hayvanlarim/14/asilar          (yaren@gmail.com ile giriş yapılmış)
```

```json
200 OK
{
  "hayvanId": 14,
  "hayvanAdi": "Pamuk",
  "tur": "Kedi",
  "asilar": [
    { "id": 35, "asiAdi": "Karma Aşı (FVRCP)", "yapildigiTarih": "2026-10-14", "sonrakiDozTarihi": "2026-12-27", "dozuGecti": false },
    { "id": 36, "asiAdi": "Kuduz", "yapildigiTarih": "2026-08-15", "sonrakiDozTarihi": "2027-08-15", "dozuGecti": false },
    { "id": 37, "asiAdi": "Lösemi (FeLV)", "yapildigiTarih": "2026-06-16", "sonrakiDozTarihi": null, "dozuGecti": false }
  ]
}
```

**Örnek 4: Aşı kaydı ekleme (Üye)**

```http
POST /api/hayvanlarim/15/asilar          (Leo, yaren@gmail.com ile giriş yapılmış)
Content-Type: application/json

{ "asiAdi": "Kuduz", "yapildigiTarih": "2026-12-10", "sonrakiDozTarihi": "2027-12-10" }
```

```json
201 Created
Location: /api/hayvanlarim/15/asilar
{ "id": 41, "asiAdi": "Kuduz", "yapildigiTarih": "2026-12-10", "sonrakiDozTarihi": "2027-12-10", "dozuGecti": false }
```

Aşı adı boş gönderilirse `[Required]` yüzünden otomatik olarak `400` ve alan hataları döner. Sonraki doz tarihi yapıldığı tarihten önceyse `400 {"mesaj": "Sonraki doz tarihi, yapıldığı tarihten sonra olmalıdır."}` döner.

**Hata örnekleri**

```http
GET /api/hayvanlarim/1/asilar          (Ayşe Kaya'nın hayvanı, yaren ile giriş yapılmış)
404 Not Found    {"mesaj": "Bu id ile size ait bir evcil hayvan bulunamadı."}

GET /api/raporlar/hizmetler?baslangic=2026-12-10&bitis=2026-12-01
400 Bad Request  {"mesaj": "Başlangıç tarihi bitiş tarihinden sonra olamaz."}

GET /api/veterinerler/999
404 Not Found    {"mesaj": "Veteriner bulunamadı."}
```

![API raporu](docs/ekran-goruntuleri/35-api-rapor.png)

## 11. MCP sunucusu (yapay zekâ asistanı)

Uygulama `/mcp` adresinde bir MCP sunucusu çalıştırır (`ModelContextProtocol.AspNetCore` paketi, Streamable HTTP). Araçlar `Mcp/KlinikAraclari.cs` içindedir.

| Araç | Ne yapar | Tür |
|---|---|---|
| `hizmetleri_listele` | Hizmetleri id, süre ve ücretleriyle listeler | Okur |
| `uygun_veterinerleri_listele(hizmetId, tarih)` | Hizmeti veren veterinerleri ve o günkü boş saatlerini listeler | Okur |
| `hayvanlarim_ve_asilari` | Üyenin hayvanlarını, geçmiş ve yaklaşan aşılarını getirir | Okur |
| `randevularim` | Üyenin randevularını listeler | Okur |
| `randevu_olustur(evcilHayvanId, hizmetId, veterinerId, tarih, saat)` | Bekliyor durumunda randevu oluşturur; çakışma ya da mesai dışı ise nedenini söyler | **Veri yazar** |

- **Ortak servis:** Boş saat ve çakışma hesabı web sayfasında, REST API'de ve MCP'de aynı `UygunlukServisi` ile yapılır.
- **Yetkilendirme:** Üye, "Asistan Bağlantısı" sayfasından kendine bir anahtar üretir (`vk_...`). Anahtar ekranda bir kez gösterilir, veritabanında sadece SHA256 hash'i tutulur. Asistan her istekte `Authorization: Bearer vk_...` başlığını gönderir. `McpAnahtarDogrulama` bu anahtarın sahibini bulur ve o kullanıcı adına giriş yapılmış sayar. `/mcp` sadece Üye rolüne açıktır ve araçlar sadece o üyenin verisini döner.
- Asistanla alınan randevular listelerde "Asistan" rozetiyle görünür.

### MCP'yi adım adım deneme

Bilgisayarda .NET 10 SDK ve Node.js (npx için) kurulu olmalıdır.

1. **Projeyi çalıştır:** Depo klasöründe şu komutu çalıştır:
   `dotnet run --project VetKlinik --no-launch-profile -- --urls http://localhost:5180`
   Veritabanı ve örnek veri ilk açılışta kendiliğinden oluşur. Site `http://localhost:5180` adresinde açılır. Burada sadece http kullanıyoruz, çünkü npx ile çalışan MCP araçları bilgisayarın geliştirme sertifikasına güvenmeyebilir.
2. **Üye olarak giriş yap:** `yaren@gmail.com` / `123` (Pamuk ve Leo'nun sahibi). Aşağıdaki ekran görüntüleri de bu hesapla alındı.
3. **Anahtar üret:** Üye panelindeki *Asistan Bağlantısı* bağlantısına tıkla (`/McpAnahtari`) ve *Anahtar oluştur* de. `vk_` ile başlayan anahtar sadece bir kez gösterilir, kopyala.
4. **MCP Inspector ile dene (ücretsiz, yapay zekâ aboneliği gerekmez):**
   - Yeni bir terminalde `npx @modelcontextprotocol/inspector` çalıştır, açılan sayfada:
   - Transport Type: **Streamable HTTP**
   - URL: `http://localhost:5180/mcp`
   - Authentication bölümünde başlık adı `Authorization`, değeri `Bearer vk_ANAHTARIN`
   - *Connect* de, *Tools* sekmesinde *List Tools* ile 5 aracı gör. Örneğin `hayvanlarim_ve_asilari` aracını çalıştırınca Pamuk ve Leo'nun aşıları gelir.
   - Anahtar olmadan bağlanmayı denersen 401 alırsın.
5. **Claude Desktop ile dene:** *Settings > Developer > Edit Config* ile `claude_desktop_config.json` dosyasını aç ve şunu ekle (`vk_ANAHTARIN` yerine kendi anahtarını yaz):

```json
{
  "mcpServers": {
    "vetklinik": {
      "command": "npx",
      "args": [
        "mcp-remote",
        "http://localhost:5180/mcp",
        "--allow-http",
        "--header",
        "Authorization:${VK_ANAHTAR}"
      ],
      "env": {
        "VK_ANAHTAR": "Bearer vk_ANAHTARIN"
      }
    }
  }
}
```

   Claude Desktop'ı kapatıp yeniden aç. Sonra örneğin "Pamuk'un bir sonraki aşısı ne zaman?" ya da "Köpeğim Leo için tıraş randevusu almak istiyorum" de. Asistanla alınan randevu sitede "Asistanla alındı" rozetiyle görünür.

![Asistan Bağlantısı sayfası](docs/ekran-goruntuleri/18-asistan-baglantisi.png)

**Claude Desktop'tan araç çağrısı:**

Aşağıdaki çağrılar, `yaren@gmail.com` üye hesabıyla (Yaren Naz) giriş yapılıp *Asistan Bağlantısı* sayfasından üretilen anahtarla yapıldı. Bu yüzden asistan sadece bu üyenin hayvanlarını görür; başka üyelerin hayvanlarına erişemez.

1. Asistana "Köpeğim Leo için tıraş randevusu almak istiyorum" yazıldı.
2. Asistan veri okuyan araçlarla Leo'yu buldu, tıraşın 30 dakika ve 500 TL olduğunu, bu hizmeti sadece Dr. Elif Demir'in verdiğini söyledi ve 19 ve 21 Aralık'taki boş saatleri listeledi.
3. "19 Aralık saat 14.30 için randevu al" denince veri yazan `randevu_olustur` aracını çağırdı. Randevu "Bekliyor" durumunda oluştu. Boş saat ve çakışma kontrolü web sitesindekiyle aynı `UygunlukServisi` ile yapıldı.

![Claude Desktop'tan MCP araç çağrısı](docs/ekran-goruntuleri/40-mcp-claude-desktop.png)

Aynı randevu sitede, Yaren Naz'ın *Randevularım* sayfasında "Onay bekliyor" ve "Asistanla alındı" rozetleriyle görünür:

![Asistanla alınan randevu Randevularım sayfasında](docs/ekran-goruntuleri/41-asistanla-alindi.png)

## 12. Web Sitesinin Resimleri

### Herkese açık sayfalar

| Açılış | Giriş |
|---|---|
| ![](docs/ekran-goruntuleri/01-acilis.png) | ![](docs/ekran-goruntuleri/02-giris.png) |
| **Kayıt** | **Veterinerlerimiz (puanlar)** |
| ![](docs/ekran-goruntuleri/03-kayit.png) | ![](docs/ekran-goruntuleri/04-veterinerlerimiz.png) |
| **QR künye (bulan kişinin gördüğü sayfa)** | |
| ![](docs/ekran-goruntuleri/05-kunye-bul.png) | |

### Hayvan sahibi

| Panel ve aşı hatırlatmaları | Evcil hayvanlarım |
|---|---|
| ![](docs/ekran-goruntuleri/10-uye-panel.png) | ![](docs/ekran-goruntuleri/11-hayvanlarim.png) |
| **Hayvan detayı, kilo grafiği, aşılar** | **Randevularım** |
| ![](docs/ekran-goruntuleri/12-hayvan-detay.png) | ![](docs/ekran-goruntuleri/13-randevularim.png) |
| **Randevu al** | **Pati Karnesi** |
| ![](docs/ekran-goruntuleri/14-randevu-al.png) | ![](docs/ekran-goruntuleri/15-pati-karnesi.png) |
| **QR künye yönetimi** | **Asistan bağlantısı** |
| ![](docs/ekran-goruntuleri/16-kunye-yonetim.png) | ![](docs/ekran-goruntuleri/18-asistan-baglantisi.png) |

### Veteriner

| Randevular (onayla / reddet) | Haftalık takvim |
|---|---|
| ![](docs/ekran-goruntuleri/20-vet-panel.png) | ![](docs/ekran-goruntuleri/21-vet-takvim.png) |
| **Randevu detayı** | |
| ![](docs/ekran-goruntuleri/23-vet-detay.png) | |

### Admin

| Özet kartları | Tüm randevular |
|---|---|
| ![](docs/ekran-goruntuleri/30-admin-dashboard.png) | ![](docs/ekran-goruntuleri/31-admin-randevular.png) |
| **Randevu takvimi** | **Veterinerler** |
| ![](docs/ekran-goruntuleri/32-admin-takvim.png) | ![](docs/ekran-goruntuleri/33-admin-veterinerler.png) |
| **Hizmetler** | |
| ![](docs/ekran-goruntuleri/34-admin-hizmetler.png) | |

