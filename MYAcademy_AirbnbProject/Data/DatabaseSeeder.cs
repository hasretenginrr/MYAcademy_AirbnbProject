using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data.Seed;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Data
{
    public class DatabaseSeeder
    {
        public const string ResetConfigKey = "Seed:Reset";

        private readonly MongoDbContext _context;
        private readonly IPasswordHasher<Admin> _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(MongoDbContext context, IPasswordHasher<Admin> passwordHasher, IConfiguration configuration,
            IWebHostEnvironment environment, ILogger<DatabaseSeeder> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            await SeedAdminAsync();
            await SeedSampleDataAsync();
        }

        private async Task SeedAdminAsync()
        {
            if (await _context.Admins.CountDocumentsAsync(_ => true) > 0)
                return;

            var userName = _configuration["DefaultAdmin:UserName"];
            var password = _configuration["DefaultAdmin:Password"];

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return;

            var admin = new Admin
            {
                UserName = userName,
                FullName = "Stayora Admin"
            };
            admin.PasswordHash = _passwordHasher.HashPassword(admin, password);

            await _context.Admins.InsertOneAsync(admin);
        }

        private async Task SeedSampleDataAsync()
        {
            if (_environment.IsDevelopment() && _configuration.GetValue<bool>(ResetConfigKey))
            {
                await ClearSampleDataAsync();
                _logger.LogWarning("Örnek veriler silindi ({Key}=true). Admins korunuyor.", ResetConfigKey);
            }

            if (await _context.Houses.CountDocumentsAsync(_ => true) > 0)
                return;

            var data = new SampleDataBuilder(DateTime.Today).Build();

            await _context.Districts.InsertManyAsync(data.Districts);
            await _context.Categories.InsertManyAsync(data.Categories);
            await _context.Amenities.InsertManyAsync(data.Amenities);
            await _context.AppUsers.InsertManyAsync(data.AppUsers);
            await _context.Houses.InsertManyAsync(data.Houses);
            await _context.Reservations.InsertManyAsync(data.Reservations);
            await _context.Reviews.InsertManyAsync(data.Reviews);

            _logger.LogInformation(
                "Örnek veriler eklendi: {Districts} bölge, {Categories} kategori, {Amenities} olanak, {Users} müşteri, {Houses} konaklama, {Reservations} rezervasyon, {Reviews} yorum.",
                data.Districts.Count, data.Categories.Count, data.Amenities.Count, data.AppUsers.Count,
                data.Houses.Count, data.Reservations.Count, data.Reviews.Count);
        }

        private async Task ClearSampleDataAsync()
        {
            await _context.Reviews.DeleteManyAsync(_ => true);
            await _context.Reservations.DeleteManyAsync(_ => true);
            await _context.Houses.DeleteManyAsync(_ => true);
            await _context.AppUsers.DeleteManyAsync(_ => true);
            await _context.Amenities.DeleteManyAsync(_ => true);
            await _context.Categories.DeleteManyAsync(_ => true);
            await _context.Districts.DeleteManyAsync(_ => true);
        }
    }
}
