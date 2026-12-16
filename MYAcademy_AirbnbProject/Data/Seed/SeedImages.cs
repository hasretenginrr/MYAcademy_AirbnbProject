namespace MYAcademy_AirbnbProject.Data.Seed
{
    // Seed görselleri: Unsplash fotoğraf Id'leri (images.unsplash.com/photo-{id}), hepsi tek tek kontrol edildi.
    // Konaklamada ilk görsel (kapak) kategoriye uygun dış cephe, kalanlar iç mekân.
    public static class SeedImages
    {
        private const string BaseUrl = "https://images.unsplash.com/photo-";

        public static string Url(string photoId, int width, int height) =>
            $"{BaseUrl}{photoId}?w={width}&h={height}&fit=crop&q=80";

        // Bölge ImageKey → fotoğraf
        public static readonly IReadOnlyDictionary<string, string> Districts = new Dictionary<string, string>
        {
            ["merkez"] = "1541432901042-2d8bd64b4a9b",    // cami silueti
            ["kesan"] = "1519046904884-53103b34b206",     // Saros kıyısı
            ["uzunkopru"] = "1524231757912-21f4fe3a7200", // eski şehir dokusu
            ["enez"] = "1507525428034-b723cf961d3e",      // kumsal
            ["ipsala"] = "1473116763249-2faaef81ccda",    // delta / gün batımı
            ["havsa"] = "1527838832700-5059252407fa",     // külliye kubbeleri
            ["meric"] = "1506744038136-46273834b3fb",     // nehir
            ["lalapasa"] = "1441974231531-c6227db76b6e",  // orman
            ["suloglu"] = "1542718610-a1d656d1884c"       // doğa içinde ev
        };

        // Kategori adı → dış cephe fotoğrafları (kapak)
        public static readonly IReadOnlyDictionary<string, string[]> Exteriors = new Dictionary<string, string[]>
        {
            ["Tarihi Konak"] = new[]
            {
                "1475855581690-80accde3ae2b", "1588880331179-bc9b93a8cb5e", "1416331108676-a22ccb276e35",
                "1430285561322-7808604715df", "1505843513577-22bb7d21e455"
            },
            ["Nehir Kenarı"] = new[]
            {
                "1510798831971-661eb04b3739", "1449844908441-8829872d2607", "1568605114967-8130f3a36994",
                "1583608205776-bfd35f0d9f83"
            },
            ["Sahil Evi"] = new[]
            {
                "1564013799919-ab600027ffc6", "1580587771525-78b9dba3b914", "1582268611958-ebfd161ef9cf",
                "1600596542815-ffad4c1539a9", "1602343168117-bb8ffe3e2e9f", "1613490493576-7fde63acd811",
                "1512917774080-9991f1c4c750"
            },
            ["Şehir Dairesi"] = new[]
            {
                "1574362848149-11496d93a7c7", "1494526585095-c41746248156", "1523217582562-09d0def993a6",
                "1600047509807-ba8f99d2cdde"
            },
            ["Bağ Evi"] = new[]
            {
                "1558036117-15d82a90b9b1", "1518780664697-55e3ad937233", "1542718610-a1d656d1884c"
            },
            ["Aile Evi"] = new[]
            {
                "1570129477492-45c003edd2be", "1576941089067-2de3c901e126", "1572120360610-d971b9d7767c",
                "1598228723793-52759bba239c", "1605276374104-dee2a0ed3cd6", "1599809275671-b5942cabc7a2"
            }
        };

        // Kategoride karşılık yoksa kullanılacak dış cephe
        public static readonly string[] FallbackExteriors = Exteriors.Values.SelectMany(x => x).ToArray();

        // İç mekân (salon, mutfak, yatak odası, banyo)
        public static readonly string[] Interiors =
        {
            "1493809842364-78817add7ffb", "1484154218962-a197022b5858", "1505691938895-1758d7feb511",
            "1501183638710-841dd1904471", "1502672260266-1c1ef2d93688", "1540518614846-7eded433c457",
            "1507089947368-19c1da9775ae", "1522708323590-d24dbb6b0267", "1554995207-c18c203602cb",
            "1595526114035-0d45ed16cfbf", "1600607687939-ce8a6c25118c", "1560448204-e02f11c3d0e2",
            "1631049307264-da0ec9d70304", "1615873968403-89e068629265", "1600210492486-724fe5c67fb0",
            "1531835551805-16d864c8d311", "1567767292278-a4f21aa2d36e", "1600607687644-c7171b42498f",
            "1617806118233-18e1de247200", "1600566752355-35792bedcfea", "1502005229762-cf1b2da7c5d6",
            "1503174971373-b1f69850bded", "1586023492125-27b2c045efd7", "1604014237800-1c9102c219da"
        };
    }
}
