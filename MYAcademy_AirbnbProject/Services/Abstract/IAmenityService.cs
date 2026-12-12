using MYAcademy_AirbnbProject.Dtos.AmenityDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAmenityService
    {
        Task<List<ResultAmenityDto>> GetAllAmenitiesAsync();

        // Düzenleme formu için kaydı getirir; kayıt yoksa veya Id geçersizse null döner
        Task<UpdateAmenityDto?> GetByIdAmenityAsync(string id);

        Task CreateAmenityAsync(CreateAmenityDto createAmenityDto);

        Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto);

        Task DeleteAmenityAsync(string id);
    }
}
