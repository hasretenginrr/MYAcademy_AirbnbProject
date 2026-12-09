using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;

        public CategoryService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString); //veritabanının bağlantısı için! 
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName); //veritabanının adı için!
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName); //veritabanındaki collection adı için!
            _mapper = mapper;
        }
        public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var category = _mapper.Map<Category>(createCategoryDto);//Dto'dan entity'e dönüştürme işlemi
            await _categoryCollection.InsertOneAsync(category); //veritabanına ekleme işlemi
        }

        public async Task DeleteCategoryAsync(string id)
        {
            await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id); //veritabanından silme işlemi
        }

        public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
        {
            var values=await _categoryCollection.Find(x => true).ToListAsync(); //veritabanındaki tüm kategorileri getirir
            return _mapper.Map<List<ResultCategoryDto>>(values); //entity'den dto'ya dönüştürme işlemi
        }

        public async Task<GetByIdCategoryDto> GetByIdCategoryAsync(string id)
        {
            var value= await _categoryCollection.Find(x=>x.CategoryId==id).FirstOrDefaultAsync(); //veritabanından id'ye göre kategori getirir.
            return _mapper.Map<GetByIdCategoryDto>(value); //entity'den dto'ya dönüştürme işlemi
        }

        public async Task UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
        {
            var value = _mapper.Map<Category>(updateCategoryDto); //Dto'dan entity'e dönüştürme işlemi
            await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == value.CategoryId, value); //veritabanında güncelleme işlemi
        }
    }
}
