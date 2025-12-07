
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/cart")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] CartModel cartItem)
        {
            cartItem.AddedDate = DateTime.Now;
            await _cartService.AddItemAsync(cartItem);
            return Ok(new { message = "Item added to cart" });
        }

        [HttpGet("getByEmail")]
        public async Task<IActionResult> GetCartItems([FromQuery] string email)
        {
            var items = await _cartService.GetItemsByEmailAsync(email);
            return Ok(items);
        }
        //[HttpDelete("remove")]
        //public async Task<IActionResult> RemoveFromCart(string email, string productName)
        //{
        //    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(productName))
        //    {
        //        return BadRequest("Email and ProductName are required.");
        //    }

        //    var result = await _cartService.RemoveItemAsync(email, productName);

        //    if (result)
        //    {
        //        return Ok(new { message = "Item removed successfully." });
        //    }

        //    return NotFound(new { message = "Item not found in the cart." });
        //}
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveItem([FromBody] RemoveCartItemRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.ProductName))
            {
                return BadRequest(new { message = "Email and Product Name are required." });
            }

            try
            {
                // Call service to remove the item
                var isRemoved = await _cartService.RemoveItemAsync(request.Email, request.ProductName);

                if (isRemoved)
                {
                    return Ok(new { message = "Item removed successfully." });
                }
                else
                {
                    return NotFound(new { message = "Item not found." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
    }

}


