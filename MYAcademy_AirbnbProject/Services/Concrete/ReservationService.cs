using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMapper _mapper;

        public ReservationService(MongoDbContext context, IMapper mapper)
        {
            _reservationCollection = context.Reservations;
            _houseCollection = context.Houses;
            _appUserCollection = context.AppUsers;
            _mapper = mapper;
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var reservations = await _reservationCollection.Find(x => true)
                .SortByDescending(x => x.CheckInDate)
                .ToListAsync();

            return await ToResultWithNamesAsync(reservations);
        }

        public async Task<ResultReservationDto?> GetReservationDetailAsync(string id)
        {
            var value = await FindAsync(id);
            if (value is null)
                return null;

            var values = await ToResultWithNamesAsync(new List<Reservation> { value });
            return values[0];
        }

        private async Task<List<ResultReservationDto>> ToResultWithNamesAsync(List<Reservation> reservations)
        {
            var houseIds = ValidIds(reservations.Select(x => x.HouseId));
            var appUserIds = ValidIds(reservations.Select(x => x.AppUserId));

            var houses = await _houseCollection.Find(x => houseIds.Contains(x.HouseId)).ToListAsync();
            var appUsers = await _appUserCollection.Find(x => appUserIds.Contains(x.AppUserId)).ToListAsync();

            var houseTitles = houses.ToDictionary(x => x.HouseId, x => LocalizedText.Pick(x.Title, x.TitleEn, x.TitleDe));
            var customerNames = appUsers.ToDictionary(x => x.AppUserId, x => $"{x.FirstName} {x.LastName}");

            var values = _mapper.Map<List<ResultReservationDto>>(reservations);

            foreach (var item in values)
            {
                item.HouseDisplayTitle = item.HouseId is not null ? houseTitles.GetValueOrDefault(item.HouseId) : null;
                item.CustomerFullName = item.AppUserId is not null ? customerNames.GetValueOrDefault(item.AppUserId) : null;
            }

            return values;
        }

        public async Task<ReservationCalendarDto> GetWeeklyCalendarAsync(DateTime? startDate)
        {
            var start = AsDate(startDate ?? DateTime.Today);
            var end = start.AddDays(ReservationCalendarDto.DayCount);

            var reservations = await _reservationCollection.Find(x =>
                    x.Status != ReservationStatus.Cancelled
                    && x.CheckInDate < end
                    && start < x.CheckOutDate)
                .SortBy(x => x.CheckInDate)
                .ToListAsync();

            var reservedHouseIds = ValidIds(reservations.Select(x => x.HouseId));
            var houses = await _houseCollection.Find(x => x.IsPublished || reservedHouseIds.Contains(x.HouseId)).ToListAsync();

            var appUserIds = ValidIds(reservations.Select(x => x.AppUserId));
            var customerNames = (await _appUserCollection.Find(x => appUserIds.Contains(x.AppUserId)).ToListAsync())
                .ToDictionary(x => x.AppUserId, x => $"{x.FirstName} {x.LastName}");

            var byHouse = reservations.ToLookup(x => x.HouseId);
            var days = Enumerable.Range(0, ReservationCalendarDto.DayCount).Select(i => start.AddDays(i)).ToList();

            var rows = houses
                .Select(house => new CalendarHouseRow
                {
                    HouseId = house.HouseId,
                    Title = LocalizedText.Pick(house.Title, house.TitleEn, house.TitleDe),
                    IsPublished = house.IsPublished,
                    Segments = BuildSegments(byHouse[house.HouseId].ToList(), days, start, end, customerNames)
                })
                .OrderBy(x => x.Title)
                .ToList();

            var occupancy = days
                .Select((_, i) => rows.Count == 0 ? 0 : (int)Math.Round(100.0 * rows.Count(r => IsOccupied(r, i)) / rows.Count))
                .ToList();

            return new ReservationCalendarDto
            {
                StartDate = start,
                Days = days,
                Rows = rows,
                OccupancyPercents = occupancy
            };
        }

        private static List<CalendarSegment> BuildSegments(List<Reservation> reservations, List<DateTime> days,
            DateTime start, DateTime end, Dictionary<string, string> customerNames)
        {
            var segments = new List<CalendarSegment>();

            foreach (var day in days)
            {
                var r = reservations.FirstOrDefault(x => x.CheckInDate <= day && day < x.CheckOutDate);
                var last = segments.LastOrDefault();

                if (r is not null && last?.ReservationId == r.ReservationId)
                {
                    segments[^1] = last with { Span = last.Span + 1 };
                    continue;
                }

                segments.Add(r is null
                    ? new CalendarSegment(1)
                    : new CalendarSegment(1, r.ReservationId, customerNames.GetValueOrDefault(r.AppUserId), r.Status, r.GuestCount,
                        r.CheckInDate, r.CheckOutDate, ContinuesBefore: r.CheckInDate < start, ContinuesAfter: r.CheckOutDate > end));
            }

            return segments;
        }

        private static bool IsOccupied(CalendarHouseRow row, int dayIndex)
        {
            var position = 0;
            foreach (var segment in row.Segments)
            {
                if (dayIndex < position + segment.Span)
                    return !segment.IsEmpty;
                position += segment.Span;
            }
            return false;
        }

        public async Task<UpdateReservationDto?> GetByIdReservationAsync(string id)
        {
            var value = await FindAsync(id);
            return value is null ? null : _mapper.Map<UpdateReservationDto>(value);
        }

        public async Task<ReservationFormOptionsDto> GetFormOptionsAsync()
        {
            var houses = await _houseCollection.Find(x => x.IsPublished).ToListAsync();
            var appUsers = await _appUserCollection.Find(x => x.IsActive).ToListAsync();

            return new ReservationFormOptionsDto
            {
                Houses = houses
                    .Select(x => new ReservationHouseOption(x.HouseId, LocalizedText.Pick(x.Title, x.TitleEn, x.TitleDe), x.PricePerNight, x.GuestCapacity))
                    .OrderBy(x => x.Title).ToList(),
                Customers = appUsers
                    .Select(x => new ReservationCustomerOption(x.AppUserId, $"{x.FirstName} {x.LastName}"))
                    .OrderBy(x => x.FullName).ToList()
            };
        }

        public async Task<Dictionary<string, string>> CreateReservationAsync(CreateReservationDto dto)
        {
            var errors = new Dictionary<string, string>();

            var checkIn = AsDate(dto.CheckInDate!.Value);
            var checkOut = AsDate(dto.CheckOutDate!.Value);
            var guestCount = dto.GuestCount!.Value;

            ValidateDates(checkIn, checkOut, mustNotBePast: true, errors,
                nameof(CreateReservationDto.CheckInDate), nameof(CreateReservationDto.CheckOutDate));

            var house = ObjectId.TryParse(dto.HouseId, out _)
                ? await _houseCollection.Find(x => x.HouseId == dto.HouseId).FirstOrDefaultAsync()
                : null;

            if (house is null || !house.IsPublished)
                errors[nameof(CreateReservationDto.HouseId)] = AppText.Get("Seçilen konaklama bulunamadı veya yayında değil.");
            else if (guestCount > house.GuestCapacity)
                errors[nameof(CreateReservationDto.GuestCount)] = AppText.Get("Bu konaklama en fazla {0} misafir alabilir.", house.GuestCapacity);

            var appUser = ObjectId.TryParse(dto.AppUserId, out _)
                ? await _appUserCollection.Find(x => x.AppUserId == dto.AppUserId).FirstOrDefaultAsync()
                : null;

            if (appUser is null)
                errors[nameof(CreateReservationDto.AppUserId)] = AppText.Get("Seçilen müşteri bulunamadı.");
            else if (!appUser.IsActive)
                errors[nameof(CreateReservationDto.AppUserId)] = AppText.Get("Pasif müşteri için rezervasyon oluşturulamaz.");

            if (errors.Count > 0)
                return errors;

            if (await HasOverlapAsync(house!.HouseId, checkIn, checkOut, excludeReservationId: null))
            {
                errors[nameof(CreateReservationDto.CheckInDate)] = AppText.Get("Bu tarihlerde konaklama dolu.");
                return errors;
            }

            var reservation = new Reservation
            {
                HouseId = house.HouseId,
                AppUserId = appUser!.AppUserId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                GuestCount = guestCount,
                NightlyPrice = house.PricePerNight,
                TotalPrice = CalculateTotal(checkIn, checkOut, house.PricePerNight)
            };

            await _reservationCollection.InsertOneAsync(reservation);
            return errors;
        }

        public async Task<Dictionary<string, string>> UpdateReservationAsync(UpdateReservationDto dto)
        {
            var errors = new Dictionary<string, string>();

            var current = await FindAsync(dto.ReservationId);
            if (current is null)
            {
                errors[string.Empty] = AppText.Get("Rezervasyon bulunamadı.");
                return errors;
            }

            if (!ReservationStatusRules.IsEditable(current.Status))
            {
                errors[string.Empty] = AppText.Get("Tamamlanmış veya iptal edilmiş rezervasyon düzenlenemez.");
                return errors;
            }

            var checkIn = AsDate(dto.CheckInDate!.Value);
            var checkOut = AsDate(dto.CheckOutDate!.Value);
            var guestCount = dto.GuestCount!.Value;

            ValidateDates(checkIn, checkOut, mustNotBePast: checkIn != current.CheckInDate, errors,
                nameof(UpdateReservationDto.CheckInDate), nameof(UpdateReservationDto.CheckOutDate));

            var house = ObjectId.TryParse(current.HouseId, out _)
                ? await _houseCollection.Find(x => x.HouseId == current.HouseId).FirstOrDefaultAsync()
                : null;

            if (house is null)
                errors[string.Empty] = AppText.Get("Rezervasyonun konaklaması silinmiş; düzenleme yapılamaz.");
            else if (guestCount > house.GuestCapacity)
                errors[nameof(UpdateReservationDto.GuestCount)] = AppText.Get("Bu konaklama en fazla {0} misafir alabilir.", house.GuestCapacity);

            if (errors.Count > 0)
                return errors;

            if (await HasOverlapAsync(current.HouseId, checkIn, checkOut, excludeReservationId: current.ReservationId))
            {
                errors[nameof(UpdateReservationDto.CheckInDate)] = AppText.Get("Bu tarihlerde konaklama dolu.");
                return errors;
            }

            var update = Builders<Reservation>.Update
                .Set(x => x.CheckInDate, checkIn)
                .Set(x => x.CheckOutDate, checkOut)
                .Set(x => x.GuestCount, guestCount)
                .Set(x => x.TotalPrice, CalculateTotal(checkIn, checkOut, current.NightlyPrice));

            await _reservationCollection.UpdateOneAsync(x => x.ReservationId == current.ReservationId, update);
            return errors;
        }

        public async Task<string?> ChangeStatusAsync(string id, ReservationStatus newStatus)
        {
            var current = await FindAsync(id);
            if (current is null)
                return AppText.Get("Rezervasyon bulunamadı.");

            if (!ReservationStatusRules.CanChange(current.Status, newStatus))
                return AppText.Get("\"{0}\" durumundaki rezervasyon \"{1}\" yapılamaz.", ReservationLabels.Status(current.Status), ReservationLabels.Status(newStatus));

            if (newStatus == ReservationStatus.Completed && current.CheckOutDate > Today())
                return AppText.Get("Çıkış tarihi gelmeden rezervasyon tamamlanamaz.");

            var update = Builders<Reservation>.Update.Set(x => x.Status, newStatus);

            if (newStatus == ReservationStatus.Cancelled && current.PaymentStatus == PaymentStatus.Paid)
                update = update.Set(x => x.PaymentStatus, PaymentStatus.Refunded);

            await _reservationCollection.UpdateOneAsync(x => x.ReservationId == current.ReservationId, update);
            return null;
        }

        public async Task<string?> ChangePaymentStatusAsync(string id, PaymentStatus newPaymentStatus)
        {
            var current = await FindAsync(id);
            if (current is null)
                return AppText.Get("Rezervasyon bulunamadı.");

            if (!ReservationStatusRules.CanChangePayment(current.Status, current.PaymentStatus, newPaymentStatus))
                return AppText.Get("Ödeme durumu \"{0}\" iken \"{1}\" yapılamaz.", ReservationLabels.Payment(current.PaymentStatus), ReservationLabels.Payment(newPaymentStatus));

            await _reservationCollection.UpdateOneAsync(
                x => x.ReservationId == current.ReservationId,
                Builders<Reservation>.Update.Set(x => x.PaymentStatus, newPaymentStatus));
            return null;
        }

        public async Task<bool> IsAvailableAsync(string houseId, DateTime checkIn, DateTime checkOut)
        {
            if (!ObjectId.TryParse(houseId, out _))
                return false;

            return !await HasOverlapAsync(houseId, AsDate(checkIn), AsDate(checkOut), excludeReservationId: null);
        }

        public async Task<List<(DateTime CheckIn, DateTime CheckOut)>> GetUpcomingBookedRangesAsync(string houseId, int limit)
        {
            if (!ObjectId.TryParse(houseId, out _))
                return new();

            var today = Today();
            var ranges = await _reservationCollection
                .Find(x => x.HouseId == houseId
                           && x.Status != ReservationStatus.Cancelled
                           && x.CheckOutDate > today)
                .SortBy(x => x.CheckInDate)
                .Limit(limit)
                .Project(x => new { x.CheckInDate, x.CheckOutDate })
                .ToListAsync();

            return ranges.Select(x => (x.CheckInDate, x.CheckOutDate)).ToList();
        }

        private async Task<bool> HasOverlapAsync(string houseId, DateTime checkIn, DateTime checkOut, string? excludeReservationId)
        {
            return await _reservationCollection.Find(x =>
                    x.HouseId == houseId
                    && x.Status != ReservationStatus.Cancelled
                    && x.ReservationId != excludeReservationId
                    && x.CheckInDate < checkOut
                    && checkIn < x.CheckOutDate)
                .AnyAsync();
        }

        private static void ValidateDates(DateTime checkIn, DateTime checkOut, bool mustNotBePast,
            Dictionary<string, string> errors, string checkInKey, string checkOutKey)
        {
            if (mustNotBePast && checkIn < Today())
                errors[checkInKey] = AppText.Get("Giriş tarihi geçmiş bir tarih olamaz.");

            if (checkOut <= checkIn)
                errors[checkOutKey] = AppText.Get("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }

        private static decimal CalculateTotal(DateTime checkIn, DateTime checkOut, decimal nightlyPrice) =>
            (checkOut - checkIn).Days * nightlyPrice;

        private static DateTime AsDate(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);

        private static DateTime Today() => AsDate(DateTime.Today);

        private async Task<Reservation?> FindAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            return await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
        }

        private static List<string> ValidIds(IEnumerable<string?> ids) =>
            ids.Where(x => ObjectId.TryParse(x, out _)).Select(x => x!).Distinct().ToList();
    }
}
