using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IBagProductServices
    {
        Task<IEnumerable<BagResponseDto>> GetAllProductsAsync(); // Updated to return the DTO
    }
}
