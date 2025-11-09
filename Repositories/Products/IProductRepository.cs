using BusinessObject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Products
{
    public interface IProductRepository
    {
        Task SaveProductAsync(Product p);
        Task<Product?> GetProductByIdAsync(int id);
        Task DeleteProductAsync(int id);
        Task UpdateProductAsync(Product p);
        Task<List<Category>> GetCategoriesAsync();
        Task<List<Product>> GetProductsAsync(decimal? priceFrom, decimal? priceTo, string? productName);
    }
}
