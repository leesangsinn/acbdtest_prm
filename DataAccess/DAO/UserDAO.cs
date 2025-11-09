using BusinessObject.Models;
using DataAccess.DTO.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataAccess.DAO
{
    public class UserDAO
    {
        public static async Task<List<AspNetUser>> GetAspNetUsersAsync()
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                return await context.AspNetUsers.ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<AspNetUser?> FindAspNetUserByIdAsync(int id)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                return await context.AspNetUsers.SingleOrDefaultAsync(x => x.Id == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task SaveAspNetUserAsync(AspNetUser p)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                await context.AspNetUsers.AddAsync(p);
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task UpdateAspNetUserAsync(AspNetUser p)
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

        public static async Task DeleteAspNetUserAsync(int id)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                var user = await context.AspNetUsers.SingleOrDefaultAsync(c => c.Id == id);

                if (user != null)
                {
                    context.AspNetUsers.Remove(user);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static async Task<AspNetUser?> FindUserByUserNamePassWordAsync(LoginRequest loginRequest)
        {
            try
            {
                await using var context = new MyEStoreDBContext();
                return await context.AspNetUsers
                    .FirstOrDefaultAsync(x => x.UserName == loginRequest.UserName && x.PasswordHash == loginRequest.PasswordHash);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
