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
            new("Mitte", "Mitte", "Mitte", "Brandenburg Kapısı, Müzeler Adası ve Alexanderplatz'ın bulunduğu tarihi merkez.", "The historic centre with the Brandenburg Gate, Museum Island and Alexanderplatz.", "mitte", true),
            new("Friedrichshain-Kreuzberg", "Friedrichshain-Kreuzberg", "Friedrichshain-Kreuzberg", "East Side Gallery, kanal kıyıları ve hareketli gece hayatıyla şehrin yaratıcı yüzü.", "The city's creative side, with the East Side Gallery, canal banks and lively nightlife.", "kreuzberg", true),
            new("Charlottenburg-Wilmersdorf", "Charlottenburg-Wilmersdorf", "Charlottenburg-Wilmersdorf", "Charlottenburg Sarayı ve alışveriş caddesi Kurfürstendamm ile zarif Batı Berlin.", "Elegant West Berlin with Charlottenburg Palace and the Kurfürstendamm shopping street.", "charlottenburg", true),
            new("Pankow", "Pankow", "Pankow", "Prenzlauer Berg'in kafeleri, Altbau sokakları ve Mauerpark'ın pazar günü bit pazarı.", "Prenzlauer Berg cafés, period streets and the Sunday flea market at Mauerpark.", "pankow", true),
            new("Tempelhof-Schöneberg", "Tempelhof-Schöneberg", "Tempelhof-Schöneberg", "Eski havalimanı pistinde bisiklete binilen Tempelhofer Feld ve Schöneberg'in sakin meydanları.", "Cycle the old airport runway at Tempelhofer Feld and relax in Schöneberg's quiet squares.", "tempelhof", false),
            new("Neukölln", "Neukölln", "Neukölln", "Dünya mutfakları, çatı barları ve Landwehr Kanalı boyunca yürüyüşler.", "World cuisines, rooftop bars and walks along the Landwehr Canal.", "neukoelln", false),
            new("Steglitz-Zehlendorf", "Steglitz-Zehlendorf", "Steglitz-Zehlendorf", "Wannsee plajı, Grunewald ormanı ve villa mahalleleriyle yeşil güneybatı.", "The green south-west, with Wannsee beach, the Grunewald forest and villa quarters.", "zehlendorf", true),
            new("Treptow-Köpenick", "Treptow-Köpenick", "Treptow-Köpenick", "Müggelsee, eski Köpenick sarayı ve Spree kıyısındaki Treptower Park.", "Lake Müggelsee, old Köpenick Palace and Treptower Park on the Spree.", "koepenick", false),
            new("Spandau", "Spandau", "Spandau", "Rönesans kalesi ve kendi eski şehriyle Havel kıyısında sakin bir bölge.", "A calm district on the Havel with a Renaissance citadel and its own old town.", "spandau", false)
        };

        public static readonly IReadOnlyList<CategorySeed> Categories = new List<CategorySeed>
        {
            new("Altbau Daire", "Altbau Apartment", "Altbauwohnung", "Yüksek tavanlı, kartonpiyerli, 1900'lerden kalma Berlin daireleri.", "Berlin apartments from around 1900 with high ceilings and stucco.", "historic", true),
            new("Su Kenarı", "Waterside", "Am Wasser", "Spree, Havel ve göl kıyılarında manzaralı evler.", "Homes with a view on the Spree, the Havel and the lakes.", "lake", true),
            new("Loft", "Loft", "Loft", "Eski fabrikalardan dönüştürülmüş, geniş ve aydınlık yaşam alanları.", "Bright, open living spaces in converted factories.", "luxury", true),
            new("Şehir Dairesi", "City Apartment", "Stadtwohnung", "U-Bahn'a ve merkeze yakın, pratik daireler.", "Practical flats close to the U-Bahn and the centre.", "city", false),
            new("Bahçeli Ev", "Garden House", "Gartenhaus", "Şehrin yeşil bölgelerinde, bahçe içinde sakin evler.", "Quiet homes with gardens in the city's green areas.", "forest", false),
            new("Aile Evi", "Family Home", "Familienhaus", "Kalabalık aileler için geniş ve bahçeli evler.", "Spacious homes with gardens for larger families.", "family", false)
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
            new("Kahvaltı Dahil", "Breakfast Included", "Frühstück inklusive", "🥐"),
            new("Evcil Hayvan Kabul", "Pets Allowed", "Haustiere erlaubt", "🐾"),
            new("Şömine", "Fireplace", "Kamin", "🪵"),
            new("Göl Manzarası", "Lake View", "Seeblick", "🌊"),
            new("Bebek Yatağı", "Baby Cot", "Babybett", "👶")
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
            new("Müzeler Adası Yanında Altbau", "Altbau by Museum Island", "Altbau an der Museumsinsel",
                "Müzeler Adası'na 5 dakika yürüme mesafesinde, kartonpiyer tavanlı ve balkonlu üç odalı daire.",
                "A three-bedroom flat with stucco ceilings and a balcony, five minutes' walk from Museum Island.",
                "Altbau Daire", "Mitte", "Oranienburger Straße 12, 10178 Berlin", 210m, 6, 3, 4, 2, 140,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Çamaşır Makinesi", "Kahvaltı Dahil", "Şömine" }, 3, true, true),
            new("Spree Kıyısında Teraslı Ev", "Terrace Home on the Spree", "Terrassenwohnung an der Spree",
                "Spree Nehri'ne bakan geniş teraslı ev. Treptower Park'a yürüyerek 10 dakika.",
                "A home with a large terrace overlooking the Spree, ten minutes' walk from Treptower Park.",
                "Su Kenarı", "Treptow-Köpenick", "Puschkinallee 45, 12435 Berlin", 145m, 5, 2, 3, 1, 105,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Bahçe", "Barbekü", "Evcil Hayvan Kabul" }, 2, true, false),
            new("Wannsee'de Göl Kıyısı Villa", "Lakeside Villa at Wannsee", "Villa am Wannsee",
                "Wannsee plajına kısa yürüme mesafesinde, göl manzaralı terası olan villa.",
                "A villa with a lake-view terrace, a short walk from the Wannsee beach.",
                "Su Kenarı", "Steglitz-Zehlendorf", "Am Großen Wannsee 8, 14109 Berlin", 320m, 8, 3, 5, 2, 180,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Göl Manzarası", "Bebek Yatağı" }, 4, true, true),
            new("Spandau'da Bahçeli Küçük Ev", "Little Garden House in Spandau", "Kleines Gartenhaus in Spandau",
                "Ağaçlar arasında, kaleye 3 km mesafede küçük ev. Şömineli salon, bahçede kahvaltı.",
                "A small house among trees, 3 km from the citadel, with a fireplace and breakfast in the garden.",
                "Bahçeli Ev", "Spandau", "Gatower Straße 3, 13595 Berlin", 95m, 4, 2, 2, 1, 80,
                new[] { "Ücretsiz Otopark", "Bahçe", "Şömine", "Kahvaltı Dahil" }, 1, false, false),
            new("Alexanderplatz Şehir Dairesi", "City Flat at Alexanderplatz", "Stadtwohnung am Alexanderplatz",
                "Televizyon Kulesi'ne 5 dakika mesafede, yenilenmiş ve aydınlık daire.",
                "A renovated, bright flat five minutes from the TV Tower.",
                "Şehir Dairesi", "Mitte", "Karl-Liebknecht-Straße 29, 10178 Berlin", 110m, 3, 1, 2, 1, 55,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Çamaşır Makinesi" }, 2, true, false),
            new("Savignyplatz'da Zarif Altbau", "Elegant Altbau on Savignyplatz", "Eleganter Altbau am Savignyplatz",
                "Kitapçılar ve kafelerle çevrili meydanda, balık sırtı parkeli dört odalı daire.",
                "A four-bedroom flat with herringbone floors on a square of bookshops and cafés.",
                "Altbau Daire", "Charlottenburg-Wilmersdorf", "Grolmanstraße 21, 10623 Berlin", 260m, 8, 4, 5, 2, 190,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Çamaşır Makinesi", "Kahvaltı Dahil", "Şömine" }, 3, true, true),
            new("Köpenick Nehir Evi", "Köpenick River House", "Haus am Fluss in Köpenick",
                "Köpenick Sarayı'na yürüme mesafesinde, gün batımı manzaralı iki katlı ev.",
                "A two-storey house with sunset views, within walking distance of Köpenick Palace.",
                "Su Kenarı", "Treptow-Köpenick", "Müggelheimer Straße 7, 12555 Berlin", 135m, 4, 2, 2, 1, 90,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Mutfak", "Bahçe" }, 2, true, false),
            new("Zehlendorf Aile Evi", "Zehlendorf Family Home", "Familienhaus in Zehlendorf",
                "Sessiz bir villa sokağında, oyun bahçeli ve üç yatak odalı müstakil ev.",
                "A detached three-bedroom house with a play garden on a quiet villa street.",
                "Aile Evi", "Steglitz-Zehlendorf", "Argentinische Allee 112, 14163 Berlin", 190m, 7, 3, 4, 2, 160,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Bahçe", "Bebek Yatağı" }, 2, true, false),
            new("Prenzlauer Berg Kafeler Sokağı Dairesi", "Prenzlauer Berg Café Street Flat", "Wohnung im Kiez Prenzlauer Berg",
                "Kastanienallee'nin kafelerine iki adım, Mauerpark'a 10 dakika uzaklıkta pratik daire.",
                "A practical flat steps from the cafés of Kastanienallee and ten minutes from Mauerpark.",
                "Şehir Dairesi", "Pankow", "Kastanienallee 30, 10435 Berlin", 105m, 4, 2, 2, 1, 70,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Çamaşır Makinesi" }, 1, true, false),
            new("Kreuzberg Fabrika Loftu", "Kreuzberg Factory Loft", "Fabrikloft in Kreuzberg",
                "Eski bir matbaadan dönüştürülmüş, tuğla duvarlı ve dört metre tavanlı loft.",
                "A brick-walled loft with four-metre ceilings in a converted printing house.",
                "Loft", "Friedrichshain-Kreuzberg", "Ritterstraße 5, 10969 Berlin", 185m, 4, 1, 2, 1, 120,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Çamaşır Makinesi" }, 3, true, true),
            new("Pankow Bahçeli Aile Evi", "Pankow Family House with Garden", "Familienhaus mit Garten in Pankow",
                "Geniş bahçesi ve dört yatak odasıyla kalabalık gruplara uygun ev.",
                "A house with a large garden and four bedrooms, ideal for bigger groups.",
                "Aile Evi", "Pankow", "Grabbeallee 18, 13156 Berlin", 200m, 8, 4, 5, 2, 175,
                new[] { "Ücretsiz Wi-Fi", "Ücretsiz Otopark", "Mutfak", "Bahçe", "Barbekü", "Bebek Yatağı" }, 2, true, false),
            new("Müggelsee Manzaralı Ev", "House with Müggelsee View", "Haus mit Müggelsee-Blick",
                "Müggelsee'ye bakan terası olan, plaja 5 dakika yürüme mesafesinde ev.",
                "A house with a terrace facing Lake Müggelsee, five minutes' walk from the beach.",
                "Su Kenarı", "Treptow-Köpenick", "Fürstenwalder Damm 2, 12587 Berlin", 170m, 4, 2, 2, 1, 95,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Göl Manzarası", "Evcil Hayvan Kabul" }, 2, true, false),
            new("Havel Kıyısında Sessiz Ev", "Quiet House on the Havel", "Ruhiges Haus an der Havel",
                "Kladow iskelesine yakın, doğa ve bisiklet sevenler için sessiz bir ev.",
                "A peaceful house near the Kladow ferry pier for nature lovers and cyclists.",
                "Su Kenarı", "Spandau", "Imchenallee 14, 14089 Berlin", 130m, 4, 2, 3, 1, 85,
                new[] { "Ücretsiz Otopark", "Bahçe", "Evcil Hayvan Kabul", "Göl Manzarası" }, 2, true, false),
            new("Grunewald Aile Villası", "Grunewald Family Villa", "Familienvilla im Grunewald",
                "Orman kenarında, beş yatak odalı ve geniş bahçeli aile villası.",
                "A five-bedroom family villa with a large garden on the edge of the forest.",
                "Aile Evi", "Charlottenburg-Wilmersdorf", "Koenigsallee 61, 14193 Berlin", 390m, 10, 5, 6, 3, 260,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Bahçe", "Barbekü", "Şömine", "Bebek Yatağı" }, 4, true, true),
            new("Kollwitzplatz'da Klasik Altbau", "Classic Altbau on Kollwitzplatz", "Klassischer Altbau am Kollwitzplatz",
                "Cumartesi pazarının kurulduğu meydana bakan, restore edilmiş üç odalı daire.",
                "A restored three-bedroom flat overlooking the square with its Saturday market.",
                "Altbau Daire", "Pankow", "Kollwitzstraße 9, 10405 Berlin", 195m, 6, 3, 3, 2, 130,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Çamaşır Makinesi", "Kahvaltı Dahil" }, 2, true, false),
            new("Friedrichshain Spree Loftu", "Friedrichshain Spree Loft", "Spree-Loft in Friedrichshain",
                "East Side Gallery'ye yürüme mesafesinde, büyük pencereli endüstriyel loft.",
                "An industrial loft with large windows within walking distance of the East Side Gallery.",
                "Loft", "Friedrichshain-Kreuzberg", "Mühlenstraße 22, 10243 Berlin", 175m, 4, 2, 2, 1, 110,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak" }, 2, true, false),
            new("Gatow Doğa Evi", "Gatow Nature House", "Naturhaus in Gatow",
                "Tarlaların ve at çiftliklerinin yanında, şehirde köy havası arayanlar için ev.",
                "A house beside fields and stables for a taste of village life within the city.",
                "Bahçeli Ev", "Spandau", "Alt-Gatow 11, 14089 Berlin", 100m, 5, 2, 3, 1, 100,
                new[] { "Ücretsiz Otopark", "Bahçe", "Kahvaltı Dahil", "Evcil Hayvan Kabul" }, 1, true, false),
            new("Neukölln Bütçe Dostu Daire", "Budget-Friendly Neukölln Flat", "Günstige Wohnung in Neukölln",
                "U7 hattına yakın, kısa konaklamalar için ekonomik daire.",
                "An affordable flat near the U7 line for short stays.",
                "Şehir Dairesi", "Neukölln", "Karl-Marx-Straße 40, 12043 Berlin", 70m, 3, 1, 2, 1, 50,
                new[] { "Ücretsiz Wi-Fi", "Mutfak" }, 1, true, false),
            new("Schöneberg'de Art Nouveau Altbau", "Art Nouveau Altbau in Schöneberg", "Jugendstil-Altbau in Schöneberg",
                "Viktoria-Luise-Platz yakınında, orijinal kapıları ve çini sobası korunmuş daire.",
                "A flat near Viktoria-Luise-Platz with its original doors and tiled stove.",
                "Altbau Daire", "Tempelhof-Schöneberg", "Motzstraße 6, 10777 Berlin", 165m, 5, 2, 3, 1, 115,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Kahvaltı Dahil", "Şömine" }, 2, true, false),
            new("Tempelhof Aile Evi", "Tempelhof Family House", "Familienhaus in Tempelhof",
                "Bahçesinde meyve ağaçları olan, Tempelhofer Feld'e yakın geniş ev.",
                "A spacious house with fruit trees in the garden, close to Tempelhofer Feld.",
                "Aile Evi", "Tempelhof-Schöneberg", "Manfred-von-Richthofen-Straße 15, 12101 Berlin", 160m, 6, 3, 4, 1, 140,
                new[] { "Ücretsiz Otopark", "Mutfak", "Çamaşır Makinesi", "Bahçe", "Bebek Yatağı" }, 2, true, false),
            new("Landwehr Kanalı Dairesi", "Landwehr Canal Apartment", "Wohnung am Landwehrkanal",
                "Kanala bakan balkonu olan, kafelere ve Türk pazarına yakın küçük daire.",
                "A small flat with a balcony over the canal, near cafés and the Turkish market.",
                "Su Kenarı", "Neukölln", "Maybachufer 3, 12047 Berlin", 125m, 3, 1, 2, 1, 65,
                new[] { "Ücretsiz Wi-Fi", "Mutfak", "Kahvaltı Dahil" }, 3, true, true),
            new("Britz Bahçeli Ev", "Britz Garden House", "Gartenhaus in Britz",
                "Britzer Garten parkına yakın, büyük bahçeli ve barbekülü üç odalı ev.",
                "A three-bedroom house with a large garden and barbecue near the Britzer Garten park.",
                "Bahçeli Ev", "Neukölln", "Mohriner Allee 8, 12347 Berlin", 120m, 6, 3, 3, 1, 115,
                new[] { "Ücretsiz Otopark", "Bahçe", "Barbekü", "Evcil Hayvan Kabul" }, 1, true, false),
            new("Grunewald Yürüyüş Yolu Evi", "Grunewald Trail House", "Haus am Grunewald-Wanderweg",
                "Orman yürüyüş rotasının başında, şömineli küçük ev.",
                "A small house with a fireplace at the start of a forest trail.",
                "Bahçeli Ev", "Steglitz-Zehlendorf", "Onkel-Tom-Straße 4, 14169 Berlin", 140m, 4, 2, 3, 1, 95,
                new[] { "Ücretsiz Otopark", "Bahçe", "Şömine" }, 2, true, false),
            new("Müggelberge Aile Evi", "Müggelberge Family House", "Familienhaus an den Müggelbergen",
                "Orman kenarında, dört yatak odalı ve geniş verandalı aile evi.",
                "A four-bedroom family house with a wide veranda on the edge of the woods.",
                "Aile Evi", "Treptow-Köpenick", "Müggelheimer Damm 2, 12559 Berlin", 180m, 8, 4, 5, 2, 180,
                new[] { "Ücretsiz Otopark", "Mutfak", "Bahçe", "Barbekü", "Şömine", "Bebek Yatağı" }, 2, false, false),
            new("Schöneberg Çatı Katı Loftu", "Schöneberg Rooftop Loft", "Dachloft in Schöneberg",
                "Geniş çatı terasından şehir manzarası sunan, iki odalı modern loft.",
                "A modern two-bedroom loft with city views from a large roof terrace.",
                "Loft", "Tempelhof-Schöneberg", "Hauptstraße 10, 10827 Berlin", 155m, 5, 2, 3, 1, 110,
                new[] { "Ücretsiz Wi-Fi", "Klima", "Mutfak", "Barbekü" }, 2, true, false)
        };

        public static readonly IReadOnlyDictionary<int, string[]> ReviewComments = new Dictionary<int, string[]>
        {
            [5] = new[]
            {
                "Her şey kusursuzdu, ev fotoğraflardakinden bile güzel. Kesinlikle tekrar geleceğiz.",
                "Ev sahibi çok ilgiliydi, konum harika. U-Bahn durağına yürüyerek gittik.",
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
