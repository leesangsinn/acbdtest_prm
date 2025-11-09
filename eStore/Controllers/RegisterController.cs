using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using DataAccess.DTO.Users;
using BusinessObject.Models;

namespace eStore.Controllers
{
    public class RegisterController : Controller
    {
        private readonly HttpClient _client;
        private readonly string _userApiUrl;

        public RegisterController(IConfiguration config)
        {
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _userApiUrl = "https://localhost:7146/api/Users";
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAsync(CreateUserRequest user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var jsonContent = new StringContent(JsonSerializer.Serialize(user), Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _client.PostAsync(_userApiUrl, jsonContent);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Success = "Registration success.";
                return View();
            }

            ViewBag.Error = "Registration failed. Please try again.";
            return View();
        }
    }
}
