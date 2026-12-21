using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {  
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
    
        Task<UpdateReservationDto?> GetByIdReservationAsync(string id);

        Task<ResultReservationDto?> GetReservationDetailAsync(string id);

        Task<ReservationCalendarDto> GetWeeklyCalendarAsync(DateTime? startDate);
      
        Task<ReservationFormOptionsDto> GetFormOptionsAsync();
    
        Task<Dictionary<string, string>> CreateReservationAsync(CreateReservationDto createReservationDto);

        Task<Dictionary<string, string>> UpdateReservationAsync(UpdateReservationDto updateReservationDto);
      
        Task<string?> ChangeStatusAsync(string id, ReservationStatus newStatus);

        Task<string?> ChangePaymentStatusAsync(string id, PaymentStatus newPaymentStatus);

        // Ziyaretçi detay sayfası: tarih aralığında iptal edilmemiş rezervasyon yoksa true (çakışma koşulu ortak)
        Task<bool> IsAvailableAsync(string houseId, DateTime checkIn, DateTime checkOut);

        // Ziyaretçi detay sayfası: bugünden sonraki dolu aralıklar (iptaller hariç), en yakın üstte
        Task<List<(DateTime CheckIn, DateTime CheckOut)>> GetUpcomingBookedRangesAsync(string houseId, int limit);
    }
}
