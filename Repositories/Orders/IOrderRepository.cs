using BusinessObject.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories.Orders
{
    public interface IOrderRepository
    {
        Task SaveOrderAsync(Order p);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<List<Order>> GetOrderByUserIdAsync(int Uid);
        Task<List<OrderDetail>> GetOrderDetailsByOderIdAsync(int Uid);
        Task DeleteOrderAsync(int id);
        Task UpdateOrderAsync(Order p);
        Task<List<Order>> GetOrdersAsync(DateTime? startDate, DateTime? endDate);
    }
}
