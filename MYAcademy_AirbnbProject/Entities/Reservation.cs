using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Entities
{
    public class Reservation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]

        public string ReservationId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }
        public decimal NightlyPrice { get; set; }
        public int GuestCount { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [BsonRepresentation(BsonType.String)]
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        [BsonRepresentation(BsonType.String)]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

    }
}
