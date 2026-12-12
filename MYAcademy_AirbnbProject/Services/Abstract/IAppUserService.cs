using MYAcademy_AirbnbProject.Dtos.AppUserDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();

        // Düzenleme formu için kaydı getirir; kayıt yoksa veya Id geçersizse null döner
        Task<UpdateAppUserDto?> GetByIdAppUserAsync(string id);

        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);

        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);

        Task DeleteAppUserAsync(string id);
    }
}
