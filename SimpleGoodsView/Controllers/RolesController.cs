using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBAL.DTOs.Roles;
using SimpleGoodsView.Models;

namespace SimpleGoodsView.Controllers
{
    [Route("Roles")]
    public class RolesController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public RolesController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
        }

        private bool IsLoggedIn() => HttpContext.Session.GetString("IsLoggedIn") == "true";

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

            List<RoleViewModel> roles = new List<RoleViewModel>();
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Roles").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                roles = JsonConvert.DeserializeObject<List<RoleViewModel>>(data) ?? new List<RoleViewModel>();
            }

            return View(roles);
        }

        [HttpPost]
        [Route("AssignRole")]
        [ValidateAntiForgeryToken]
        public IActionResult AssignRole(AssignRoleViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var dto = new AssignRoleDto
            {
                UserId = model.UserId,
                RoleId = model.RoleId
            };

            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Roles/assign", dto).Result;

            if (!response.IsSuccessStatusCode)
                TempData["Error"] = "Could not assign role. Check User ID and Role.";
            else
                TempData["Success"] = "Role assigned.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("RemoveRole")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveRole(AssignRoleViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var dto = new AssignRoleDto
            {
                UserId = model.UserId,
                RoleId = model.RoleId
            };

            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Roles/remove", dto).Result;

            if (!response.IsSuccessStatusCode)
                TempData["Error"] = "Could not remove role.";
            else
                TempData["Success"] = "Role removed.";

            return RedirectToAction("Index");
        }
    }
}