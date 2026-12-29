using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SimpleGoodsBAL.DTOs.Categories;
using SimpleGoodsBAL.DTOs.Products;
using SimpleGoodsView.Models;

namespace SimpleGoodsView.Controllers
{
    [Route("Products")]
    public class ProductsController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;
        private readonly IWebHostEnvironment _env;

        public ProductsController(HttpClient client, IWebHostEnvironment env)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
            _env = env;
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("IsLoggedIn") == "true";
        }

        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? string.Empty;
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
        }

        private bool IsEmployee()
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? string.Empty;
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Employee");
        }

        private List<CategoryResponseDto> FetchCategories()
        {
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Categories").Result;
            if (!response.IsSuccessStatusCode)
                return new List<CategoryResponseDto>();

            var data = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<CategoryResponseDto>>(data) ?? new List<CategoryResponseDto>();
        }

        private string? SaveProductImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            if (!allowed.Contains(ext))
                return null;

            var folder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(folder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            file.CopyTo(stream);

            return $"/images/products/{fileName}";
        }

        private void DeleteProductImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/images/products/"))
                return;

            var filePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            if (!IsLoggedIn() || (!IsAdmin() && !IsEmployee()))
                return RedirectToAction("Login", "Account");

            List<ProductResponseDto> products = new();
            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Products").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                products = JsonConvert.DeserializeObject<List<ProductResponseDto>>(data) ?? new();
            }

            return View(products);
        }

        [HttpGet]
        [Route("Details/{id:int}")]
        public IActionResult Details(int id)
        {
            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Products/{id}").Result;

            if (!response.IsSuccessStatusCode)
                return RedirectToAction("CustomerIndex", "Home");

            var data = response.Content.ReadAsStringAsync().Result;
            var product = JsonConvert.DeserializeObject<ProductResponseDto>(data);

            if (product == null)
                return RedirectToAction("CustomerIndex", "Home");

            return View(product);
        }

        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            if (!IsLoggedIn() || (!IsAdmin() && !IsEmployee()))
                return RedirectToAction("Login", "Account");

            var model = new ProductViewModel
            {
                Categories = FetchCategories()
            };

            return View(model);
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create(ProductViewModel model)
        {
            if (!IsLoggedIn() || (!IsAdmin() && !IsEmployee()))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.Categories = FetchCategories();
                return View(model);
            }

            var uploadedUrl = SaveProductImage(model.ImageFile);
            if (uploadedUrl != null)
                model.ImageUrl = uploadedUrl;

            var dto = new SaveProductDto
            {
                Name = model.Name,
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                IsActive = model.IsActive,
                CategoryId = model.CategoryId
            };

            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Products", dto).Result;

            if (response.IsSuccessStatusCode)
                return IsAdmin() ? RedirectToAction("Index", "Home") : RedirectToAction("EmployeeIndex", "Home");

            ViewData["Error"] = "Could not create product.";
            model.Categories = FetchCategories();
            return View(model);
        }

        [HttpGet]
        [Route("Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn() || (!IsAdmin() && !IsEmployee()))
                return RedirectToAction("Login", "Account");

            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Products/{id}").Result;
            if (!response.IsSuccessStatusCode)
                return IsAdmin() ? RedirectToAction("Index", "Home") : RedirectToAction("EmployeeIndex", "Home");

            var data = response.Content.ReadAsStringAsync().Result;
            var product = JsonConvert.DeserializeObject<ProductResponseDto>(data);
            if (product == null)
                return IsAdmin() ? RedirectToAction("Index", "Home") : RedirectToAction("EmployeeIndex", "Home");

            var model = new ProductViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                IsActive = product.IsActive,
                CategoryId = product.CategoryId,
                Categories = FetchCategories()
            };

            return View(model);
        }

        [HttpPost]
        [Route("Edit/{id:int}")]
        public IActionResult Edit(int id, ProductViewModel model)
        {
            if (!IsLoggedIn() || (!IsAdmin() && !IsEmployee()))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.Categories = FetchCategories();
                return View(model);
            }

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadedUrl = SaveProductImage(model.ImageFile);
                if (uploadedUrl != null)
                {
                    DeleteProductImage(model.ImageUrl);
                    model.ImageUrl = uploadedUrl;
                }
            }

            var dto = new SaveProductDto
            {
                Name = model.Name,
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                IsActive = model.IsActive,
                CategoryId = model.CategoryId
            };

            HttpResponseMessage response = _httpClient
                .PutAsJsonAsync($"{_httpClient.BaseAddress}/Products/{id}", dto).Result;

            if (response.IsSuccessStatusCode)
                return IsAdmin() ? RedirectToAction("Index", "Home") : RedirectToAction("EmployeeIndex", "Home");

            ViewData["Error"] = "Could not update product.";
            model.Categories = FetchCategories();
            return View(model);
        }

        [HttpPost]
        [Route("Delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn() || !IsAdmin())
                return RedirectToAction("Login", "Account");

            _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/Products/{id}").Wait();
            return RedirectToAction("Index", "Products");
        }
    }
}