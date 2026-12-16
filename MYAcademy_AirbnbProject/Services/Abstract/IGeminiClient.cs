using MYAcademy_AirbnbProject.Dtos.AiDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IGeminiClient
    {
        bool IsConfigured { get; }

        Task<AiResult<T>> GenerateJsonAsync<T>(string systemInstruction, string userContent, object responseSchema, CancellationToken cancellationToken = default);
    }
}
