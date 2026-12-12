using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Data
{
    // Uygulama açılışında başlangıç verilerini oluşturur.
    // Şimdilik sadece ilk admin; sonraki adımlarda Edirne verileri de buraya eklenecek.
    public class DatabaseSeeder
    {
        private readonly MongoDbContext _context;
        private readonly IPasswordHasher<Admin> _passwordHasher;
        private readonly IConfiguration _configuration;

        public DatabaseSeeder(MongoDbContext context, IPasswordHasher<Admin> passwordHasher, IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task SeedAsync()
        {
            await SeedAdminAsync();
        }

        private async Task SeedAdminAsync()
        {
            // Zaten bir admin varsa tekrar ekleme
            if (await _context.Admins.CountDocumentsAsync(_ => true) > 0)
                return;

            // Bilgiler koda yazılmaz; User Secrets / ortam değişkeninden okunur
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
    }
}
