using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using System.Linq;

namespace WebApplication1.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IMongoCollection<ProductModel> _Products;

        public ProductServices(IMongoClient mongoClient, IUserDataBaseSettings settings)
        {
            var database = mongoClient.GetDatabase(settings.DataBaseName);
            _Products = database.GetCollection<ProductModel>("Products"); // Yeh ProductModel ka collection hoga
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            // Yeh saare products ko fetch karega aur DTO mein convert karega
            var products = await _Products.Find(product => true).ToListAsync();

            // Map ProductModel to ProductResponseDto
            return products.Select(product => new ProductResponseDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                ImageUrl = product.ImageUrl
            });
        }
    }
}