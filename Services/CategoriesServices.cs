using MongoDB.Driver;
using WebApplication1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication1.Services
{
    public class CategoriesServices : ICategoriesServices
    {
        private readonly IMongoCollection<CategoriesModel> _categories;

        public CategoriesServices(IMongoDatabase database)
        {
            _categories = database.GetCollection<CategoriesModel>("categories");
        }

        public async Task<List<CategoriesModel>> GetCategoriesAsync()
        {
            return await _categories.Find(category => true).ToListAsync();
        }

        public async Task<CategoriesModel> GetCategoryByIdAsync(string id)
        {
            return await _categories.Find(category => category.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateCategoryAsync(CategoriesModel category)
        {
            await _categories.InsertOneAsync(category);
        }

        public async Task UpdateCategoryAsync(string id, CategoriesModel updatedCategory)
        {
            await _categories.ReplaceOneAsync(category => category.Id == id, updatedCategory);
        }

        public async Task DeleteCategoryAsync(string id)
        {
            await _categories.DeleteOneAsync(category => category.Id == id);
        }
    }
}
