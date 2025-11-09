using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class OrderDetailDAO
    {
        public static async Task<List<OrderDetail>> GetOrderDetailByOrderIdAsync(int OId)
        {
            var listOrderDetails = new List<OrderDetail>();
            try
            {
                using (var context = new MyEStoreDBContext())
                {
                    listOrderDetails = await context.OrderDetails
                        .Where(o => o.OrderId == OId)
                        .ToListAsync(); // Sử dụng ToListAsync thay vì ToList để bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return listOrderDetails;
        }

        public static async Task SaveOrderDetailAsync(OrderDetail p)
        {
            try
            {
                using (var context = new MyEStoreDBContext())
                {
                    await context.OrderDetails.AddAsync(p); // Dùng AddAsync để thêm bất đồng bộ
                    await context.SaveChangesAsync(); // Dùng SaveChangesAsync để lưu thay đổi bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateOrderDetailAsync(OrderDetail p)
        {
            try
            {
                using (var context = new MyEStoreDBContext())
                {
                    context.Entry(p).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    await context.SaveChangesAsync(); // Dùng SaveChangesAsync để lưu thay đổi bất đồng bộ
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task DeleteOrderDetailAsync(OrderDetail p)
        {
            try
            {
                using (var context = new MyEStoreDBContext())
                {
                    var orderDetailToDelete = await context.OrderDetails
                        .SingleOrDefaultAsync(c => c.ProductId == p.ProductId && c.OrderId == p.OrderId); // Dùng SingleOrDefaultAsync

                    if (orderDetailToDelete != null)
                    {
                        context.OrderDetails.Remove(orderDetailToDelete);
                        await context.SaveChangesAsync(); // Dùng SaveChangesAsync để lưu thay đổi bất đồng bộ
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
