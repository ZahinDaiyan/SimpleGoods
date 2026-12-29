using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBLL.DTOs.Categories;
using SimpleGoodsView.Attributes;
using SimpleGoodsView.Models;

namespace SimpleGoodsView.Controllers
{
    [Route("Categories")]
    [Role("Admin")]
    public class CategoriesController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public CategoriesController(HttpClient client)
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
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            List<CategoryResponseDto> categories = new();
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Categories").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                categories = JsonConvert.DeserializeObject<List<CategoryResponseDto>>(data) ?? new();
            }

            return View(categories);
        }

        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            return View(new CategoryViewModel());
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new SaveCategoryDto
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive
            };

            AttachAuthToken();
            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Categories", dto).Result;

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewData["Error"] = "Could not create category.";
            return View(model);
        }

        [HttpGet]
        [Route("Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Categories/{id}").Result;
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var data = response.Content.ReadAsStringAsync().Result;
            var category = JsonConvert.DeserializeObject<CategoryResponseDto>(data);
            if (category == null)
                return RedirectToAction("Index");

            var model = new CategoryViewModel
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [Route("Edit/{id:int}")]
        public IActionResult Edit(int id, CategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new SaveCategoryDto
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive
            };

            AttachAuthToken();
            HttpResponseMessage response = _httpClient
                .PutAsJsonAsync($"{_httpClient.BaseAddress}/Categories/{id}", dto).Result;

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewData["Error"] = "Could not update category.";
            return View(model);
        }

        [HttpPost]
        [Route("Delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            AttachAuthToken();
            _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/Categories/{id}").Wait();
            return RedirectToAction("Index");
        }
    }
}