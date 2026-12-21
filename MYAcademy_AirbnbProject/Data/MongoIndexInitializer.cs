using MongoDB.Driver;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Data
{
    // Sık kullanılan sorgular için index'leri uygulama açılışında oluşturur.
    // CreateOne idempotent: aynı index zaten varsa yeniden oluşturmaz. Bir index oluşturulamazsa
    // (ör. eski veride tekrarlı kullanıcı adı) uygulama yine açılır, sadece uyarı yazılır.
    public class MongoIndexInitializer
    {
        private readonly MongoDbContext _context;
        private readonly ILogger<MongoIndexInitializer> _logger;

        public MongoIndexInitializer(MongoDbContext context, ILogger<MongoIndexInitializer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task EnsureIndexesAsync()
        {
            var house = Builders<House>.IndexKeys;
            await CreateAsync(_context.Houses,
                // Ziyaretçi listesi: yayındakiler, öne çıkan + en yeni sıralı
                new CreateIndexModel<House>(house.Ascending(x => x.IsPublished).Descending(x => x.IsFeatured).Descending(x => x.CreatedDate),
                    new CreateIndexOptions { Name = "published_featured_created" }),
                new CreateIndexModel<House>(house.Ascending(x => x.CategoryId), new CreateIndexOptions { Name = "category" }),
                new CreateIndexModel<House>(house.Ascending(x => x.DistrictId), new CreateIndexOptions { Name = "district" }),
                new CreateIndexModel<House>(house.Ascending(x => x.PricePerNight), new CreateIndexOptions { Name = "price" }));

            var reservation = Builders<Reservation>.IndexKeys;
            await CreateAsync(_context.Reservations,
                // Çakışma / müsaitlik kontrolü: ev + tarih aralığı
                new CreateIndexModel<Reservation>(reservation.Ascending(x => x.HouseId).Ascending(x => x.CheckInDate).Ascending(x => x.CheckOutDate),
                    new CreateIndexOptions { Name = "house_dates" }),
                // Takvim, dashboard ve tarihli arama
                new CreateIndexModel<Reservation>(reservation.Ascending(x => x.CheckInDate), new CreateIndexOptions { Name = "checkin" }),
                // Müşteri istatistikleri
                new CreateIndexModel<Reservation>(reservation.Ascending(x => x.AppUserId), new CreateIndexOptions { Name = "appuser" }));

            var review = Builders<Review>.IndexKeys;
            await CreateAsync(_context.Reviews,
                // Detay sayfası ve ev başına ortalama puan
                new CreateIndexModel<Review>(review.Ascending(x => x.HouseId).Ascending(x => x.Status), new CreateIndexOptions { Name = "house_status" }),
                // Moderasyon listesi ve son 30 gün
                new CreateIndexModel<Review>(review.Ascending(x => x.Status).Descending(x => x.CreatedDate), new CreateIndexOptions { Name = "status_created" }));

            await CreateAsync(_context.Admins,
                new CreateIndexModel<Admin>(Builders<Admin>.IndexKeys.Ascending(x => x.UserName),
                    new CreateIndexOptions { Name = "username_unique", Unique = true }));
        }

        private async Task CreateAsync<T>(IMongoCollection<T> collection, params CreateIndexModel<T>[] models)
        {
            foreach (var model in models)
            {
                try
                {
                    await collection.Indexes.CreateOneAsync(model);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "{Collection} koleksiyonunda index oluşturulamadı: {Index}",
                        collection.CollectionNamespace.CollectionName, model.Options?.Name);
                }
            }
        }
    }
}
