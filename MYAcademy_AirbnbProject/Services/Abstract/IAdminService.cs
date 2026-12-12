using MYAcademy_AirbnbProject.Dtos.AdminDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAdminService
    {
        Task<ResultAdminDto?> ValidateCredentialsAsync(LoginAdminDto loginDto);
    }
}
