using System.Globalization;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.DashboardDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Enums;
using MYAcademy_AirbnbProject.Localization;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IReviewService _reviewService;
        private readonly IAppUserService _appUserService;

        public DashboardService(MongoDbContext context, IReviewService reviewService, IAppUserService appUserService)
        {
            _reservationCollection = context.Reservations;
            _houseCollection = context.Houses;
            _appUserCollection = context.AppUsers;
            _reviewService = reviewService;
            _appUserService = appUserService;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var today = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);

            var paidSummary = await _reservationCollection.Aggregate()
                .Match(x => x.PaymentStatus == PaymentStatus.Paid)
                .Group(_ => 1, g => new { Total = g.Sum(x => x.TotalPrice), Average = g.Average(x => x.TotalPrice) })
                .FirstOrDefaultAsync();

            var monthlyRevenue = await GetMonthlyRevenueAsync(today);
            var publishedHouseIds = await _houseCollection.Find(x => x.IsPublished).Project(x => x.HouseId).ToListAsync();
            var dailyOccupancy = await GetDailyOccupancyAsync(today, publishedHouseIds);

            var activeCount = await _reservationCollection.CountDocumentsAsync(x =>
                (x.Status == ReservationStatus.Pending || x.Status == ReservationStatus.Confirmed) && x.CheckOutDate > today);
            var pendingCount = await _reservationCollection.CountDocumentsAsync(x => x.Status == ReservationStatus.Pending);

            var reviewStats = await _reviewService.GetStatisticsAsync();
            var customers = await _appUserService.GetAllAppUsersAsync();

            return new DashboardDto
            {
                TotalRevenue = paidSummary?.Total ?? 0,
                AverageReservationAmount = Math.Round(paidSummary?.Average ?? 0, 0),
                ThisMonthRevenue = monthlyRevenue[^1].Value,
                LastMonthRevenue = monthlyRevenue[^2].Value,
                MonthlyRevenue = monthlyRevenue,
                DailyOccupancy = dailyOccupancy,
                TodayOccupancyPercent = (int)dailyOccupancy.First(x => x.IsCurrent).Value,
                ActiveReservationCount = (int)activeCount,
                PendingReservationCount = (int)pendingCount,
                PublishedHouseCount = publishedHouseIds.Count,
                CustomerCount = customers.Count,
                VipCustomerCount = customers.Count(x => x.Segment == CustomerSegment.Vip),
                AverageRating = reviewStats.AverageRating,
                PendingReviewCount = reviewStats.PendingCount,
                UpcomingCheckIns = await GetUpcomingCheckInsAsync(today)
            };
        }

        private async Task<List<ChartPoint>> GetMonthlyRevenueAsync(DateTime today)
        {
            var thisMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var firstMonth = thisMonth.AddMonths(-(DashboardDto.RevenueMonths - 1));
            var nextMonth = thisMonth.AddMonths(1);

            var totals = await _reservationCollection.Aggregate()
                .Match(x => x.PaymentStatus == PaymentStatus.Paid && x.CheckInDate >= firstMonth && x.CheckInDate < nextMonth)
                .Group(x => new { x.CheckInDate.Year, x.CheckInDate.Month }, g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Sum(x => x.TotalPrice)
                })
                .ToListAsync();

            return Enumerable.Range(0, DashboardDto.RevenueMonths)
                .Select(i => firstMonth.AddMonths(i))
                .Select(month => new ChartPoint(
                    month.ToString("MMM yyyy", CultureInfo.CurrentCulture),
                    totals.FirstOrDefault(t => t.Year == month.Year && t.Month == month.Month)?.Total ?? 0,
                    month == thisMonth))
                .ToList();
        }

        private async Task<List<ChartPoint>> GetDailyOccupancyAsync(DateTime today, List<string> publishedHouseIds)
        {
            var start = today.AddDays(-DashboardDto.OccupancyDaysBefore);
            var end = today.AddDays(DashboardDto.OccupancyDaysAfter + 1);

            var stays = await _reservationCollection.Find(x =>
                    x.Status != ReservationStatus.Cancelled
                    && publishedHouseIds.Contains(x.HouseId)
                    && x.CheckInDate < end
                    && start < x.CheckOutDate)
                .Project(x => new { x.HouseId, x.CheckInDate, x.CheckOutDate })
                .ToListAsync();

            return Enumerable.Range(0, (end - start).Days)
                .Select(i => start.AddDays(i))
                .Select(day =>
                {
                    var occupied = stays.Where(x => x.CheckInDate <= day && day < x.CheckOutDate).Select(x => x.HouseId).Distinct().Count();
                    var percent = publishedHouseIds.Count == 0 ? 0 : Math.Round(100m * occupied / publishedHouseIds.Count);
                    return new ChartPoint(day.ToString("dd.MM"), percent, day == today);
                })
                .ToList();
        }

        private async Task<List<UpcomingCheckIn>> GetUpcomingCheckInsAsync(DateTime today)
        {
            var until = today.AddDays(DashboardDto.UpcomingDays);

            var reservations = await _reservationCollection.Find(x =>
                    x.Status != ReservationStatus.Cancelled && x.CheckInDate >= today && x.CheckInDate < until)
                .SortBy(x => x.CheckInDate)
                .ToListAsync();

            var houseIds = ValidIds(reservations.Select(x => x.HouseId));
            var appUserIds = ValidIds(reservations.Select(x => x.AppUserId));

            var houseTitles = (await _houseCollection.Find(x => houseIds.Contains(x.HouseId)).ToListAsync())
                .ToDictionary(x => x.HouseId, x => LocalizedText.Pick(x.Title, x.TitleEn, x.TitleDe));
            var customerNames = (await _appUserCollection.Find(x => appUserIds.Contains(x.AppUserId)).ToListAsync())
                .ToDictionary(x => x.AppUserId, x => $"{x.FirstName} {x.LastName}");

            return reservations.Select(x => new UpcomingCheckIn(
                    x.ReservationId, x.CheckInDate, x.CheckOutDate,
                    houseTitles.GetValueOrDefault(x.HouseId), customerNames.GetValueOrDefault(x.AppUserId),
                    x.GuestCount, x.Status))
                .ToList();
        }

        private static List<string> ValidIds(IEnumerable<string?> ids) =>
            ids.Where(x => ObjectId.TryParse(x, out _)).Select(x => x!).Distinct().ToList();
    }
}
