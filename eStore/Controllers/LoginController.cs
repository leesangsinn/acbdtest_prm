using BusinessObject.Models;
using DataAccess.DTO.Users;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace eStore.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _client;
        private readonly string _userApiUrl;

        public LoginController(IConfiguration config)
        {
            _config = config;
            _client = new HttpClient();
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _userApiUrl = "https://localhost:7146/api/Users";
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LoginAsync(LoginRequest user)
        { 
            // Lấy thông tin admin từ cấu hình
            string adminEmail = _config["AdminAccount:Email"];
            string adminPassword = _config["AdminAccount:Password"];

            // Kiểm tra nếu là admin
            if (user.UserName == adminEmail && user.PasswordHash == adminPassword)
            {
                HttpContext.Session.SetString("UserEmail", adminEmail);
                return RedirectToAction("Index", "Product");
            }

            // Chuẩn bị dữ liệu để gửi API
            var jsonContent = new StringContent(JsonSerializer.Serialize(user), Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _client.PostAsync($"{_userApiUrl}/login", jsonContent);

            // Kiểm tra phản hồi từ API
            if (response.IsSuccessStatusCode)
            {
                string strData = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(strData)) // Kiểm tra dữ liệu trống
                {
                    ViewBag.Error = "Invalid username or password!";
                    return View();
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                try
                {
                    AspNetUser userInfo = JsonSerializer.Deserialize<AspNetUser>(strData, options);
                    if (userInfo != null)
                    {
                        HttpContext.Session.SetString("UserEmail", userInfo.UserName);
                        HttpContext.Session.SetInt32("UserId", userInfo.Id);
                        return RedirectToAction("GetOrdersUser", "Order"); 
                    }
                }
                catch (JsonException)
                {
                    ViewBag.Error = "Login failed! Invalid response from server.";
                    return View();
                }
            }

            // Nếu API trả về lỗi
            ViewBag.Error = "Invalid username or password!";
            return View();
        }
    }
}
