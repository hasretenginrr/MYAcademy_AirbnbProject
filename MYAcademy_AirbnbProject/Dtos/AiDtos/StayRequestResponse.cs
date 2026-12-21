namespace MYAcademy_AirbnbProject.Dtos.AiDtos
{
    public class StayRequestResponse
    {
        public string? DistrictId { get; set; }
        public string? CategoryId { get; set; }
        public int? GuestCount { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<string>? AmenityIds { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public double? MinRating { get; set; }
        public string? Sort { get; set; }
        public string? Explanation { get; set; }
    }
}
