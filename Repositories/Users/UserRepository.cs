using BusinessObject.Models;
using DataAccess.DAO;
using DataAccess.DTO.Users;
using Repositories.AspNetUsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        public async Task DeleteAspNetUserAsync(int id) => await UserDAO.DeleteAspNetUserAsync(id);
        public async Task SaveAspNetUserAsync(AspNetUser p) => await UserDAO.SaveAspNetUserAsync(p);
        public async Task UpdateAspNetUserAsync(AspNetUser p) => await UserDAO.UpdateAspNetUserAsync(p);
        public async Task<List<AspNetUser>> GetAspNetUsersAsync() => await UserDAO.GetAspNetUsersAsync();
        public async Task<AspNetUser?> GetAspNetUserByIdAsync(int id) => await UserDAO.FindAspNetUserByIdAsync(id);
        public async Task<AspNetUser?> FindUserByUserNamePassWordAsync(LoginRequest loginRequest) => await UserDAO.FindUserByUserNamePassWordAsync(loginRequest);

    }
}
