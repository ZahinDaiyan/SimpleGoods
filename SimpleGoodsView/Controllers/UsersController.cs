using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBAL.DTOs.Users;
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

        private bool IsLoggedIn() => HttpContext.Session.GetString("IsLoggedIn") == "true";

        private int? GetCurrentUserId() => HttpContext.Session.GetInt32("UserId");

        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? string.Empty;
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
        }

        [Route("Index")]
        public IActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            List<UserViewModel> users = new List<UserViewModel>();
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
        public IActionResult Details(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var currentUserId = GetCurrentUserId();
            if (!IsAdmin() && currentUserId != id)
                return RedirectToAction("Index", "Home");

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
        public IActionResult EditProfile()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return RedirectToAction("Login", "Account");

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
        public IActionResult EditProfile(EditProfileViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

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
        public IActionResult ChangePassword()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [Route("ChangePassword")]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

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