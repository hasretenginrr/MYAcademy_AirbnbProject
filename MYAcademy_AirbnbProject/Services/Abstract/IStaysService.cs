using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.StaysDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IStaysService
    {
        // Ziyaretçi liste sayfası: filtreyi düzeltir (geçersiz tarih, aralık dışı sayı, pasif seçenek),
        // SearchAsync ile arar ve form seçeneklerini ekler. Hatalı girdi hata değil uyarı üretir.
        Task<StaysPageDto> GetStaysPageAsync(HouseSearchFilterDto filter, string? q = null);

        // Ziyaretçi detay sayfası; tarih (ve misafir) verilirse ücret + müsaitlik hesaplanır.
        // Ev yoksa veya yayında değilse null.
        Task<StayDetailDto?> GetStayDetailAsync(string id, DateTime? checkIn = null, DateTime? checkOut = null, int? guestCount = null);
    }
}
