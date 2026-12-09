using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.CityDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CityService : ICityService
    {
        private readonly IMongoCollection<City> _cityCollection;


        private readonly IMapper _mapper;

        public CityService(IMapper mapper,IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString); //veritabanının bağlantısı için! 
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName); //veritabanının adı için!
            _cityCollection = mongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName); //veritabanındaki collection adı için!
            _mapper = mapper;
        }

        public Task CreateCityAsync(CreateCityDto createCityDto)
        {
           var values =_mapper.Map<City>(createCityDto); //Dto'dan entity'e dönüştürme işlemi
            return _cityCollection.InsertOneAsync(values); //veritabanına ekleme işlemi
        }

        public async Task DeleteCityAsync(string id)
        {
            await _cityCollection.DeleteOneAsync(x => x.CityId == id); //veritabanından silme işlemi
        }

        public async Task<List<ResultCityDto>> GetAllCitiesAsync()
        {
           var values = await _cityCollection.Find(city => true).ToListAsync(); //veritabanındaki tüm şehirleri getirir
            return _mapper.Map<List<ResultCityDto>>(values); //entity'den dto'ya dönüştürme işlemi
        }

        public async Task<GetByIdCityDto> GetyByIdCityAsync(string id)
        {
            var values =await _cityCollection.Find(x => x.CityId == id).FirstOrDefaultAsync(); 
            //veritabanından id'ye göre şehir getirir
            return _mapper.Map<GetByIdCityDto>(values); //entity'den dto'ya dönüştürme işlemi
        }

        public Task UpdateCityAsync(UpdateCityDto updateCityDto)
        {
           var values= _mapper.Map<City>(updateCityDto); //Dto'dan entity'e dönüştürme işlemi
            return _cityCollection.ReplaceOneAsync(x => x.CityId == updateCityDto.CityId, values); //veritabanında güncelleme işlemi
        }
    }
}
