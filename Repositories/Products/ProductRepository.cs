using BusinessObject.Models;
using DataAccess.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Products
{
    public class ProductRepository : IProductRepository
    {
        public async Task DeleteProductAsync(int id) => await ProductDAO.DeleteProductAsync(id);
        public async Task SaveProductAsync(Product p) => await ProductDAO.SaveProductAsync(p);
        public async Task UpdateProductAsync(Product p) => await ProductDAO.UpdateProductAsync(p);
        public async Task<List<Category>> GetCategoriesAsync() => await CategoryDAO.GetCategoriesAsync();
        public async Task<List<Product>> GetProductsAsync(decimal? priceFrom, decimal? priceTo, string? productName) =>
            await ProductDAO.GetProductsAsync(priceFrom, priceTo, productName);
        public async Task<Product?> GetProductByIdAsync(int id) => await ProductDAO.FindProductByIdAsync(id);

    }
}
