//using MongoDB.Driver;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using WebApplication1.Models;

//public class CartService : ICartService
//{
//    private readonly IMongoCollection<CartModel> _cartCollection;

//    public CartService(IMongoDatabase database)
//    {
//        _cartCollection = database.GetCollection<CartModel>("Cart");
//    }

//    public async Task AddItemAsync(CartModel cartItem)
//    {
//        await _cartCollection.InsertOneAsync(cartItem);
//    }

//    public async Task<List<CartModel>> GetItemsByEmailAsync(string email)
//    {
//        return await _cartCollection
//            .Find(cart => cart.Email == email)
//            .SortByDescending(cart => cart.AddedDate)
//            .ToListAsync();
//    }
//    public async Task<bool> RemoveItemFromCart(string itemId, string userId)
//    {
//        // Logic to remove the item from the cart for the given user
//        // Return true if the item was successfully removed, otherwise return false
//    }
//}

using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;

public class CartService : ICartService
{
    private readonly IMongoCollection<CartModel> _cartCollection;

    public CartService(IMongoDatabase database)
    {
        _cartCollection = database.GetCollection<CartModel>("Cart");
    }

    public async Task AddItemAsync(CartModel cartItem)
    {
        await _cartCollection.InsertOneAsync(cartItem);
    }

    public async Task<List<CartModel>> GetItemsByEmailAsync(string email)
    {
        return await _cartCollection
            .Find(cart => cart.Email == email)
            .SortByDescending(cart => cart.AddedDate)
            .ToListAsync();
    }

    public async Task<bool> RemoveItemFromCart(string itemId, string userId)
    {
        // Find and remove the item from the cart for the specified user
        var deleteResult = await _cartCollection.DeleteOneAsync(
            cart => cart.Id == itemId && cart.Id == userId
        );

        // Return true if the item was successfully deleted, otherwise false
        return deleteResult.DeletedCount > 0; // Check if any documents were deleted
    }

    public async Task<bool> RemoveItemAsync(string email, string productName)
    {
        var filter = Builders<CartModel>.Filter.And(
            Builders<CartModel>.Filter.Eq(c => c.Email, email),
            Builders<CartModel>.Filter.Eq(c => c.ProductName, productName)
        );

        var result = await _cartCollection.DeleteOneAsync(filter);
        return result.DeletedCount > 0;
    }
}
