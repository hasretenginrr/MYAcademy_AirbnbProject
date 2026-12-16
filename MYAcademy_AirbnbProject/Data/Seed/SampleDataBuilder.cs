using MongoDB.Bson;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Enums;

namespace MYAcademy_AirbnbProject.Data.Seed
{
    public record SampleData(
        List<District> Districts,
        List<Category> Categories,
        List<Amenity> Amenities,
        List<AppUser> AppUsers,
        List<House> Houses,
        List<Reservation> Reservations,
        List<Review> Reviews);

    public class SampleDataBuilder
    {
        public const int ReservationCount = 50;
        public const int ReviewCount = 60;

        private const int PastWindowDays = 150;
        private const int FutureWindowDays = 60;
        private const int OldPriceAfterDays = 60;
        private const decimal OldPriceRatio = 0.9m;
        private const double NearTodayShare = 0.4;

        private readonly Random _random = new(2026);
        private readonly DateTime _today;

        public SampleDataBuilder(DateTime today)
        {
            _today = DateTime.SpecifyKind(today.Date, DateTimeKind.Utc);
        }

        public SampleData Build()
        {
            var districts = SeedCatalog.Districts.Select(x => new District
            {
                DistrictId = NewId(),
                DistrictName = x.Name,
                DistrictNameEn = x.NameEn,
                DistrictNameDe = x.NameDe,
                Description = x.Description,
                DescriptionEn = x.DescriptionEn,
                ImageUrl = SeedImages.Url(SeedImages.Districts[x.ImageKey], 800, 600),
                IsFeatured = x.Featured
            }).ToList();

            var categories = SeedCatalog.Categories.Select(x => new Category
            {
                CategoryId = NewId(),
                CategoryName = x.Name,
                CategoryNameEn = x.NameEn,
                CategoryNameDe = x.NameDe,
                Description = x.Description,
                DescriptionEn = x.DescriptionEn,
                Icon = x.Icon,
                IsFeatured = x.Featured
            }).ToList();

            var amenities = SeedCatalog.Amenities.Select(x => new Amenity
            {
                AmenityId = NewId(),
                AmenityName = x.Name,
                AmenityNameEn = x.NameEn,
                AmenityNameDe = x.NameDe,
                Icon = x.Icon
            }).ToList();

            var appUsers = BuildAppUsers();
            var houses = BuildHouses(districts, categories, amenities);
            var reservations = BuildReservations(houses, appUsers);
            var reviews = BuildReviews(reservations, houses, appUsers);

            return new SampleData(districts, categories, amenities, appUsers, houses, reservations, reviews);
        }

        private List<AppUser> BuildAppUsers()
        {
            return SeedCatalog.Customers.Select((x, i) => new AppUser
            {
                AppUserId = NewId(),
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = $"{Slug(x.FirstName)}.{Slug(x.LastName)}@example.com",
                PhoneNumber = $"{x.PhonePrefix} 000 {i + 1:00} {i + 1:00}",
                Country = x.Country,
                IsActive = x.IsActive,
                CreatedDate = _today.AddDays(-(200 + _random.Next(0, 220))).AddHours(_random.Next(8, 22))
            }).ToList();
        }

