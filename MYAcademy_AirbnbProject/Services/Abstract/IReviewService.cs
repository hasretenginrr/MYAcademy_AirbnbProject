using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();

        Task<List<ResultReviewWithAppUserDto>> GetAllReviewsWithAppUsersAsync();

        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);

        Task CreateReviewAsync(CreateReviewDto createReviewDto);

        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);

        Task DeleteReviewAsync(string id);

        Task<double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();
    }
}