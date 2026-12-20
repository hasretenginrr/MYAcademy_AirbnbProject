using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        // Kategori ve bölge adlarıyla birlikte (ilişkili sorgu); en yeni kayıt üstte
        Task<List<ResultHouseDto>> GetAllHousesAsync();

        // Düzenleme formu için kaydı getirir; kayıt yoksa veya Id geçersizse null döner
        Task<UpdateHouseDto?> GetByIdHouseAsync(string id);

        // Formdaki kategori, bölge ve olanak seçenekleri
        Task<HouseFormOptionsDto> GetFormOptionsAsync();

        // Seçilen kategori/bölge veritabanında var mı? Alan adı → hata mesajı döner (boşsa sorun yok)
        Task<Dictionary<string, string>> ValidateReferencesAsync(IHouseFormDto dto);

        Task CreateHouseAsync(CreateHouseDto createHouseDto);

        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);

        Task DeleteHouseAsync(string id);

        Task TogglePublishedAsync(string id);

        Task ToggleFeaturedAsync(string id);

        Task<List<ResultHouseDto>> SearchAsync(HouseSearchFilterDto filter);

        // Ziyaretçi detay sayfası: ev yoksa, Id geçersizse veya yayında değilse null döner
        Task<ResultHouseDto?> GetPublishedHouseAsync(string id);
    }
}
