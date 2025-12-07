using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
        [ApiController]
        [Route("[controller]")]
        public class BagProductController : ControllerBase
        {
            private readonly IBagProductServices _bagproductServices;

            public BagProductController(IBagProductServices bagproductServices)
            {
                _bagproductServices = bagproductServices;
            }

            [HttpGet]
            public async Task<ActionResult<IEnumerable<BagResponseDto>>> GetAllProducts()
            {
                var bags = await _bagproductServices.GetAllProductsAsync();
                return Ok(bags);
            }
        }
    
}
