using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface ICategoriesServices
    {
        Task<List<CategoriesModel>> GetCategoriesAsync();
        Task<CategoriesModel> GetCategoryByIdAsync(string id);
        Task CreateCategoryAsync(CategoriesModel category);
        Task UpdateCategoryAsync(string id, CategoriesModel updatedCategory);
        Task DeleteCategoryAsync(string id);
    }
}