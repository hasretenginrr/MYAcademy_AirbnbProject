using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMapper _mapper;
        
        public AppUserService(IOptions<MongoDbSettings> mongoDbSettings,IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _mapper = mapper;
        }

       

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value= _mapper.Map<AppUser>(createAppUserDto);
            await _appUserCollection.InsertOneAsync(value);
        }
    }
}
