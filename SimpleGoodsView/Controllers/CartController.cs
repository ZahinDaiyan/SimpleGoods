using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SimpleGoodsBAL.DTOs.Products;
using SimpleGoodsBAL.DTOs.Sales;
using SimpleGoodsView.Models;

namespace SimpleGoodsView.Controllers
{
    [Route("Cart")]
    public class CartController : Controller
    {
        private const string CartSessionKey = "ShoppingCart";
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public CartController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("IsLoggedIn") == "true";
        }

        private List<CartItemViewModel> GetCartFromSession()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(json))
                return new List<CartItemViewModel>();

            return JsonConvert.DeserializeObject<List<CartItemViewModel>>(json) ?? new List<CartItemViewModel>();
        }

        private void SaveCartToSession(List<CartItemViewModel> cart)
        {
            var json = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString(CartSessionKey, json);
        }

        private decimal? FetchUsdToBdtRate()
        {
            try
            {
                using var currencyClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                HttpResponseMessage response = currencyClient
                    .GetAsync("https://api.frankfurter.app/latest?from=USD&to=BDT").Result;

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = response.Content.ReadAsStringAsync().Result;
                var obj = JObject.Parse(json);
                return obj["rates"]?["BDT"]?.Value<decimal>();
            }
            catch
            {
                // Fail gracefully if offline or API rate-limits
                return null;
            }
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var model = new CartViewModel
            {
                Items = GetCartFromSession(),
                UsdToBdtRate = FetchUsdToBdtRate()
            };

            return View(model);
        }

        [HttpPost]
        [Route("Add")]
        public IActionResult Add(int productId, int quantity = 1)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            if (quantity < 1) quantity = 1;

            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Products/{productId}").Result;

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("CustomerIndex", "Home");
            }

            var data = response.Content.ReadAsStringAsync().Result;
            var product = JsonConvert.DeserializeObject<ProductResponseDto>(data);

            if (product == null || !product.IsActive || product.StockQuantity <= 0)
            {
                TempData["Error"] = "This product is currently out of stock.";
                return RedirectToAction("CustomerIndex", "Home");
            }

            var cart = GetCartFromSession();
            var existing = cart.FirstOrDefault(i => i.ProductId == product.ProductId);

            if (existing != null)
            {
                existing.Quantity = Math.Min(existing.Quantity + quantity, product.StockQuantity);
                existing.UnitPrice = product.Price;
                existing.MaxStock = product.StockQuantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    ImageUrl = product.ImageUrl,
                    UnitPrice = product.Price,
                    Quantity = Math.Min(quantity, product.StockQuantity),
                    MaxStock = product.StockQuantity
                });
            }

            SaveCartToSession(cart);
            TempData["Success"] = $"Added '{product.Name}' to your cart.";
            return RedirectToAction("CustomerIndex", "Home");
        }

        [HttpPost]
        [Route("UpdateQuantity")]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = Math.Min(quantity, item.MaxStock);
                }
                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("Remove")]
        public IActionResult Remove(int productId)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var cart = GetCartFromSession();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCartToSession(cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("Checkout")]
        public IActionResult Checkout()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var cart = GetCartFromSession();
            if (!cart.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index");
            }

            var dto = new CreateSaleDto
            {
                UserId = userId.Value,
                Items = cart.Select(i => new SaleItemRequestDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            };

            HttpResponseMessage response = _httpClient
                .PostAsJsonAsync($"{_httpClient.BaseAddress}/Sales", dto).Result;

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = response.Content.ReadAsStringAsync().Result;
                TempData["Error"] = $"Checkout failed: {errorBody}";
                return RedirectToAction("Index");
            }

            var data = response.Content.ReadAsStringAsync().Result;
            var createdSale = JsonConvert.DeserializeObject<SaleResponseDto>(data);

            // Clear session cart after successful order
            HttpContext.Session.Remove(CartSessionKey);

            if (createdSale != null)
                return RedirectToAction("Invoice", "Sales", new { id = createdSale.SaleId });

            return RedirectToAction("MyOrders", "Sales");
        }
    }
}
