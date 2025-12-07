
using MongoDB.Driver;
using WebApplication1.Models;
using System;
using System.Threading.Tasks;

namespace WebApplication1.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IMongoCollection<OrderModel> _orders;

        public OrderServices(IMongoClient mongoClient, IUserDataBaseSettings settings)
        {
            var database = mongoClient.GetDatabase(settings.DataBaseName);
            _orders = database.GetCollection<OrderModel>("orders"); // Collection ka naam 'orders' rakhte hain
        }

        public async Task<OrderModel> CreateOrder(OrderModel order)
        {
            order.OrderDate = DateTime.Now;
            await _orders.InsertOneAsync(order); // SaveChangesAsync ki jagah InsertOneAsync use karein
            return order;
        }
    }
}
