using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;


        private readonly IMapper _mapper;

        public DistrictService(IMapper mapper,MongoDbContext context)
        {
            
            _districtCollection = context.Cities;
            _mapper = mapper;
        }

        public Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
           var values =_mapper.Map<District>(createDistrictDto); //Dto'dan entity'e dönüştürme işlemi
            return _districtCollection.InsertOneAsync(values); //veritabanına ekleme işlemi
        }

        public async Task DeleteDistrictAsync(string id)
        {
            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id); //veritabanından silme işlemi
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
           var values = await _districtCollection.Find(district => true).ToListAsync(); //veritabanındaki tüm şehirleri getirir
            return _mapper.Map<List<ResultDistrictDto>>(values); //entity'den dto'ya dönüştürme işlemi
        }

        public async Task<GetByIdDistrictDto> GetyByIdDistrictAsync(string id)
        {
            var values =await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync(); 
            //veritabanından id'ye göre şehir getirir
            return _mapper.Map<GetByIdDistrictDto>(values); //entity'den dto'ya dönüştürme işlemi
        }

        public Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
           var values= _mapper.Map<District>(updateDistrictDto); //Dto'dan entity'e dönüştürme işlemi
            return _districtCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, values); //veritabanında güncelleme işlemi
        }
    }
}
