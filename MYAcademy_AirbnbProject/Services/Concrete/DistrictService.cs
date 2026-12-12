using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;

        public DistrictService(MongoDbContext context, IMapper mapper)
        {
            _districtCollection = context.Districts;
            _mapper = mapper;
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _districtCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultDistrictDto>>(values);
        }

        public async Task<UpdateDistrictDto?> GetByIdDistrictAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return value is null ? null : _mapper.Map<UpdateDistrictDto>(value);
        }

        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var value = _mapper.Map<District>(createDistrictDto);
            await _districtCollection.InsertOneAsync(value);
        }

        public async Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            var value = _mapper.Map<District>(updateDistrictDto);
            await _districtCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, value);
        }

        public async Task DeleteDistrictAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
        }
    }
}
