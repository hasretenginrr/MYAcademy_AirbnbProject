using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class HouseSearchFilterDto
    {
        public string? DistrictId { get; set; }

      public  string? CategoryId { get; set; }

       public int? GuestCount { get; set; }

       public  decimal? MinPrice { get; set; }
       public decimal? MaxPrice { get; set; }

        public List<string> AmenityIds { get; set; } = new();

       public DateTime? CheckIn { get; set; }
      public DateTime? CheckOut{ get; set; }

        // En düşük ortalama puan (onaylı yorumlar); yorumu olmayan evler bu filtrede elenir
        public double? MinRating { get; set; }

        public HouseSortOption Sort { get; set; }

    }
}
