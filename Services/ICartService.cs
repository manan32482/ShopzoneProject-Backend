using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

public interface ICartService
{
    Task AddItemAsync(CartModel cartItem);  // Method for adding item to the cart
    Task<List<CartModel>> GetItemsByEmailAsync(string email);  // Method for fetching items by email
    Task<bool> RemoveItemAsync(string email, string productName);
}