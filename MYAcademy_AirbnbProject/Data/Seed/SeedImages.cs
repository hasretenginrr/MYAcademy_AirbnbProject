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
            ["mitte"] = "1764470741172-ea441f349ddf", // Bode Müzesi ve Spree
            ["kreuzberg"] = "1611924355783-4e55e01373f0", // Oberbaum Köprüsü
            ["charlottenburg"] = "1586804257780-6874ce8151f6", // Charlottenburg Sarayı
            ["pankow"] = "1475452524438-d6a4a3f6fdc3", // Prenzlauer Berg sokağı
            ["tempelhof"] = "1667145040277-945bdb81c6b5", // Tempelhofer Feld pisti
            ["neukoelln"] = "1636194206943-fac5b0f4d54e", // kanal kıyısı
            ["zehlendorf"] = "1612881075573-fcdf431f7e11", // Wannsee
            ["koepenick"] = "1612881076429-e85cf5c5cb6b", // nehir gezi teknesi
            ["spandau"] = "1669413541850-b246f62f4386" // Spandau Kalesi
        };

        // Kategori adı → dış cephe fotoğrafları (kapak)
        public static readonly IReadOnlyDictionary<string, string[]> Exteriors = new Dictionary<string, string[]>
        {
            ["Altbau Daire"] = new[]
            {
                "1685151651730-bf2da73f8083", "1640432342187-6f87f270b188", "1640432341934-578d21439579",
                "1640432342159-f837d870dcce", "1686012224555-1f0d0dfca4bf"
            },
            ["Su Kenarı"] = new[]
            {
                "1619348322414-26659e6882b2", "1605891927013-1a334c4414ae", "1671462121150-bf6fc259cc10",
                "1605631975984-ff0e3ae28197", "1449844908441-8829872d2607", "1786007214445-a1080ffa83de"
            },
            ["Loft"] = new[]
            {
                "1788855704523-49fdc4a7e23a", "1738346229549-63abde72d5dd", "1651081800677-03b384057428"
            },
            ["Şehir Dairesi"] = new[]
            {
                "1664813953897-ada06817c48c", "1681751864665-f07e8a462c49", "1693645762630-3925229b809d",
                "1664813954641-1ffcb7b55fd1"
            },
            ["Bahçeli Ev"] = new[]
            {
                "1588880331179-bc9b93a8cb5e", "1572120360610-d971b9d7767c", "1576941089067-2de3c901e126",
                "1568605114967-8130f3a36994"
            },
            ["Aile Evi"] = new[]
            {
                "1598228723793-52759bba239c", "1605276374104-dee2a0ed3cd6", "1570129477492-45c003edd2be",
                "1430285561322-7808604715df", "1475855581690-80accde3ae2b"
            }
        };

        // Kategoride karşılık yoksa kullanılacak dış cephe
        public static readonly string[] FallbackExteriors = Exteriors.Values.SelectMany(x => x).ToArray();

        // İç mekân (salon, mutfak, yatak odası, banyo)
        public static readonly string[] Interiors =
        {
            "1598718544285-7180f670198b", "1585128792103-0b591f96512e", "1585128833500-ec98262cb4f5",
            "1585128833421-cb27e4911276", "1662379940109-1026a0dcfe95", "1617817643768-8855fc457e3a",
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
