using MYAcademy_AirbnbProject.Dtos.AiDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAiService
    {
        Task<AiResult<ReviewAnalysisDto>> AnalyzeReviewsAsync(CancellationToken cancellationToken = default);

        // Ziyaretçinin serbest metnini arama filtresine çevirir
        Task<AiResult<StayRequestDto>> ParseStayRequestAsync(string? request, CancellationToken cancellationToken = default);
    }
}
