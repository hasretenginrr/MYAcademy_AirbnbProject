using MYAcademy_AirbnbProject.Dtos.AiDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAiService
    {
        Task<AiResult<ReviewAnalysisDto>> AnalyzeReviewsAsync(CancellationToken cancellationToken = default);
    }
}
