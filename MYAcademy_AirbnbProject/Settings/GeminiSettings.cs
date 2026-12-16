namespace MYAcademy_AirbnbProject.Settings
{
    public class GeminiSettings
    {
        public const string SectionName = "Gemini";

        public string? ApiKey { get; set; }

        public string Model { get; set; } = "gemini-3.5-flash-lite";

        public string[] FallbackModels { get; set; } = [];

        public int TimeoutSeconds { get; set; } = 15;

        public double Temperature { get; set; } = 0.2;
    }
}
