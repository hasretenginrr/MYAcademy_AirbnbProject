using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllDistrictsAsync();

        Task CreateReviewAsync(CreateReviewDto createReviewDto);

        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);

        Task DeleteReviewAsync(string id);

        Task<GetByIdReviewDto> GetyByIdReviewAsync(string id);

        Task<double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();

        Task<List<ResultReviewWithAppUserDto>> GetAllReviewsWithAppUsersAsync();

    }
}
