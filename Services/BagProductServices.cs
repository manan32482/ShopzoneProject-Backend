using MongoDB.Driver;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class BagProductServices : IBagProductServices
    {
        private readonly IMongoCollection<BagProductModel> _Bags;

        public BagProductServices(IMongoClient mongoClient, IUserDataBaseSettings settings)
        {
            var database = mongoClient.GetDatabase(settings.DataBaseName);
            _Bags = database.GetCollection<BagProductModel>("Bags"); // Yeh ProductModel ka collection hoga
        }

        public async Task<IEnumerable<BagResponseDto>> GetAllProductsAsync()
        {
            // Yeh saare products ko fetch karega aur DTO mein convert karega
            var bags = await _Bags.Find(product => true).ToListAsync();

            // Map ProductModel to ProductResponseDto
            return bags.Select(product => new BagResponseDto
            {
                BagId = product.BagId,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            });
        }
    }
}
