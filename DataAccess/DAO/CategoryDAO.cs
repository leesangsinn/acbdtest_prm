using BusinessObject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class CategoryDAO
    {
        public static async Task<List<Category>> GetCategoriesAsync()
        {
            try
            {
                await using var context = new MyEStoreDBContext(); // `await using` để quản lý context
                return await context.Categories.ToListAsync(); // Truy vấn async
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}