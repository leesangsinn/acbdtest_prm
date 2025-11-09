using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class ProductDAO
    {
        public static async Task<List<Product>> GetProductsAsync(decimal? priceFrom, decimal? priceTo, string? productName)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                var query = context.Products.AsQueryable();

                // Nếu productName không phải null và không rỗng, áp dụng lọc theo tên sản phẩm
                if (!string.IsNullOrEmpty(productName))
                {
                    query = query.Where(p => p.ProductName.Contains(productName)); // Tìm kiếm sản phẩm theo tên
                }

                // Nếu priceFrom có giá trị, lọc theo giá từ
                if (priceFrom.HasValue)
                {
                    query = query.Where(p => p.UnitPrice >= priceFrom.Value); // Lọc sản phẩm có giá >= priceFrom
                }

                // Nếu priceTo có giá trị, lọc theo giá đến
                if (priceTo.HasValue)
                {
                    query = query.Where(p => p.UnitPrice <= priceTo.Value); // Lọc sản phẩm có giá <= priceTo
                }

                return await query.ToListAsync(); // Trả về danh sách sản phẩm đã lọc
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }


        public static async Task<Product?> FindProductByIdAsync(int prodId)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                return await context.Products.SingleOrDefaultAsync(x => x.ProductId == prodId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveProductAsync(Product p)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                await context.Products.AddAsync(p);
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateProductAsync(Product p)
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

        public static async Task DeleteProductAsync(int productId)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                var product = await context.Products.SingleOrDefaultAsync(c => c.ProductId == productId);

                if (product != null)
                {
                    context.Products.Remove(product);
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
