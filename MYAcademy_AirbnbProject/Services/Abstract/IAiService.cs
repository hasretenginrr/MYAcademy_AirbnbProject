using MYAcademy_AirbnbProject.Dtos.AiDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAiService
    {
        Task<AiResult<ReviewAnalysisDto>> AnalyzeReviewsAsync(CancellationToken cancellationToken = default);

        // Ziyaretçinin serbest metnini arama filtresine çevirir
        Task<AiResult<StayRequestDto>> ParseStayRequestAsync(string? request, CancellationToken cancellationToken = default);

        // Admin formu: Türkçe metinleri İngilizce ve Almancaya çevirir (aynı sırada). Sonuç taslaktır;
        // admin kontrol edip kaydeder, böylece çeviri bir kez yapılır ve veritabanında saklanır.
        Task<AiResult<List<TranslationItem>>> TranslateAsync(IReadOnlyList<string> texts, CancellationToken cancellationToken = default);
    }
}
