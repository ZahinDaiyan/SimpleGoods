using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBLL.DTOs.Roles;
using SimpleGoodsView.Attributes;
using SimpleGoodsView.Models;

namespace SimpleGoodsView.Controllers
{
    [Route("Roles")]
    [Role("Admin")]
    public class RolesController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public RolesController(HttpClient client)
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

        [Route("Index")]
        public IActionResult Index()
        {
            List<RoleViewModel> roles = new List<RoleViewModel>();
            AttachAuthToken();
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
        public IActionResult AssignRole(AssignRoleViewModel model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var dto = new AssignRoleDto
            {
                UserId = model.UserId,
                RoleId = model.RoleId
            };

            AttachAuthToken();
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
        public IActionResult RemoveRole(AssignRoleViewModel model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var dto = new AssignRoleDto
            {
                UserId = model.UserId,
                RoleId = model.RoleId
            };

            AttachAuthToken();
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