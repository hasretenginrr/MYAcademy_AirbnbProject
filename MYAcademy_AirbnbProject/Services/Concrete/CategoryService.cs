using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;

        public CategoryService(MongoDbContext context, IMapper mapper)
        {
            _categoryCollection = context.Categories;
            _mapper = mapper;
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            var values = await _categoryCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultCategoryDto>>(values);
        }

        public async Task<UpdateCategoryDto?> GetByIdCategoryAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return null;

            var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
            return value is null ? null : _mapper.Map<UpdateCategoryDto>(value);
        }

        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var value = _mapper.Map<Category>(createCategoryDto);
            await _categoryCollection.InsertOneAsync(value);
        }

        public async Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            var value = _mapper.Map<Category>(updateCategoryDto);
            await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == updateCategoryDto.CategoryId, value);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return;

            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
        }
    }
}
