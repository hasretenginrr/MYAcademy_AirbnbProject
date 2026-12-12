using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Data
{
    public class MongoDbContext
    {
        public IMongoCollection<Category> Categories { get; }
        public IMongoCollection<District> Districts { get; }
        public IMongoCollection<House> Houses { get; }
        public IMongoCollection<AppUser> AppUsers { get; }
        public IMongoCollection<Reservation> Reservations { get; }
        public IMongoCollection<Review> Reviews { get; }

        public IMongoCollection<Amenity> Amenities { get; }
        public IMongoCollection<Admin> Admins { get; }

        public MongoDbContext(IOptions<MongoDbSettings> options)
        {
            var settings = options.Value;

            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            Categories = database.GetCollection<Category>(settings.CategoryCollectionName);
            Districts = database.GetCollection<District>(settings.DistrictCollectionName);
            Houses = database.GetCollection<House>(settings.HouseCollectionName);
            AppUsers = database.GetCollection<AppUser>(settings.AppUserCollectionName);
            Reservations = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            Reviews = database.GetCollection<Review>(settings.ReviewCollectionName);
            Amenities = database.GetCollection<Amenity>(settings.AmenityCollectionName);
            Admins = database.GetCollection<Admin>(settings.AdminCollectionName);
        }
    }
}