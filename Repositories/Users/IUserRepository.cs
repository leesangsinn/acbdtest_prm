using BusinessObject.Models;
using DataAccess.DTO.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.AspNetUsers
{
    public interface IUserRepository
    {
        Task SaveAspNetUserAsync(AspNetUser p);
        Task<AspNetUser?> GetAspNetUserByIdAsync(int id);
        Task DeleteAspNetUserAsync(int id);
        Task UpdateAspNetUserAsync(AspNetUser p);
        Task<List<AspNetUser>> GetAspNetUsersAsync();
        Task<AspNetUser?> FindUserByUserNamePassWordAsync(LoginRequest loginRequest);
    }
}
