namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ReservationFormOptionsDto
    {
        public const string ViewDataKey = nameof(ReservationFormOptionsDto);

        public List<ReservationHouseOption> Houses { get; set; } = new();

        public List<ReservationCustomerOption> Customers { get; set; } = new();
    }

    public record ReservationHouseOption(string Id, string Title, decimal PricePerNight, int GuestCapacity);

    public record ReservationCustomerOption(string Id, string FullName);
}
