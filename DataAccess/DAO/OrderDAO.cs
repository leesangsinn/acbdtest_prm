using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class OrderDAO
    {
        public static async Task<List<Order>> GetOrdersAsync(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                await using var context = new MyEStoreDBContext();

                var query = context.Orders.AsQueryable();

                // Chỉ lọc theo ngày nếu startDate hoặc endDate có giá trị
                if (startDate.HasValue)
                {
                    query = query.Where(o => o.OrderDate >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(o => o.OrderDate <= endDate.Value);
                }

                // Trả về danh sách đơn hàng đầy đủ
                return await query
                    .OrderByDescending(o => o.OrderDate) // Sắp xếp theo ngày đặt hàng mới nhất
                    .ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception("Error fetching orders: " + e.Message);
            }
        }

        public static async Task<List<Order>> GetOrderByUserIdAsync(int userID)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                return await context.Orders.Where(o => o.MemberId == userID).ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<Order?> FindOrderByIdAsync(int orderId)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                return await context.Orders.SingleOrDefaultAsync(x => x.OrderId == orderId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveOrderAsync(Order p)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                await context.Orders.AddAsync(p);
                await context.SaveChangesAsync(); 

                int orderId = p.OrderId;
                foreach (var orderDetail in p.OrderDetails)
                {
                    orderDetail.OrderId = orderId;

                    var existingDetail = await context.OrderDetails
                        .FirstOrDefaultAsync(od => od.OrderId == orderId && od.ProductId == orderDetail.ProductId);

                    if (existingDetail == null) 
                    {
                        await context.OrderDetails.AddAsync(orderDetail);
                    }
                }

                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception("Error: " + e.InnerException?.Message ?? e.Message);
            }
        }

        public static async Task UpdateOrderAsync(Order p)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                context.Entry(p).State = EntityState.Modified;
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task DeleteOrderAsync(int orderId)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                var order = await context.Orders.SingleOrDefaultAsync(c => c.OrderId == orderId);

                if (order != null)
                {
                    context.Orders.Remove(order);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
