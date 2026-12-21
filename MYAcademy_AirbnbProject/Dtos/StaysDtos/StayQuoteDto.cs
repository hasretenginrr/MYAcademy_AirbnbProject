namespace MYAcademy_AirbnbProject.Dtos.StaysDtos
{
    // Detay sayfasındaki fiyat kartı: seçilen tarih/misafire göre ücret ve müsaitlik.
    // Hesap sunucuda yapılır; sayfa JavaScript olmadan da çalışır (GET formu).
    public class StayQuoteDto
    {
        public DateTime? CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public int? GuestCount { get; set; }

        public StayQuoteStatus Status { get; set; } = StayQuoteStatus.NotRequested;

        public int Nights { get; set; }

        public decimal NightlyPrice { get; set; }

        public decimal TotalPrice => Nights * NightlyPrice;

        // Önümüzdeki dolu aralıklar: ziyaretçi müsait tarihi kolay bulsun
        public List<(DateTime CheckIn, DateTime CheckOut)> BookedRanges { get; set; } = new();
    }

    public enum StayQuoteStatus
    {
        NotRequested,
        Available,
        Unavailable,
        OneDate,
        PastDate,
        InvalidDates,
        TooManyGuests
    }
}
