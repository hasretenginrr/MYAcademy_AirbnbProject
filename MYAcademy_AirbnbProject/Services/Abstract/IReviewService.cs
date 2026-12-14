using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();

        Task<GetByIdReviewDto?> GetByIdReviewAsync(string id);

        Task CreateReviewAsync(CreateReviewDto createReviewDto);

        Task DeleteReviewAsync(string id);

        Task<string?> ChangeStatusAsync(string id, ReviewStatus newStatus);

        Task<ReviewStatisticsDto> GetStatisticsAsync();
    }
}
