using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBLL.DTOs.Users;
using SimpleGoodsView.Attributes;
using SimpleGoodsView.Models;

namespace SimpleGoodsView.Controllers
{
    [Route("Users")]
    public class UsersController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public UsersController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
        }

        private int? GetCurrentUserId() => HttpContext.Session.GetInt32("UserId");

        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? string.Empty;
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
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

        [Route("Index")]
        [Role("Admin")]
        public IActionResult Index()
        {
            List<UserViewModel> users = new List<UserViewModel>();
            AttachAuthToken();
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Users").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                users = JsonConvert.DeserializeObject<List<UserViewModel>>(data) ?? new List<UserViewModel>();
            }
            else
            {
                var errorBody = response.Content.ReadAsStringAsync().Result;
                TempData["Error"] = $"Could not load users. ({(int)response.StatusCode} {response.ReasonPhrase}): {errorBody}";
            }

            return View(users);
        }

        [Route("Details/{id}")]
        [Role]
        public IActionResult Details(int id)
        {
            var currentUserId = GetCurrentUserId();
            if (!IsAdmin() && currentUserId != id)
                return RedirectToAction("AccessDenied", "Account");

            AttachAuthToken();
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Users/{id}").Result;
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Could not load user profile.";
                return RedirectToAction("Index", "Home");
            }

            var data = response.Content.ReadAsStringAsync().Result;
            var user = JsonConvert.DeserializeObject<UserViewModel>(data);
            if (user == null)
                return RedirectToAction("Index", "Home");

            ViewBag.IsOwner = (currentUserId == id);
            ViewBag.IsAdmin = IsAdmin();
            return View(user);
        }

        [HttpGet]
        [Route("EditProfile")]
        [Role]
        public IActionResult EditProfile()
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            AttachAuthToken();
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Users/{currentUserId}").Result;
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Could not load profile.";
                return RedirectToAction("Details", new { id = currentUserId });
            }

            var data = response.Content.ReadAsStringAsync().Result;
            var user = JsonConvert.DeserializeObject<UserViewModel>(data);
            if (user == null)
                return RedirectToAction("Index", "Home");

            var model = new EditProfileViewModel
            {
                UserName = user.UserName,
                EmailAddress = user.EmailAddress
            };

            return View(model);
        }

        [HttpPost]
        [Route("EditProfile")]
        [ValidateAntiForgeryToken]
        [Role]
        public IActionResult EditProfile(EditProfileViewModel model)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var dto = new EditUserDto
            {
                UserName = model.UserName,
                EmailAddress = model.EmailAddress
            };

            AttachAuthToken();
            HttpResponseMessage response = _httpClient
                .PutAsJsonAsync($"{_httpClient.BaseAddress}/Users/{currentUserId}/profile", dto).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Profile updated.";
                return RedirectToAction("Details", new { id = currentUserId });
            }

            ViewData["Error"] = response.Content.ReadAsStringAsync().Result;
            return View(model);
        }

        [HttpGet]
        [Route("ChangePassword")]
        [Role]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Route("ChangePassword")]
        [ValidateAntiForgeryToken]
        [Role]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var dto = new ChangePasswordDto
            {
                CurrentPassword = model.CurrentPassword,
                NewPassword = model.NewPassword
            };

            AttachAuthToken();
            HttpResponseMessage response = _httpClient
                .PutAsJsonAsync($"{_httpClient.BaseAddress}/Users/{currentUserId}/password", dto).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Password changed.";
                return RedirectToAction("Details", new { id = currentUserId });
            }

            ViewData["Error"] = response.Content.ReadAsStringAsync().Result;
            return View(model);
        }
    }
}