        private List<House> BuildHouses(List<District> districts, List<Category> categories, List<Amenity> amenities)
        {
            var districtIds = districts.ToDictionary(x => x.DistrictName, x => x.DistrictId);
            var categoryIds = categories.ToDictionary(x => x.CategoryName, x => x.CategoryId);
            var amenityIds = amenities.ToDictionary(x => x.AmenityName, x => x.AmenityId);

            // Aynı kategorideki evler sırayla farklı kapak alsın
            var coverCounters = new Dictionary<string, int>();

            return SeedCatalog.Houses.Select((x, i) =>
            {
                var exteriors = SeedImages.Exteriors.GetValueOrDefault(x.Category) ?? SeedImages.FallbackExteriors;
                var order = coverCounters.GetValueOrDefault(x.Category);
                coverCounters[x.Category] = order + 1;

                var photoIds = new List<string> { exteriors[order % exteriors.Length] };
                photoIds.AddRange(Enumerable.Range(0, x.ImageCount - 1)
                    .Select(n => SeedImages.Interiors[(i * 3 + n) % SeedImages.Interiors.Length]));

                var images = photoIds.Select(id => SeedImages.Url(id, 1200, 800)).ToList();

                return new House
                {
                    HouseId = NewId(),
                    Title = x.Title,
                    TitleEn = x.TitleEn,
                    TitleDe = x.TitleDe,
                    Description = x.Description,
                    DescriptionEn = x.DescriptionEn,
                    DistrictId = districtIds[x.District],
                    CategoryId = categoryIds[x.Category],
                    Address = x.Address,
                    PricePerNight = x.Price,
                    GuestCapacity = x.Guests,
                    BedroomCount = x.Bedrooms,
                    BedCount = x.Beds,
                    BathroomCount = x.Baths,
                    SquareMeters = x.SquareMeters,
                    Images = images,
                    ImageUrl = images[0],
                    AmenityIds = x.Amenities.Select(a => amenityIds[a]).ToList(),
                    IsPublished = x.Published,
                    IsFeatured = x.Featured,
                    CreatedDate = _today.AddDays(-(180 + i * 3))
                };
            }).ToList();
        }

        private List<Reservation> BuildReservations(List<House> houses, List<AppUser> appUsers)
        {
            var bookableHouses = houses.Where(x => x.IsPublished).ToList();
            var activeUsers = appUsers.Where(x => x.IsActive).ToList();
            var loyalUsers = activeUsers.Take(4).ToList();
            var occupied = houses.ToDictionary(x => x.HouseId, _ => new List<(DateTime In, DateTime Out)>());
            var reservations = new List<Reservation>();

            while (reservations.Count < ReservationCount)
            {
                var house = bookableHouses[_random.Next(bookableHouses.Count)];
                var nights = PickNights();
                var checkIn = _random.NextDouble() < NearTodayShare
                    ? _today.AddDays(_random.Next(-3, 8))
                    : _today.AddDays(_random.Next(-PastWindowDays, FutureWindowDays));
                var checkOut = checkIn.AddDays(nights);

                if (occupied[house.HouseId].Any(x => x.In < checkOut && checkIn < x.Out))
                    continue;

                var status = PickStatus(checkIn, checkOut);
                var isPast = checkOut <= _today;

                var userPool = isPast ? appUsers : activeUsers;
                var user = _random.NextDouble() < 0.3 ? loyalUsers[_random.Next(loyalUsers.Count)] : userPool[_random.Next(userPool.Count)];

                var nightlyPrice = (_today - checkIn).Days > OldPriceAfterDays
                    ? Math.Round(house.PricePerNight * OldPriceRatio / 50m) * 50m
                    : house.PricePerNight;

                var createdDate = checkIn.AddDays(-_random.Next(5, 40)).AddHours(_random.Next(8, 22));
                if (createdDate > DateTime.UtcNow)
                    createdDate = DateTime.UtcNow;

                reservations.Add(new Reservation
                {
                    ReservationId = NewId(),
                    HouseId = house.HouseId,
                    AppUserId = user.AppUserId,
                    CheckInDate = checkIn,
                    CheckOutDate = checkOut,
                    GuestCount = _random.Next(1, house.GuestCapacity + 1),
                    NightlyPrice = nightlyPrice,
                    TotalPrice = nightlyPrice * nights,
                    CreatedDate = createdDate,
                    Status = status,
                    PaymentStatus = PickPaymentStatus(status, checkIn)
                });

                if (status != ReservationStatus.Cancelled)
                    occupied[house.HouseId].Add((checkIn, checkOut));
            }

            return reservations.OrderBy(x => x.CheckInDate).ToList();
        }

