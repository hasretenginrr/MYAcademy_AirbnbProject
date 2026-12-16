using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MYAcademy_AirbnbProject.Dtos.AiDtos;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class GeminiClient : IGeminiClient
    {
        public const string BaseUrl = "https://generativelanguage.googleapis.com/";

        private const string ApiKeyHeader = "x-goog-api-key";
        private const string JsonMimeType = "application/json";

        private static readonly JsonSerializerOptions ResultOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly HttpClient _httpClient;
        private readonly GeminiSettings _settings;
        private readonly ILogger<GeminiClient> _logger;

        public GeminiClient(HttpClient httpClient, IOptions<GeminiSettings> options, ILogger<GeminiClient> logger)
        {
            _httpClient = httpClient;
            _settings = options.Value;
            _logger = logger;
            _httpClient.Timeout = Timeout.InfiniteTimeSpan;
        }

        public bool IsConfigured => !string.IsNullOrWhiteSpace(_settings.ApiKey);

        public async Task<AiResult<T>> GenerateJsonAsync<T>(string systemInstruction, string userContent, object responseSchema, CancellationToken cancellationToken = default)
        {
            if (!IsConfigured)
                return AiResult<T>.Fail(AiErrors.NotConfigured);

            var body = new
            {
                systemInstruction = new { parts = new[] { new { text = systemInstruction } } },
                contents = new[] { new { role = "user", parts = new[] { new { text = userContent } } } },
                generationConfig = new
                {
                    responseMimeType = JsonMimeType,
                    responseSchema,
                    temperature = _settings.Temperature
                }
            };

            var models = new[] { _settings.Model }
                .Concat(_settings.FallbackModels)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            AiResult<T> result = AiResult<T>.Fail(AiErrors.Unavailable);
            foreach (var model in models)
            {
                var (attempt, isTransient) = await SendAsync<T>(model, body, cancellationToken);
                if (attempt.Success || !isTransient)
                    return attempt;

                result = attempt;
            }
            return result;
        }

        private async Task<(AiResult<T> Result, bool IsTransient)> SendAsync<T>(string model, object body, CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{model}:generateContent")
            {
                Content = JsonContent.Create(body)
            };
            request.Headers.Add(ApiKeyHeader, _settings.ApiKey);

            using var attemptTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            attemptTimeout.CancelAfter(TimeSpan.FromSeconds(_settings.TimeoutSeconds));

            try
            {
                using var response = await _httpClient.SendAsync(request, attemptTimeout.Token);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Gemini isteği başarısız oldu. Model: {Model}, durum kodu: {StatusCode}", model, (int)response.StatusCode);
                    return (AiResult<T>.Fail(ErrorFor(response.StatusCode)), IsTransient(response.StatusCode));
                }

                await using var stream = await response.Content.ReadAsStreamAsync(attemptTimeout.Token);
                using var document = await JsonDocument.ParseAsync(stream, cancellationToken: attemptTimeout.Token);

                var text = ExtractText(document.RootElement);
                if (string.IsNullOrWhiteSpace(text))
                {
                    _logger.LogWarning("Gemini boş cevap döndürdü. Model: {Model}", model);
                    return (AiResult<T>.Fail(AiErrors.InvalidResponse), true);
                }

                var value = JsonSerializer.Deserialize<T>(text, ResultOptions);
                return value is null ? (AiResult<T>.Fail(AiErrors.InvalidResponse), true) : (AiResult<T>.Ok(value), false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("Gemini isteği {Seconds} saniyede zaman aşımına uğradı. Model: {Model}", _settings.TimeoutSeconds, model);
                return (AiResult<T>.Fail(AiErrors.Timeout), true);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Gemini servisine bağlanılamadı. Model: {Model}", model);
                return (AiResult<T>.Fail(AiErrors.Unavailable), true);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Gemini cevabı beklenen JSON şemasına uymuyor. Model: {Model}", model);
                return (AiResult<T>.Fail(AiErrors.InvalidResponse), true);
            }
        }

        private static bool IsTransient(HttpStatusCode statusCode) =>
            statusCode == HttpStatusCode.TooManyRequests || (int)statusCode >= 500;

        private static string ErrorFor(HttpStatusCode statusCode) => statusCode switch
        {
            HttpStatusCode.TooManyRequests => AiErrors.QuotaExceeded,
            HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.NotFound => AiErrors.Misconfigured,
            _ => AiErrors.Unavailable
        };

        private static string? ExtractText(JsonElement root)
        {
            if (!root.TryGetProperty("candidates", out var candidates) || candidates.ValueKind != JsonValueKind.Array || candidates.GetArrayLength() == 0)
                return null;

            if (!candidates[0].TryGetProperty("content", out var content) || !content.TryGetProperty("parts", out var parts))
                return null;

            return string.Concat(parts.EnumerateArray()
                .Where(p => !(p.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True))
                .Select(p => p.TryGetProperty("text", out var text) ? text.GetString() : null));
        }
    }
}
