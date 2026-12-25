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

            ViewBag.Roles = roles;
            return View(roles);
        }

        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateRoleViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return View(model);

            var dto = new CreateRoleDto
            {
                RoleName = model.RoleName
            };

            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Roles", dto).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewData["Error"] = response.Content.ReadAsStringAsync().Result;
            return View(model);
        }

        [HttpGet]
        [Route("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Roles/{id}").Result;

            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var data = response.Content.ReadAsStringAsync().Result;
            var role = JsonConvert.DeserializeObject<RoleViewModel>(data);
            if (role == null)
                return RedirectToAction("Index");

            var model = new CreateRoleViewModel
            {
                RoleName = role.RoleName
            };

            ViewBag.RoleId = role.RoleId;
            return View(model);
        }

        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CreateRoleViewModel model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
            {
                ViewBag.RoleId = id;
                return View(model);
            }

            var dto = new CreateRoleDto
            {
                RoleName = model.RoleName
            };

            HttpResponseMessage response = _httpClient
                .PutAsJsonAsync($"{_httpClient.BaseAddress}/Roles/{id}", dto).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewData["Error"] = response.Content.ReadAsStringAsync().Result;
            ViewBag.RoleId = id;
            return View(model);
        }

        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");
            if (!IsAdmin())
                return RedirectToAction("Index", "Home");

            HttpResponseMessage response = _httpClient
                .DeleteAsync($"{_httpClient.BaseAddress}/Roles/{id}").Result;

            return RedirectToAction("Index");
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

            return RedirectToAction("Index");
        }
    }
}