        private List<Review> BuildReviews(List<Reservation> reservations, List<House> houses, List<AppUser> appUsers)
        {
            var reviews = reservations
                .Where(x => x.Status == ReservationStatus.Completed)
                .Select(x => NewReview(x.HouseId, x.AppUserId, x.CheckOutDate.AddDays(_random.Next(1, 6))))
                .ToList();

            var publishedHouses = houses.Where(x => x.IsPublished).ToList();

            while (reviews.Count < ReviewCount)
            {
                var house = publishedHouses[_random.Next(publishedHouses.Count)];
                var user = appUsers[_random.Next(appUsers.Count)];
                var date = _today.AddDays(-_random.Next(PastWindowDays + 10, 365));
                reviews.Add(NewReview(house.HouseId, user.AppUserId, date));
            }

            return reviews.OrderBy(x => x.CreatedDate).ToList();
        }

        private Review NewReview(string houseId, string appUserId, DateTime date)
        {
            var rating = PickRating();
            var comments = SeedCatalog.ReviewComments[rating];
            var createdDate = date.AddHours(_random.Next(9, 23));

            return new Review
            {
                ReviewId = NewId(),
                HouseId = houseId,
                AppUserId = appUserId,
                Rating = rating,
                Comment = comments[_random.Next(comments.Length)],
                CreatedDate = createdDate > DateTime.UtcNow ? DateTime.UtcNow : createdDate,
                Status = PickReviewStatus(rating)
            };
        }

        private int PickNights()
        {
            var roll = _random.NextDouble();
            return roll switch
            {
                < 0.15 => 1,
                < 0.45 => 2,
                < 0.70 => 3,
                < 0.85 => 4,
                < 0.95 => 5,
                _ => 7
            };
        }

        private ReservationStatus PickStatus(DateTime checkIn, DateTime checkOut)
        {
            var roll = _random.NextDouble();

            if (checkOut <= _today)
                return roll < 0.85 ? ReservationStatus.Completed : ReservationStatus.Cancelled;

            if (checkIn <= _today)
                return ReservationStatus.Confirmed;

            return roll switch
            {
                < 0.40 => ReservationStatus.Pending,
                < 0.85 => ReservationStatus.Confirmed,
                _ => ReservationStatus.Cancelled
            };
        }

        private PaymentStatus PickPaymentStatus(ReservationStatus status, DateTime checkIn)
        {
            return status switch
            {
                ReservationStatus.Completed => PaymentStatus.Paid,
                ReservationStatus.Confirmed when checkIn <= _today => PaymentStatus.Paid,
                ReservationStatus.Confirmed => _random.NextDouble() < 0.6 ? PaymentStatus.Paid : PaymentStatus.Unpaid,
                ReservationStatus.Cancelled => _random.NextDouble() < 0.5 ? PaymentStatus.Refunded : PaymentStatus.Unpaid,
                _ => PaymentStatus.Unpaid
            };
        }

        private int PickRating()
        {
            var roll = _random.NextDouble();
            return roll switch
            {
                < 0.45 => 5,
                < 0.75 => 4,
                < 0.88 => 3,
                < 0.95 => 2,
                _ => 1
            };
        }

        private ReviewStatus PickReviewStatus(int rating)
        {
            var roll = _random.NextDouble();

            if (rating <= 2 && roll < 0.3)
                return ReviewStatus.Hidden;

            return roll < 0.8 ? ReviewStatus.Approved : ReviewStatus.Pending;
        }

        private static string NewId() => ObjectId.GenerateNewId().ToString();

        private static string Slug(string value)
        {
            var map = new Dictionary<char, string>
            {
                ['ç'] = "c", ['ğ'] = "g", ['ı'] = "i", ['ö'] = "o", ['ş'] = "s", ['ü'] = "u", [' '] = ""
            };

            return string.Concat(value.ToLowerInvariant().Select(c => map.TryGetValue(c, out var r) ? r : c.ToString()));
        }
    }
}
