using MYAcademy_AirbnbProject.Localization;
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    // Create ve Update formlarının ortak alanları.
    // Ortak form partial'ı (_HouseFormFields) ve servis bu arayüz üzerinden çalışır; form iki kez yazılmaz.
    public interface IHouseFormDto
    {
        string Title { get; set; }
        string? TitleEn { get; set; }
        string? TitleDe { get; set; }
        string Description { get; set; }
        string? DescriptionEn { get; set; }
        string? DescriptionDe { get; set; }
        string CategoryId { get; set; }
        string DistrictId { get; set; }
        string Address { get; set; }
        decimal PricePerNight { get; set; }
        int GuestCapacity { get; set; }
        int BedroomCount { get; set; }
        int BedCount { get; set; }
        int BathroomCount { get; set; }
        int SquareMeters { get; set; }
        List<string> Images { get; set; }
        List<string> AmenityIds { get; set; }
        bool IsPublished { get; set; }
        bool IsFeatured { get; set; }
    }

    // Görsel listesi kuralları tek yerde; Create ve Update DTO'ları Validate içinde bunu çağırır.
    public static class HouseFormRules
    {
        public const int MaxImages = 10;
        public const int MaxImageUrlLength = 500;

        public static IEnumerable<ValidationResult> ValidateImages(IHouseFormDto dto)
        {
            var urls = (dto.Images ?? new()).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

            if (urls.Count == 0)
                yield return new ValidationResult(AppText.Get("En az bir görsel URL'si girin."), [nameof(IHouseFormDto.Images)]);

            if (urls.Count > MaxImages)
                yield return new ValidationResult(AppText.Get("En fazla {0} görsel eklenebilir.", MaxImages), [nameof(IHouseFormDto.Images)]);

            foreach (var url in urls)
            {
                var isHttp = Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
                             && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

                if (!isHttp || url.Length > MaxImageUrlLength)
                {
                    yield return new ValidationResult(AppText.Get("Geçersiz görsel adresi: {0}", url), [nameof(IHouseFormDto.Images)]);
                    yield break;
                }
            }
        }
    }
}
