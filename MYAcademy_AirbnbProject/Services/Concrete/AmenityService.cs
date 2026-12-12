using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMapper _mapper;

        public AmenityService(MongoDbContext context, IMapper mapper)
        {
            _amenityCollection = context.Amenities;
            _mapper = mapper;
        }

        public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
        {
            var values = await _amenityCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAmenityDto>>(values);
        }

        public async Task<UpdateAmenityDto?> GetByIdAmenityAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            return value is null ? null : _mapper.Map<UpdateAmenityDto>(value);
        }

        public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var value = _mapper.Map<Amenity>(createAmenityDto);
            await _amenityCollection.InsertOneAsync(value);
        }

        public async Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            var value = _mapper.Map<Amenity>(updateAmenityDto);
            await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, value);
        }

        public async Task DeleteAmenityAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
        }
    }
}
