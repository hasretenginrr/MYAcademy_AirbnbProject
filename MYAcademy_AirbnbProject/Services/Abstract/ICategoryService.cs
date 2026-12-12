using MYAcademy_AirbnbProject.Dtos.CategoryDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface ICategoryService
    {
        Task<List<ResultCategoryDto>> GetAllCategoriesAsync();

        // Düzenleme formu için kaydı getirir; kayıt yoksa veya Id geçersizse null döner
        Task<UpdateCategoryDto?> GetByIdCategoryAsync(string id);

        Task CreateCategoryAsync(CreateCategoryDto createCategoryDto);

        Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto);

        Task DeleteCategoryAsync(string id);
    }
}
