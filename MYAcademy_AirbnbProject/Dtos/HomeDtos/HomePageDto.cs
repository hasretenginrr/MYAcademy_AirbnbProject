using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Localization;

namespace MYAcademy_AirbnbProject.Dtos.HomeDtos
{
    // Ziyaretçi ana sayfası: tek istekte tüm bölümlerin verisi
    public class HomePageDto
    {
        public const int FeaturedCount = 6;
        public const int DistrictCount = 4;
        public const int ReviewCount = 3;

        public List<ResultHouseDto> FeaturedHouses { get; set; } = new();

        public List<HomeDistrictDto> Districts { get; set; } = new();

        public List<HomeCategoryDto> Categories { get; set; } = new();

        public List<HomeReviewDto> Reviews { get; set; } = new();

        // Hızlı arama formundaki bölge listesi (tüm bölgeler, ada göre)
        public List<HomeDistrictDto> DistrictOptions { get; set; } = new();

        public int PublishedHouseCount { get; set; }

        public int DistrictWithHouseCount { get; set; }

        // Onaylı yorumların ortalaması; yorum yoksa null
        public double? AverageRating { get; set; }
    }

    public class HomeDistrictDto
    {
        public string DistrictId { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        // Sadece yayındaki konaklamalar sayılır
        public int HouseCount { get; set; }
    }

    public class HomeCategoryDto
    {
        public string CategoryId { get; set; }

        public string Name { get; set; }

        // CategoryIcons kataloğundaki SVG path'leri; ikon yoksa null
        public string? IconSvg { get; set; }

        public int HouseCount { get; set; }
    }

    public class HomeReviewDto
    {
        public string Comment { get; set; }

        public int Rating { get; set; }

        // Gizlilik: "Ayşe Y." biçiminde, soyadın sadece baş harfi; müşteri silinmişse null
        public string? AuthorName { get; set; }

        public string? HouseId { get; set; }

        public string? HouseTitle { get; set; }

        public DateTime CreatedDate { get; set; }

        public static HomeReviewDto From(ResultReviewDto review) => new()
        {
            Comment = review.Comment,
            Rating = review.Rating,
            AuthorName = CustomerLabels.ShortName(review.CustomerFullName),
            HouseId = review.HouseId,
            HouseTitle = review.HouseDisplayTitle,
            CreatedDate = review.CreatedDate
        };
    }

    // Ortak yorum kartı (_ReviewCard): ana sayfada ev linki, detay sayfasında yorum tarihi gösterilir
    public record ReviewCardDto(HomeReviewDto Review, bool ShowHouse);
}
