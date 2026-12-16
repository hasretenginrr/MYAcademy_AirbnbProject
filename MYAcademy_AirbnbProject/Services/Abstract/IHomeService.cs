using MYAcademy_AirbnbProject.Dtos.HomeDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IHomeService
    {
        // Ziyaretçi ana sayfası: öne çıkan evler, bölgeler, kategoriler, son yorumlar
        Task<HomePageDto> GetHomePageAsync();
    }
}
