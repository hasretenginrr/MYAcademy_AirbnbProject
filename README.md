# 🏠 Stayora — Berlin Konaklama ve Rezervasyon Platformu

**Yapay zekâ destekli, çok dilli, Airbnb benzeri bir konaklama platformu.**
M&Y Akademi 12. Dönem Bootcamp — 3. Proje Case çalışması olarak geliştirildi.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91)
![MongoDB](https://img.shields.io/badge/MongoDB-Driver%203.x-47A248?logo=mongodb&logoColor=white)
![Gemini](https://img.shields.io/badge/AI-Google%20Gemini-4285F4?logo=google&logoColor=white)
![Diller](https://img.shields.io/badge/Diller-TR%20%7C%20EN%20%7C%20DE-orange)

![Stayora ana sayfa](docs/screenshots/01-home-hero.png)

---

## İçindekiler

- [Proje hakkında](#proje-hakkında)
- [Öne çıkan özellikler](#öne-çıkan-özellikler)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Teknolojiler](#teknolojiler)
- [Mimari](#mimari)
- [MongoDB koleksiyonları ve ilişki modeli](#mongodb-koleksiyonları-ve-ilişki-modeli)
- [Rezervasyon iş kuralları](#rezervasyon-iş-kuralları)
- [Yapay zekâ entegrasyonu](#yapay-zekâ-entegrasyonu)
- [Çoklu dil desteği](#çoklu-dil-desteği)
- [Kurulum](#kurulum)
- [Proje durumu](#proje-durumu)

---

## Proje hakkında

Stayora, **Berlin**'in 9 bölgesindeki (Bezirk) konaklamaları listeleyen, ziyaretçilerin filtreleyerek ya da doğal dilde
yapay zekâya sorarak ev bulabildiği, yöneticinin ise konaklama, rezervasyon, müşteri ve yorumları tek panelden
yönettiği bir platformdur.

Sistem iki bölümden oluşur:

| Bölüm | Kimler kullanır | Ne yapar |
|---|---|---|
| **Ziyaretçi arayüzü** | Herkes (üyelik yok) | Ana sayfa, filtreli/sıralı konaklama listesi, detay sayfası, AI konaklama asistanı |
| **Yönetim paneli** | Yalnızca admin (cookie ile oturum) | Dashboard, rezervasyon ve takvim, konaklama/bölge/kategori/olanak CRUD, müşteri ve yorum yönetimi, AI yorum analizi |

Para birimi Euro (€), arayüz dilleri **Türkçe (varsayılan), İngilizce ve Almanca**'dır.

---

## Öne çıkan özellikler

**Ziyaretçi tarafı**
- 🔎 **AI konaklama asistanı:** "4 kişiyiz, göl manzaralı olsun, gecesi 200 €'yu geçmesin" gibi bir isteği filtrelere çevirir ve MongoDB'deki evlerden sonuç getirir.
- 🗂️ **Filtreli liste:** bölge, kategori, giriş/çıkış tarihi (dolu evler dışlanır), misafir sayısı, fiyat aralığı, puan ve olanaklar; fiyata, puana ve yeniliğe göre sıralama. Filtreler URL'de tutulur, link paylaşılabilir.
- 🏡 **Detay sayfası:** görsel galerisi, açıklama, oda/yatak/banyo bilgileri, olanaklar, onaylı yorumlar, ortalama puan, aynı kategoriden benzer konaklamalar ve **tarih seçince toplam ücret + müsaitlik** (yaklaşan dolu tarihler de listelenir).
- 🏙️ **Ana sayfa:** öne çıkan konaklamalar, bölgeler, kategoriler ve misafir yorumları.
- 📱 Mobil uyumlu tasarım (390 / 820 / 1366 px'te denendi).

**Yönetim paneli**
- 📊 **Dashboard:** 9 dinamik gösterge + 2 grafik (6 aylık gelir, günlük doluluk).
- 📅 **Rezervasyon yönetimi:** çakışma, kapasite ve tarih kontrolü; fiyat sabitleme (snapshot); durum ve ödeme geçişleri; haftalık takvim.
- 🏠 **Konaklama yönetimi:** çoklu görsel, olanak seçimi, yayınla/yayından kaldır, öne çıkar.
- 👥 **Müşteriler:** rezervasyon sayısı, toplam harcama, son konaklama ve dinamik **VIP / Düzenli / Yeni** segmenti.
- ⭐ **Değerlendirmeler:** onayla/gizle, puan dağılımı, olumlu oran, son 30 gün, en beğenilen konaklamalar.
- 🤖 **AI yorum analizi:** genel duygu, öne çıkan olumlu yönler, tekrarlayan şikâyetler ve iyileştirme önerisi.
- 🌐 **AI çeviri:** konaklama, bölge, kategori ve olanak formlarında "Türkçeden çevir" butonu İngilizce ve Almanca alanlara taslak çeviri yazar.

---

## Ekran görüntüleri

### Ziyaretçi arayüzü

| Ana sayfa | Öne çıkan konaklamalar |
|---|---|
| ![Ana sayfa](docs/screenshots/01-home-hero.png) | ![Öne çıkanlar](docs/screenshots/02-home-featured.png) |
| Berlin temalı giriş, istatistikler ve AI asistanına doğal dilde soru kutusu | Vitrine çıkarılmış evler: bölge, kategori, kapasite ve gecelik fiyat |

| Bölgeleri keşfet | Misafir yorumları |
|---|---|
| ![Bölgeler](docs/screenshots/03-home-districts.png) | ![Yorumlar](docs/screenshots/04-home-reviews.png) |
| Her bölge kartı o bölgedeki yayındaki konaklama sayısını gösterir, tıklayınca filtreli listeye gider | Onaylı ve olumlu yorumlar; misafir adı gizlilik için "Mehmet D." biçiminde kısaltılır |

**Konaklama listesi ve AI asistanı**

![Liste ve asistan](docs/screenshots/05-stays-assistant.png)

Üstte filtre çubuğu, sağda her sayfadan açılabilen asistan paneli. Görselde AI servisine ulaşılamadığı durum görülüyor:
uygulama hata vermez, kullanıcıya bilgi verip tüm konaklamaları listeler.

### Yönetim paneli

| Giriş | Dashboard |
|---|---|
| ![Giriş](docs/screenshots/06-admin-login.png) | ![Dashboard](docs/screenshots/07-admin-dashboard.png) |
| Yalnızca admin oturum açar; şifre hash'lenerek saklanır | Toplam ve aylık gelir, doluluk, aktif/bekleyen rezervasyon, müşteri ve VIP sayısı, ortalama puan, bekleyen yorum, yayındaki konaklama; gelir ve doluluk grafikleri |

| Rezervasyon listesi | Haftalık takvim |
|---|---|
| ![Rezervasyonlar](docs/screenshots/08-admin-reservations.png) | ![Takvim](docs/screenshots/09-admin-calendar.png) |
| Konaklama ve müşteri adlarıyla liste; durum (Beklemede/Onaylandı/Tamamlandı/İptal) ve ödeme bilgisi, duruma göre izin verilen işlemler | Ev × gün tablosunda giriş/çıkışlar ve durumlar; iptaller ve çıkış günü doluluğa sayılmaz |

| Yeni rezervasyon | Konaklamalar |
|---|---|
| ![Yeni rezervasyon](docs/screenshots/14-admin-new-reservation.png) | ![Konaklamalar](docs/screenshots/10-admin-houses.png) |
| Gece sayısı ve toplam tutar canlı önizlenir, kesin tutarı sunucu hesaplar | Kategori ve bölge adlarıyla liste; yayın ve öne çıkarma tek tıkla |

| Değerlendirmeler | AI yorum analizi |
|---|---|
| ![Değerlendirmeler](docs/screenshots/11-admin-reviews.png) | ![AI analizi](docs/screenshots/12-admin-ai-review-analysis.png) |
| Ortalama puan, olumlu oran, puan dağılımı, moderasyon durumu ve en beğenilen 5 konaklama (MongoDB aggregation) | Gemini ile duygu, olumlu yönler, şikâyetler ve öneri |

| Kategoriler |
|---|
| ![Kategoriler](docs/screenshots/13-admin-categories.png) |
| Üç dilde adlar, ikon, aktif/pasif ve vitrin (öne çıkan) durumu |

---

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Framework | ASP.NET Core MVC (.NET 9) |
| Veritabanı | MongoDB, MongoDB.Driver 3.x (LINQ + aggregation pipeline) |
| Eşleme | AutoMapper |
| Kimlik doğrulama | Cookie authentication, `PasswordHasher<Admin>` |
| Yapay zekâ | Google Gemini API (typed `HttpClient`, JSON şemalı yanıt) |
| Çoklu dil | ASP.NET Core Localization, `.resx` (tr / en / de) |
| Ön yüz | Razor, özel CSS (ziyaretçi), admin teması, Chart.js |
| Gizli anahtarlar | .NET User Secrets |

---

## Mimari

Katmanlar birbirinden ayrıdır; controller'lar ince tutulur, iş kuralları servislerdedir.

```
MYAcademy_AirbnbProject/
├── Controllers/     # İnce controller'lar; admin controller'ları sınıf seviyesinde [Authorize]
├── Services/
│   ├── Abstract/    # IHouseService, IReservationService, IAiService, IGeminiClient ...
│   └── Concrete/    # İş kuralları, MongoDB sorguları, Gemini istemcisi, PersonalDataMasker
├── Entities/        # MongoDB dokümanları (8 koleksiyon)
├── Dtos/            # Create / Update / Result DTO'ları (validation burada)
├── Enums/           # ReservationStatus, PaymentStatus, ReviewStatus + geçiş kuralları
├── Mapping/         # AutoMapper profili
├── Data/            # MongoDbContext (singleton), MongoIndexInitializer, DatabaseSeeder + Seed/
├── Localization/    # LocalizedText (dile göre alan seçimi), AppText (servis mesajları), etiket biçimleri
├── Resources/       # SharedResource.tr/en/de.resx
└── Views/           # Ziyaretçi ve admin Razor görünümleri
```

Uygulanan prensipler:
- **Dependency Injection:** tüm servisler arayüz üzerinden kaydedilir; tek `MongoDbContext` singleton'dır.
- **Magic string yok:** durumlar enum, geçiş kuralları tek yerde (`ReservationStatusRules`, `ReviewStatusRules`).
- **Asenkron sorgular** ve **validation** (DTO'larda DataAnnotations + serviste iş kuralı kontrolleri).
- **Güvenlik:** silme ve durum değiştirme işlemleri POST + anti-forgery token; anahtarlar kodda değil User Secrets'ta.
- **Hata toleransı:** silinmiş ya da geçersiz referanslar hata vermez ("Silinmiş konaklama" gibi yedek metin gösterilir).

---

## MongoDB koleksiyonları ve ilişki modeli

| Koleksiyon | Kayıt | Açıklama |
|---|---:|---|
| `Districts` | 9 | Berlin bölgeleri (Mitte, Pankow, Friedrichshain-Kreuzberg ...) |
| `Categories` | 6 | Altbau Daire, Su Kenarı, Loft, Şehir Dairesi, Bahçeli Ev, Aile Evi |
| `Amenities` | 12 | Wi-Fi, mutfak, bahçe, şömine, evcil hayvan ... |
| `Houses` | 25 | Konaklamalar (görseller, olanaklar, fiyat, kapasite) |
| `AppUsers` | 30 | Müşteri kayıtları (üyelik yok, admin girer) |
| `Reservations` | 50 | Fiyat snapshot'lı, çakışmasız rezervasyonlar |
| `Reviews` | 60 | 1–5 puanlı yorumlar, moderasyon durumuyla |
| `Admins` | 1 | Yönetici hesabı |
| **Toplam** | **193** | |

```mermaid
erDiagram
    CATEGORY ||--o{ HOUSE : "CategoryId"
    DISTRICT ||--o{ HOUSE : "DistrictId"
    AMENITY }o--o{ HOUSE : "AmenityIds[]"
    HOUSE ||--o{ RESERVATION : "HouseId"
    APPUSER ||--o{ RESERVATION : "AppUserId"
    HOUSE ||--o{ REVIEW : "HouseId"
    APPUSER ||--o{ REVIEW : "AppUserId"

    HOUSE {
        string Title
        string CategoryId
        string DistrictId
        list AmenityIds
        decimal PricePerNight
        int GuestCapacity
        list Images
        bool IsPublished
        bool IsFeatured
    }
    RESERVATION {
        string HouseId
        string AppUserId
        date CheckInDate
        date CheckOutDate
        int GuestCount
        decimal NightlyPrice
        decimal TotalPrice
        enum Status
        enum PaymentStatus
    }
    REVIEW {
        string HouseId
        string AppUserId
        int Rating
        string Comment
        enum Status
    }
```

**İlişkili sorgular** (listelerde ID yerine ad gösterilir):

1. Yorum → müşteri adı
2. Konaklama → kategori adı
3. Konaklama → bölge adı
4. Rezervasyon → konaklama ve müşteri adı
5. En beğenilen konaklamalar → konaklama ve bölge adı

**Aggregation kullanımı:** puan dağılımı, en beğenilen 5 ev, ev başına ortalama puan (liste filtresi ve sıralaması),
müşteri istatistikleri (tek `$group` + `$cond`), bölge bazlı konaklama sayısı / ortalama fiyat / gelir ve dashboard
göstergeleri MongoDB pipeline'ı ile hesaplanır.

**Index'ler:** uygulama açılışında `MongoIndexInitializer` sık kullanılan sorgular için index oluşturur:

| Koleksiyon | Index | Kullanıldığı yer |
|---|---|---|
| `Houses` | `IsPublished + IsFeatured + CreatedDate` | Ziyaretçi listesi ve vitrin |
| `Houses` | `CategoryId`, `DistrictId`, `PricePerNight` | Filtreler ve benzer konaklamalar |
| `Reservations` | `HouseId + CheckInDate + CheckOutDate` | Çakışma ve müsaitlik kontrolü |
| `Reservations` | `CheckInDate`, `AppUserId` | Takvim, dashboard, müşteri istatistikleri |
| `Reviews` | `HouseId + Status`, `Status + CreatedDate` | Ev puanları, moderasyon, son 30 gün |
| `Admins` | `UserName` (unique) | Giriş |

**Örnek veri:** Uygulama ilk açılışta `Houses` koleksiyonu boşsa birbirine bağlı 193 kaydı otomatik ekler.
Rezervasyonlar bugünün tarihine göre (−150 / +60 gün) üretilir, çakışmasızdır ve kapasiteye uyar;
eski rezervasyonlar geçmişteki fiyatı taşır.

---

## Rezervasyon iş kuralları

| Kural | Uygulama |
|---|---|
| Tarih doğrulama | Çıkış girişten sonra olmalı, geçmiş tarihe rezervasyon yapılamaz |
| Kapasite | Misafir sayısı evin kapasitesini aşamaz |
| Çakışma | Aynı evde tarihleri kesişen aktif rezervasyon varsa kayıt reddedilir (`mevcut.Giriş < yeni.Çıkış && yeni.Giriş < mevcut.Çıkış`) |
| İptaller | Çakışma kontrolüne ve doluluğa dahil edilmez |
| Ücret | Gece sayısı × gecelik fiyat |
| Fiyat snapshot | Rezervasyon anındaki gecelik fiyat kayda yazılır; evin fiyatı sonradan değişse de eski rezervasyon etkilenmez |
| Durum akışı | Beklemede → Onaylandı → Tamamlandı, her aşamadan İptal; çıkış tarihi gelmeden Tamamlandı yapılamaz |
| Ödeme | Ödenmiş bir rezervasyon iptal edilirse ödeme durumu otomatik **İade edildi** olur |
| Diğer | Pasif müşteriye ve yayında olmayan eve rezervasyon açılamaz; rezervasyon silinmez, iptal edilir |

---

## Yapay zekâ entegrasyonu

AI, ayrı bir servis katmanında (`IGeminiClient` → `GeminiClient`, `IAiService` → `AiService`) yönetilir.
Üç senaryo gerçek Gemini API'si ile çalışır:

### 1. Konaklama asistanı (ziyaretçi)
1. Ziyaretçi isteğini doğal dilde yazar.
2. Gemini isteği **JSON şemasına uygun** bir filtreye çevirir (bölge, kategori, misafir, bütçe, tarih, olanaklar, puan, sıralama).
3. Bu filtre normal arama ile aynı `HouseSearchFilterDto`'yu doldurur ve sonuçlar **MongoDB'deki gerçek kayıtlardan** gelir.
4. Sonuç açıklaması arayüzün seçili dilinde gösterilir; ziyaretçi filtreleri sonradan düzenleyebilir.

### 2. Yorum analizi (admin)
- Gizlenmemiş son 80 yorumun **yalnızca metni ve puanı** gönderilir; müşteri adı gönderilmez.
- Metindeki e-posta ve telefon numaraları gönderimden önce maskelenir (`PersonalDataMasker`).
- Sayısal değerler (adet, ortalama) kodda hesaplanır; AI yalnızca duygu, özet, olumlu yönler, şikâyetler ve öneri üretir.
- Prompt injection'a karşı yorum metinleri "veri" olarak işaretlenir.

### 3. İçerik çevirisi (admin, bonus)
- Konaklama, bölge, kategori ve olanak formlarında **"Türkçeden çevir (AI)"** butonu Türkçe ad/başlık/açıklamayı İngilizce ve Almancaya çevirir.
- Özel isimler (Berlin, bölge ve sokak adları, "Altbau") çevrilmez.
- Çeviri yalnızca formu doldurur; admin kontrol edip kaydeder. Böylece her ziyarette değil, **bir kez** çevrilir ve veritabanında saklanır.
- AI hata verirse kayıt yine yapılabilir; İngilizce/Almanca alanlar boş kalırsa sitede Türkçe metin gösterilir.

### Güvenilirlik
- API anahtarı **User Secrets**'ta tutulur (`Gemini:ApiKey`), kodda ya da repoda yer almaz.
- Model adları `appsettings.json`'dadır; geçici hatalarda (429, 5xx, zaman aşımı) yedek modele geçilir.
- AI hatası istisna fırlatmaz: kullanıcıya anlaşılır bir mesaj gösterilir, **diğer tüm modüller çalışmaya devam eder**.

---

## Çoklu dil desteği

- **3 dil:** Türkçe (varsayılan), İngilizce, Almanca. Hem ziyaretçi arayüzünde hem admin panelinde üst menüden değiştirilir.
- Seçim **culture cookie** ile saklanır, sayfa geçişlerinde korunur.
- Arayüz metinleri `Resources/SharedResource.{tr,en,de}.resx` dosyalarındadır (`IHtmlLocalizer` / `IStringLocalizer`).
  Ziyaretçi sayfalarında anahtar adları (`Nav_Stays` gibi), yönetim panelinde Türkçe metnin kendisi anahtar olarak kullanılır.
- **Kapsam:** menüler, butonlar, formlar, filtreler, tablo başlıkları, durum etiketleri, onay pencereleri,
  doğrulama mesajları (DataAnnotations ve model binding), servis hata mesajları, AI mesajları ve JavaScript metinleri (grafikler, önizlemeler).
- Tarih ve sayı biçimleri de seçili dile göre değişir.
- **Veritabanı içeriği** de çevrilebilir: ad ve açıklama alanlarının `...En` ve `...De` karşılıkları vardır.
  Seçili dile göre alan seçimi tek bir yerde (`LocalizedText.Pick`) yapılır; çeviri boşsa Türkçeye düşer.
- Admin yalnızca Türkçe alanları doldurmak zorundadır, diğer diller isteğe bağlıdır.

---

## Kurulum

### Gereksinimler
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- MongoDB (yerel `mongodb://localhost:27017` ya da MongoDB Atlas)
- Google Gemini API anahtarı ([Google AI Studio](https://aistudio.google.com/)) — AI özellikleri için

### Adımlar

```bash
# 1. Repoyu klonlayın
git clone https://github.com/hasretenginrr/MYAcademy_AirbnbProject.git
cd MYAcademy_AirbnbProject/MYAcademy_AirbnbProject

# 2. Gizli ayarları User Secrets ile girin
dotnet user-secrets set "Gemini:ApiKey" "<gemini-api-anahtariniz>"
dotnet user-secrets set "DefaultAdmin:UserName" "admin"
dotnet user-secrets set "DefaultAdmin:Password" "<guclu-bir-sifre>"

# 3. Çalıştırın
dotnet run --launch-profile https
```

Uygulama `https://localhost:7154` adresinde açılır.

- İlk açılışta ilk admin hesabı User Secrets'taki bilgilerle oluşturulur ve **193 örnek kayıt** otomatik eklenir.
- Yönetim paneli: üst menüdeki **Yönetim paneli** butonu ya da `/Account/Login`.
- MongoDB bağlantısı farklıysa `appsettings.json` içindeki `MongoDbSettings:ConnectionString` değerini değiştirin.
- Örnek verileri sıfırlamak için (yalnızca Development ortamında, admin hesabı korunur):

  ```bash
  dotnet run -- --Seed:Reset=true
  ```

> Gemini anahtarı girilmezse uygulama yine çalışır; yalnızca AI özellikleri kullanıcıya uyarı gösterir.

---

## Proje durumu

Case kapsamına göre durum:

| Başlık | Durum |
|---|---|
| MongoDB veri modeli, 193 ilişkili kayıt, 5 ilişkili sorgu, aggregation | ✅ |
| Admin paneli, dashboard (9 gösterge + 2 grafik), CRUD ekranları, istatistikler | ✅ |
| Rezervasyon iş kuralları ve haftalık takvim | ✅ |
| AI: konaklama asistanı + yorum analizi | ✅ |
| Ziyaretçi arayüzü: ana sayfa, filtreli/sıralı liste (puan dahil), detay, benzer konaklamalar, tarihe göre ücret ve müsaitlik | ✅ |
| Çoklu dil: ziyaretçi arayüzü, yönetim paneli, doğrulama mesajları ve veritabanı içerikleri | ✅ |
| Bonus: AI ile içerik çevirisi | ✅ |
| Bonus: MongoDB index + aggregation | ✅ |

---

<p align="center">M&Y Akademi · 12. Dönem Bootcamp · 3. Proje</p>
