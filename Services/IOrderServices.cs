using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IOrderServices
   
    {
        Task<OrderModel>CreateOrder(OrderModel order);
    }
}
