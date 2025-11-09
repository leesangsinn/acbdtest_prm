using BusinessObject.Models;
using DataAccess.DAO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories.Orders
{
    public class OrderRepository : IOrderRepository
    {
        public async Task DeleteOrderAsync(int id) => await OrderDAO.DeleteOrderAsync(id);
        public async Task SaveOrderAsync(Order p) => await OrderDAO.SaveOrderAsync(p);
        public async Task UpdateOrderAsync(Order p) => await OrderDAO.UpdateOrderAsync(p);
        public async Task<List<Order>> GetOrdersAsync(DateTime? startDate, DateTime? endDate)
        {
            return await OrderDAO.GetOrdersAsync(startDate, endDate);
        }
        public async Task<Order?> GetOrderByIdAsync(int id) => await OrderDAO.FindOrderByIdAsync(id);
        public async Task<List<Order>> GetOrderByUserIdAsync(int id) => await OrderDAO.GetOrderByUserIdAsync(id);

        public async Task<List<OrderDetail>> GetOrderDetailsByOderIdAsync(int Uid) => await OrderDetailDAO.GetOrderDetailByOrderIdAsync(Uid);
    }
}
