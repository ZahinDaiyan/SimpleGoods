using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBAL.DTOs.Categories;
using SimpleGoodsBAL.DTOs.Products;

namespace SimpleGoodsView.Controllers
{
    public class HomeController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public HomeController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
        }

        private List<ProductResponseDto> FetchProducts(int? categoryId = null)
        {
            var url = categoryId.HasValue
                ? $"{_httpClient.BaseAddress}/Products/category/{categoryId.Value}"
                : $"{_httpClient.BaseAddress}/Products";

            HttpResponseMessage response = _httpClient.GetAsync(url).Result;
            if (!response.IsSuccessStatusCode)
                return new List<ProductResponseDto>();

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<ProductResponseDto>>(data) ?? new();
        }

        private List<CategoryResponseDto> FetchCategories()
        {
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Categories").Result;
            if (!response.IsSuccessStatusCode)
                return new List<CategoryResponseDto>();

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<CategoryResponseDto>>(data) ?? new();
        }

        // Admin product list (Add, Edit, Soft-Delete)
        public IActionResult Index()
        {
            var products = FetchProducts();
            return View(products);
        }

        // Employee product list (Add & Edit only — fixed typo from EmploeeIndex)
        public IActionResult EmployeeIndex()
        {
            var products = FetchProducts();
            return View(products);
        }

        // Customer storefront (Browse by category, Add to Cart later)
        public IActionResult CustomerIndex(int? categoryId = null)
        {
            ViewBag.Categories = FetchCategories();
            ViewBag.SelectedCategoryId = categoryId;
            var products = FetchProducts(categoryId);
            return View(products);
        }

        public IActionResult AboutUs()
        {
            return View();
        }
    }
}
