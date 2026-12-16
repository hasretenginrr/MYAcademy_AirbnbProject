using MYAcademy_AirbnbProject.Constants;
using MYAcademy_AirbnbProject.Dtos.HomeDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    // Ana sayfa kendi sorgusunu yazmaz: mevcut servisleri birleştirir.
    // Yayın kuralı (sadece IsPublished) HouseService.SearchAsync'te; burada tekrar edilmez.
    public class HomeService : IHomeService
    {
        private const int MinReviewRating = 4;

        private readonly IHouseService _houseService;
        private readonly IDistrictService _districtService;
        private readonly ICategoryService _categoryService;
        private readonly IReviewService _reviewService;

        public HomeService(IHouseService houseService, IDistrictService districtService,
            ICategoryService categoryService, IReviewService reviewService)
        {
            _houseService = houseService;
            _districtService = districtService;
            _categoryService = categoryService;
            _reviewService = reviewService;
        }

        public async Task<HomePageDto> GetHomePageAsync()
        {
            // Önerilen sıralama: önce öne çıkanlar, sonra en yeniler
            var houses = await _houseService.SearchAsync(new HouseSearchFilterDto { Sort = HouseSortOption.Recommended });
            var districts = (await _districtService.GetAllDistrictsAsync()).Where(x => x.IsActive).ToList();
            var categories = (await _categoryService.GetAllCategoriesAsync()).Where(x => x.IsActive).ToList();
            var approvedReviews = (await _reviewService.GetAllReviewsAsync())
                .Where(x => x.Status == ReviewStatus.Approved)
                .ToList();

            // Sayımlar sadece yayındaki evlerden (admin istatistiği tüm evleri sayar, ziyaretçi görmediğini saymamalı)
            var houseCountByDistrict = houses.Where(x => x.DistrictId is not null)
                .GroupBy(x => x.DistrictId!).ToDictionary(g => g.Key, g => g.Count());
            var houseCountByCategory = houses.Where(x => x.CategoryId is not null)
                .GroupBy(x => x.CategoryId!).ToDictionary(g => g.Key, g => g.Count());

            var districtItems = districts.Select(x => new HomeDistrictDto
            {
                DistrictId = x.DistrictId,
                Name = x.DisplayName,
                Description = x.DisplayDescription,
                ImageUrl = x.ImageUrl,
                IsFeatured = x.IsFeatured,
                HouseCount = houseCountByDistrict.GetValueOrDefault(x.DistrictId)
            }).ToList();

            return new HomePageDto
            {
                FeaturedHouses = houses.Take(HomePageDto.FeaturedCount).ToList(),

                // Önce vitrine alınan bölgeler, sonra en çok konaklaması olanlar; boş bölge gösterilmez
                Districts = districtItems
                    .Where(x => x.HouseCount > 0)
                    .OrderByDescending(x => x.IsFeatured)
                    .ThenByDescending(x => x.HouseCount)
                    .Take(HomePageDto.DistrictCount)
                    .ToList(),

                Categories = categories
                    .Select(x => new HomeCategoryDto
                    {
                        CategoryId = x.CategoryId,
                        Name = x.DisplayName,
                        IconSvg = CategoryIcons.Find(x.Icon)?.SvgPaths,
                        HouseCount = houseCountByCategory.GetValueOrDefault(x.CategoryId)
                    })
                    .Where(x => x.HouseCount > 0)
                    .OrderByDescending(x => x.HouseCount)
                    .ToList(),

                // Yorumlar zaten en yeni üstte geliyor; ana sayfada olumlu ve dolu yorumlar
                Reviews = approvedReviews
                    .Where(x => x.Rating >= MinReviewRating && !string.IsNullOrWhiteSpace(x.Comment))
                    .Take(HomePageDto.ReviewCount)
                    .Select(x => new HomeReviewDto
                    {
                        Comment = x.Comment,
                        Rating = x.Rating,
                        AuthorName = ShortName(x.CustomerFullName),
                        HouseId = x.HouseId,
                        HouseTitle = x.HouseDisplayTitle,
                        CreatedDate = x.CreatedDate
                    })
                    .ToList(),

                DistrictOptions = districtItems.OrderBy(x => x.Name).ToList(),
                PublishedHouseCount = houses.Count,
                DistrictWithHouseCount = houseCountByDistrict.Count,
                AverageRating = approvedReviews.Count > 0 ? Math.Round(approvedReviews.Average(x => x.Rating), 1) : null
            };
        }

        // "Ayşe Yılmaz" → "Ayşe Y."; ad bulunamazsa null (view çevrili "Misafir" yazar)
        private static string? ShortName(string? fullName)
        {
            var parts = (fullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return parts.Length switch
            {
                0 => null,
                1 => parts[0],
                _ => $"{parts[0]} {parts[^1][0]}."
            };
        }
    }
}
