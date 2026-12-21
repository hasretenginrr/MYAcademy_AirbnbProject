using MYAcademy_AirbnbProject.Dtos.HomeDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Dtos.StaysDtos
{
    public class StayDetailDto
    {
        public ResultHouseDto House { get; set; } = null!;
        public List<HouseFormOption> Amenities { get; set; } = new();

        // Sadece onaylı yorumlar, en yeni üstte
        public List<HomeReviewDto> Reviews { get; set; } = new();

        public List<ResultHouseDto> SimilarHouses { get; set; } = new();

        // Tarih seçilince ücret ve müsaitlik (seçilmediyse Status = NotRequested)
        public StayQuoteDto Quote { get; set; } = new();

        // Onaylı yorumların ortalaması; yorum yoksa null ("0 puan" gibi görünmesin)
        public double? AverageRating =>
            Reviews.Count > 0 ? Math.Round(Reviews.Average(x => x.Rating), 1, MidpointRounding.AwayFromZero) : null;
    }
}
