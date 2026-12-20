using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.StaysDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IStaysService
    {
        // Ziyaretçi liste sayfası: filtreyi düzeltir (geçersiz tarih, aralık dışı sayı, pasif seçenek),
        // SearchAsync ile arar ve form seçeneklerini ekler. Hatalı girdi hata değil uyarı üretir.
        Task<StaysPageDto> GetStaysPageAsync(HouseSearchFilterDto filter, string? q = null);

        
        Task<StayDetailDto?> GetStayDetailAsync(string id);
    }
}
