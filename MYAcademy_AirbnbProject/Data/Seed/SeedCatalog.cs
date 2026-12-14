namespace MYAcademy_AirbnbProject.Data.Seed
{
    public record DistrictSeed(string Name, string? NameEn, string? NameDe, string Description, string? DescriptionEn, string ImageKey, bool Featured);

    public record CategorySeed(string Name, string? NameEn, string? NameDe, string Description, string? DescriptionEn, string Icon, bool Featured);

    public record AmenitySeed(string Name, string? NameEn, string? NameDe, string Icon);

    public record CustomerSeed(string FirstName, string LastName, string Country, string PhonePrefix, bool IsActive);

    public record HouseSeed(
        string Title, string? TitleEn, string? TitleDe, string Description, string? DescriptionEn,
        string Category, string District, string Address, decimal Price,
        int Guests, int Bedrooms, int Beds, int Baths, int SquareMeters,
        string[] Amenities, int ImageCount, bool Published, bool Featured);

    public static class SeedCatalog
    {
        public static readonly IReadOnlyList<DistrictSeed> Districts = new List<DistrictSeed>
        {
            new("Merkez", "Central Edirne", "Edirne Zentrum", "Selimiye Camii, Eski Cami ve Karaağaç'ın bulunduğu tarihi merkez.", "The historic centre with the Selimiye Mosque, the Old Mosque and Karaağaç.", "merkez", true),
            new("Keşan", "Kesan", "Keşan", "Saros Körfezi'ne yakın, canlı çarşısıyla bilinen ilçe.", "A lively market town close to the Gulf of Saros.", "kesan", true),
            new("Uzunköprü", "Uzunkopru", "Uzunköprü", "Osmanlı döneminden kalma 174 kemerli tarihi taş köprüsüyle ünlü.", "Famous for its 174-arch Ottoman stone bridge.", "uzunkopru", false),
            new("Enez", "Enez", "Enez", "Ege kıyısında, antik kalesi ve kumsallarıyla sakin bir sahil ilçesi.", "A quiet Aegean coastal town with an ancient castle and sandy beaches.", "enez", true),
            new("İpsala", "Ipsala", null, "Meriç deltası ve pirinç tarlalarıyla bilinen sınır ilçesi.", null, "ipsala", false),
            new("Havsa", "Havsa", null, "Sokullu Mehmet Paşa Külliyesi'ne ev sahipliği yapan küçük ilçe.", null, "havsa", false),
            new("Meriç", "Meric", null, "Meriç Nehri kıyısında, doğa ve kuş gözlemi için ideal.", null, "meric", false),
            new("Lalapaşa", "Lalapasa", null, "Yıldız Dağları eteklerinde, dolmenleriyle ünlü köy ilçesi.", null, "lalapasa", false),
            new("Süloğlu", "Suloglu", null, "Barajı ve yeşil doğasıyla hafta sonu kaçamaklarına uygun.", null, "suloglu", false)
        };

        public static readonly IReadOnlyList<CategorySeed> Categories = new List<CategorySeed>
        {
            new("Tarihi Konak", "Historic Mansion", "Historisches Herrenhaus", "Restore edilmiş Osmanlı konaklarında otantik konaklama.", "Authentic stays in restored Ottoman mansions.", "historic", true),
            new("Nehir Kenarı", "Riverside", "Am Fluss", "Tunca ve Meriç nehirlerine yürüme mesafesinde evler.", "Homes within walking distance of the Tunca and Meriç rivers.", "lake", true),
            new("Sahil Evi", "Beach House", "Strandhaus", "Enez kıyısında denize sıfır yazlıklar.", "Seafront summer houses on the Enez coast.", "beach", false),
            new("Şehir Dairesi", "City Apartment", null, "Merkezde, çarşıya ve camilere yakın daireler.", null, "city", false),
            new("Bağ Evi", "Vineyard House", "Weinberghaus", "Kırsalda, bağlar arasında huzurlu evler.", null, "forest", false),
            new("Aile Evi", "Family Home", null, "Kalabalık aileler için geniş ve bahçeli evler.", null, "family", false)
        };

        public static readonly IReadOnlyList<AmenitySeed> Amenities = new List<AmenitySeed>
        {
            new("Ücretsiz Wi-Fi", "Free Wi-Fi", "Kostenloses WLAN", "📶"),
            new("Klima", "Air Conditioning", "Klimaanlage", "❄️"),
            new("Ücretsiz Otopark", "Free Parking", "Kostenloser Parkplatz", "🅿️"),
            new("Mutfak", "Kitchen", "Küche", "🍳"),
            new("Çamaşır Makinesi", "Washing Machine", "Waschmaschine", "🧺"),
            new("Bahçe", "Garden", "Garten", "🌳"),
            new("Barbekü", "Barbecue", "Grill", "🔥"),
            new("Kahvaltı Dahil", "Breakfast Included", null, "🥐"),
            new("Evcil Hayvan Kabul", "Pets Allowed", "Haustiere erlaubt", "🐾"),
            new("Şömine", "Fireplace", "Kamin", "🪵"),
            new("Deniz Manzarası", "Sea View", "Meerblick", "🌊"),
            new("Bebek Yatağı", "Baby Cot", null, "👶")
        };

        public static readonly IReadOnlyList<CustomerSeed> Customers = new List<CustomerSeed>
        {
            new("Ayşe", "Yılmaz", "Türkiye", "+90 532", true),
            new("Mehmet", "Demir", "Türkiye", "+90 533", true),
            new("Ivan", "Petrov", "Bulgaristan", "+359 88", true),
            new("Anna", "Schmidt", "Almanya", "+49 151", true),
            new("John", "Carter", "Birleşik Krallık", "+44 7700", false),
            new("Zeynep", "Kaya", "Türkiye", "+90 535", true),
            new("Emre", "Şahin", "Türkiye", "+90 536", true),
            new("Elif", "Çelik", "Türkiye", "+90 537", true),
            new("Burak", "Arslan", "Türkiye", "+90 538", true),
            new("Selin", "Koç", "Türkiye", "+90 539", true),
            new("Can", "Öztürk", "Türkiye", "+90 541", true),
            new("Merve", "Aydın", "Türkiye", "+90 542", true),
            new("Hakan", "Polat", "Türkiye", "+90 543", true),
            new("Deniz", "Erdoğan", "Türkiye", "+90 544", true),
            new("Gizem", "Kurt", "Türkiye", "+90 545", true),
            new("Onur", "Özdemir", "Türkiye", "+90 546", true),
            new("Ece", "Yıldız", "Türkiye", "+90 547", true),
            new("Serkan", "Aksoy", "Türkiye", "+90 548", false),
            new("Buse", "Kılıç", "Türkiye", "+90 549", true),
            new("Oğuz", "Turan", "Türkiye", "+90 551", true),
            new("Georgi", "Dimitrov", "Bulgaristan", "+359 87", true),
            new("Maria", "Ivanova", "Bulgaristan", "+359 89", true),
            new("Nikos", "Papadopoulos", "Yunanistan", "+30 694", true),
            new("Eleni", "Georgiou", "Yunanistan", "+30 697", true),
            new("Lukas", "Müller", "Almanya", "+49 160", true),
            new("Sophie", "Wagner", "Almanya", "+49 170", true),
            new("Thomas", "Becker", "Almanya", "+49 176", true),
            new("Emma", "de Vries", "Hollanda", "+31 6", true),
            new("Oliver", "Smith", "Birleşik Krallık", "+44 7800", true),
            new("Kemal", "Bulut", "Türkiye", "+90 552", true)
        };

        public static readonly IReadOnlyList<HouseSeed> Houses = new List<HouseSeed>
        {
            new("Selimiye Manzaralı Tarihi Konak", "Historic Mansion with Selimiye View", "Historisches Herrenhaus mit Selimiye-Blick",
                "Selimiye Camii'ne 5 dakika yürüme mesafesinde, 19. yüzyıldan kalma restore edilmiş taş konak. Avlusunda sabah kahvesi, akşam cami manzarası.",
                "A restored 19th-century stone mansion five minutes' walk from the Selimiye Mosque.",
                "Tarihi Konak", "Merkez", "Saraçlar Caddesi No: 12, Merkez", 3500m, 6, 3, 4, 2, 180,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Kahvaltı Dahil", "Şömine" }, 3, true, true),
            new("Tunca Kıyısında Bahçeli Ev", "Garden House by the Tunca River", null,
                "Tunca Nehri'ne bakan, geniş bahçeli ve barbekülü müstakil ev. Karaağaç'a bisikletle 10 dakika.", null,
                "Nehir Kenarı", "Merkez", "Karaağaç Yolu No: 45, Merkez", 2200m, 5, 2, 3, 1, 120,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Bahçe", "Barbekü", "Evcil Hayvan Kabul" }, 2, true, false),
            new("Enez'de Denize Sıfır Yazlık", "Beachfront Summer House in Enez", "Strandhaus direkt am Meer in Enez",
                "Kumsala 50 metre, deniz manzaralı terasıyla yazlık. Enez Kalesi'ne kısa yürüme mesafesi.",
                "Fifty metres from the beach, with a sea-view terrace near Enez Castle.",
                "Sahil Evi", "Enez", "Sahil Yolu No: 8, Enez", 4200m, 8, 3, 5, 2, 150,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Deniz Manzarası", "Bebek Yatağı" }, 4, true, true),
            new("Uzunköprü Bağ Evi", null, null,
                "Bağlar arasında, tarihi köprüye 3 km mesafede taş ev. Şömineli salon, köy kahvaltısı.", null,
                "Bağ Evi", "Uzunköprü", "Bağlar Mevkii No: 3, Uzunköprü", 1500m, 4, 2, 2, 1, 90,
                new[] { "Ücretsiz Otopark", "Bahçe", "Şömine", "Kahvaltı Dahil" }, 1, false, false),
            new("Saraçlar'da Şehir Dairesi", "City Flat on Saraçlar Street", null,
                "Çarşının kalbinde, Ali Paşa Çarşısı'na 2 dakika mesafede yenilenmiş daire.", null,
                "Şehir Dairesi", "Merkez", "Saraçlar Caddesi No: 48 D: 3, Merkez", 1400m, 3, 1, 2, 1, 65,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Çamaşır Makinesi" }, 2, true, false),
            new("Kaleiçi Taş Konak", "Stone Mansion in Kaleiçi", "Steinhaus in Kaleiçi",
                "Kaleiçi'nin dar sokaklarında, ahşap tavanlı ve avlulu dört odalı konak.",
                "A four-bedroom courtyard mansion with wooden ceilings in the old town.",
                "Tarihi Konak", "Merkez", "Maarif Caddesi No: 21, Kaleiçi", 3900m, 8, 4, 5, 3, 220,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Bahçe", "Kahvaltı Dahil", "Şömine" }, 3, true, true),
            new("Karaağaç Nehir Evi", "Karaağaç River House", null,
                "Meriç Köprüsü'ne yürüme mesafesinde, gün batımı manzaralı iki katlı ev.", null,
                "Nehir Kenarı", "Merkez", "Lozan Caddesi No: 7, Karaağaç", 2600m, 4, 2, 2, 1, 95,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Mutfak", "Bahçe" }, 2, true, false),
            new("Edirne Merkez Aile Evi", "Family Home in Central Edirne", null,
                "Kalabalık aileler için oyun bahçeli, üç yatak odalı müstakil ev.", null,
                "Aile Evi", "Merkez", "Talatpaşa Bulvarı No: 112, Merkez", 2400m, 7, 3, 4, 2, 160,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Bahçe", "Bebek Yatağı" }, 2, true, false),
            new("Keşan Çarşı Dairesi", "Keşan Market Flat", null,
                "Keşan çarşısına yürüme mesafesinde, Saros'a 20 dakika uzaklıkta pratik daire.", null,
                "Şehir Dairesi", "Keşan", "Cumhuriyet Caddesi No: 30, Keşan", 1100m, 4, 2, 2, 1, 85,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak" }, 1, true, false),
            new("Keşan Bağ Evi", "Keşan Vineyard House", "Weinberghaus in Keşan",
                "Bağların ortasında, terasında şarap tadımı yapılabilen taş ev.", null,
                "Bağ Evi", "Keşan", "Yerlisu Köyü No: 5, Keşan", 1700m, 5, 2, 3, 1, 110,
                new[] { "Ücretsiz Otopark", "Bahçe", "Barbekü", "Şömine" }, 2, true, false),
            new("Keşan Bahçeli Aile Evi", "Keşan Family House with Garden", null,
                "Geniş bahçesi ve dört yatak odasıyla kalabalık gruplara uygun ev.", null,
                "Aile Evi", "Keşan", "Yeni Mahalle No: 18, Keşan", 2000m, 8, 4, 5, 2, 170,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Mutfak", "Bahçe", "Barbekü", "Bebek Yatağı" }, 2, true, false),
            new("Enez Kale Manzaralı Ev", "Enez House with Castle View", null,
                "Enez Kalesi'ne bakan terası olan, sahile 5 dakika yürüme mesafesinde ev.", null,
                "Sahil Evi", "Enez", "Kale Sokak No: 2, Enez", 3100m, 4, 2, 2, 1, 90,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Deniz Manzarası" }, 2, true, false),
            new("Gala Gölü Kıyısında Ev", "House by Lake Gala", "Haus am Gala-See",
                "Gala Gölü Milli Parkı'na komşu, kuş gözlemcileri için sessiz bir ev.", null,
                "Nehir Kenarı", "Enez", "Gala Yolu No: 14, Enez", 1900m, 4, 2, 3, 1, 85,
                new[] { "Ücretsiz Otopark", "Bahçe", "Evcil Hayvan Kabul" }, 2, true, false),
            new("Enez Sahil Aile Villası", "Enez Beach Family Villa", "Familienvilla am Strand von Enez",
                "Beş yatak odalı, denize sıfır, geniş bahçeli aile villası.",
                "A five-bedroom seafront family villa with a large garden.",
                "Aile Evi", "Enez", "Altınkum Sahili No: 1, Enez", 5200m, 10, 5, 6, 3, 240,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Bahçe", "Barbekü", "Deniz Manzarası", "Bebek Yatağı" }, 4, true, true),
            new("Tarihi Köprü Yanında Konak", "Mansion by the Historic Bridge", null,
                "Uzunköprü'nün tarihi taş köprüsüne bakan, restore edilmiş üç odalı konak.", null,
                "Tarihi Konak", "Uzunköprü", "Köprü Başı No: 9, Uzunköprü", 2700m, 6, 3, 3, 2, 140,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Kahvaltı Dahil" }, 2, true, false),
            new("Ergene Kıyısında Ev", "House on the Ergene", null,
                "Ergene Nehri kenarında, balık tutmaya uygun iskelesi olan sakin ev.", null,
                "Nehir Kenarı", "Uzunköprü", "Ergene Mahallesi No: 22, Uzunköprü", 1600m, 4, 2, 2, 1, 80,
                new[] { "Ücretsiz Otopark", "Bahçe", "Barbekü" }, 1, true, false),
            new("İpsala Çeltik Tarlası Evi", "Ipsala Rice Field House", null,
                "Çeltik tarlalarının ortasında, köy hayatını deneyimlemek isteyenler için ev.", null,
                "Bağ Evi", "İpsala", "Sarıcaali Köyü No: 11, İpsala", 1300m, 5, 2, 3, 1, 100,
                new[] { "Ücretsiz Otopark", "Bahçe", "Kahvaltı Dahil", "Evcil Hayvan Kabul" }, 1, true, false),
            new("İpsala Merkez Dairesi", "Ipsala Central Flat", null,
                "Sınır kapısına yakın, kısa konaklamalar için ekonomik daire.", null,
                "Şehir Dairesi", "İpsala", "Atatürk Caddesi No: 40, İpsala", 950m, 3, 1, 2, 1, 60,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak" }, 1, true, false),
            new("Sokullu Külliyesi Yakınında Konak", "Mansion near the Sokullu Complex", null,
                "Mimar Sinan eseri Sokullu Külliyesi'ne yürüme mesafesinde taş konak.", null,
                "Tarihi Konak", "Havsa", "Külliye Sokak No: 6, Havsa", 2300m, 5, 2, 3, 2, 130,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Kahvaltı Dahil", "Şömine" }, 2, true, false),
            new("Havsa Aile Evi", "Havsa Family House", null,
                "Bahçesinde meyve ağaçları olan, çocuklu aileler için geniş ev.", null,
                "Aile Evi", "Havsa", "Hacıismail Mahallesi No: 15, Havsa", 1800m, 6, 3, 4, 1, 140,
                new[] { "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Bahçe", "Bebek Yatağı" }, 2, true, false),
            new("Meriç Nehri Kuş Gözlem Evi", "Meriç River Birdwatching House", "Vogelbeobachtungshaus am Meriç",
                "Meriç deltasına bakan, dürbünlü terası olan küçük doğa evi.",
                "A small nature house with a terrace overlooking the Meriç delta.",
                "Nehir Kenarı", "Meriç", "Nehir Yolu No: 3, Meriç", 1700m, 3, 1, 2, 1, 70,
                new[] { "Ücretsiz Otopark", "Bahçe", "Kahvaltı Dahil" }, 3, true, true),
            new("Meriç Bahçeli Köy Evi", "Meriç Village House", null,
                "Köy meydanına yakın, büyük bahçeli ve barbekülü üç odalı ev.", null,
                "Bağ Evi", "Meriç", "Küplü Köyü No: 8, Meriç", 1400m, 6, 3, 3, 1, 120,
                new[] { "Ücretsiz Otopark", "Bahçe", "Barbekü", "Evcil Hayvan Kabul" }, 1, true, false),
            new("Lalapaşa Dolmen Yolu Taş Ev", "Stone House on the Dolmen Trail", null,
                "Tarih öncesi dolmenlere yürüyüş rotası üzerinde, şömineli taş ev.", null,
                "Bağ Evi", "Lalapaşa", "Hacılar Köyü No: 4, Lalapaşa", 1600m, 4, 2, 3, 1, 95,
                new[] { "Ücretsiz Otopark", "Bahçe", "Şömine" }, 2, true, false),
            new("Yıldız Dağları Eteğinde Aile Evi", "Family Home at the Foot of the Strandzha", null,
                "Orman kenarında, dört yatak odalı ve geniş verandalı aile evi.", null,
                "Aile Evi", "Lalapaşa", "Orman Yolu No: 2, Lalapaşa", 2100m, 8, 4, 5, 2, 180,
                new[] { "Ücretsiz Otopark", "Mutfak", "Bahçe", "Barbekü", "Şömine", "Bebek Yatağı" }, 2, false, false),
            new("Süloğlu Baraj Manzaralı Ev", "Süloğlu Dam View House", null,
                "Süloğlu Barajı'na bakan, piknik ve yürüyüş için ideal bahçeli ev.", null,
                "Nehir Kenarı", "Süloğlu", "Baraj Yolu No: 10, Süloğlu", 1800m, 5, 2, 3, 1, 110,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Bahçe", "Barbekü" }, 2, true, false)
        };

        public static readonly IReadOnlyDictionary<int, string[]> ReviewComments = new Dictionary<int, string[]>
        {
            [5] = new[]
            {
                "Her şey kusursuzdu, ev fotoğraflardakinden bile güzel. Kesinlikle tekrar geleceğiz.",
                "Ev sahibi çok ilgiliydi, konum harika. Selimiye'ye yürüyerek gittik.",
                "Temiz, ferah ve huzurlu. Kahvaltı muhteşemdi.",
                "Ailecek çok keyifli bir hafta geçirdik, çocuklar bahçeye bayıldı.",
                "Manzara inanılmaz, gün batımını terastan izlemek paha biçilemezdi.",
                "Tarihi dokusu korunmuş, konforlu bir ev. Herkese tavsiye ederim."
            },
            [4] = new[]
            {
                "Genel olarak çok memnun kaldık, sadece Wi-Fi biraz yavaştı.",
                "Konum ve temizlik çok iyi, mutfak eşyaları biraz eksikti.",
                "Güzel bir ev, otopark biraz dar ama sorun olmadı.",
                "Rahat ve sessiz bir konaklamaydı, fiyatına göre gayet iyi.",
                "Ev sahibi yardımseverdi, giriş saatinde biraz bekledik."
            },
            [3] = new[]
            {
                "Ortalama bir deneyimdi, fotoğraflar evi olduğundan büyük gösteriyor.",
                "Konum iyi ama ev biraz bakımsızdı.",
                "Fiyatına göre beklentimi tam karşılamadı, yine de idare eder."
            },
            [2] = new[]
            {
                "Klima çalışmıyordu, yaz sıcağında zor geçti.",
                "Temizlik yetersizdi, banyoda sorunlar vardı."
            },
            [1] = new[]
            {
                "Ev ilandaki gibi değildi, çok hayal kırıklığı yaşadık.",
                "Giriş yaparken kimseye ulaşamadık, kötü bir deneyimdi."
            }
        };
    }
}
