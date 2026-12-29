using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBLL.DTOs.Auth;
using SimpleGoodsView.Attributes;
using SimpleGoodsView.Models;
using System.Net.Http.Headers;

namespace SimpleGoodsView.Controllers
{
    [Route("Account")]
    public class AccountController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public AccountController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
        }

        private void AttachAuthToken()
        {
            var token = HttpContext.Session.GetString("AuthToken");
            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        [HttpGet]
        [Route("Register")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [Route("Register")]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new RegisterUserDto
            {
                UserName = model.UserName,
                EmailAddress = model.EmailAddress,
                Password = model.Password
            };

            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Auth/register", dto).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Login");
            }

            ViewData["Error"] = response.Content.ReadAsStringAsync().Result;
            return View(model);
        }

        [HttpGet]
        [Route("/")]
        [Route("Login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new LoginDto
            {
                EmailAddress = model.EmailAddress,
                Password = model.Password
            };

            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Auth/login", dto).Result;

            if (!response.IsSuccessStatusCode)
            {
                ViewData["Error"] = "Invalid email or password.";
                return View(model);
            }

            var data = response.Content.ReadAsStringAsync().Result;
            var user = JsonConvert.DeserializeObject<UserResponseDto>(data);

            if (user == null)
            {
                ViewData["Error"] = "Could not read user data.";
                return View(model);
            }

            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserRoles", string.Join(",", user.Roles));

            if (!string.IsNullOrWhiteSpace(user.Token))
                HttpContext.Session.SetString("AuthToken", user.Token);

            if (user.Roles.Contains("Admin"))
                return RedirectToAction("Index", "Home");

            if (user.Roles.Contains("Employee"))
                return RedirectToAction("EmployeeIndex", "Home");

            return RedirectToAction("CustomerIndex", "Home");
        }

        [HttpPost]
        [Route("Logout")]
        [Role]
        public IActionResult Logout()
        {
            AttachAuthToken();
            _ = _httpClient.PostAsync($"{_httpClient.BaseAddress}/Auth/logout", null).Result;

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        [HttpGet]
        [Route("AccessDenied")]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
