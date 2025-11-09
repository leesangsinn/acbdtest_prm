using AutoMapper;
using BusinessObject.Models;
using DataAccess.DTO.Users;
using Microsoft.AspNetCore.Mvc;
using Repositories.AspNetUsers;
using Repositories.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IUserRepository _repository = new UserRepository();

        public UsersController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AspNetUser>>> GetUsers()
        {
            var users = await _repository.GetAspNetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AspNetUser>> GetUserById(int id)
        {
            var user = await _repository.GetAspNetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> PostUser(CreateUserRequest request)
        {
            var createUser = _mapper.Map<AspNetUser>(request);
            await _repository.SaveAspNetUserAsync(createUser);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _repository.GetAspNetUserByIdAsync(id);
            if (user == null) return NotFound();
            await _repository.DeleteAspNetUserAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserRequest request)
        {
            var existingUser = await _repository.GetAspNetUserByIdAsync(id);
            if (existingUser == null) return NotFound();

            var updateUser = _mapper.Map<AspNetUser>(request);
            await _repository.UpdateAspNetUserAsync(updateUser);
            return NoContent();
        }

        // Login API
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest loginModel)
        {
            var user = await _repository.FindUserByUserNamePassWordAsync(loginModel);
            if (user == null)
            {
                return NotFound("Invalid email or password");
            }
            return Ok(user);
        }
    }
}
