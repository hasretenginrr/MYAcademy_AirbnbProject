namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    // Konaklama formundaki seçim listeleri (kategori, bölge, olanak)
    public class HouseFormOptionsDto
    {
        // Controller ile view arasında ViewData anahtarı (magic string tekrarlanmasın)
        public const string ViewDataKey = nameof(HouseFormOptionsDto);

        public List<HouseFormOption> Categories { get; set; } = new();

        public List<HouseFormOption> Districts { get; set; } = new();

        public List<HouseFormOption> Amenities { get; set; } = new();
    }

    // Pasif kayıtlar da listelenir (düzenlenen evin mevcut seçimi kaybolmasın), ekranda "pasif" diye işaretlenir.
    public record HouseFormOption(string Id, string Name, string? Icon, bool IsActive);
}
