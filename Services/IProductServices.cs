using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IProductServices
    {
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync(); // Updated to return the DTO
    }
}
