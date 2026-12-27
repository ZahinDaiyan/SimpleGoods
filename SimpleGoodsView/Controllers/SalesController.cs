using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SimpleGoodsBAL.DTOs.Sales;
using SimpleGoodsView.Models;

namespace SimpleGoodsView.Controllers
{
    [Route("Sales")]
    public class SalesController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5252/api");
        private readonly HttpClient _httpClient;

        public SalesController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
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
                return null;
            }
        }

        // Customer: Own order history
        [HttpGet]
        [Route("MyOrders")]
        public IActionResult MyOrders()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            List<SaleResponseDto> sales = new();
            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Sales/user/{userId.Value}").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                sales = JsonConvert.DeserializeObject<List<SaleResponseDto>>(data) ?? new();
            }

            return View(sales);
        }

        // Customer/Employee/Admin: Printable Invoice with live BDT total
        [HttpGet]
        [Route("Invoice/{id:int}")]
        public IActionResult Invoice(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Sales/{id}").Result;

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var data = response.Content.ReadAsStringAsync().Result;
            var sale = JsonConvert.DeserializeObject<SaleResponseDto>(data);
            if (sale == null)
                return NotFound();

            // Prevent customers from viewing another customer's invoice
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!IsAdmin() && !IsEmployee() && sale.UserId != currentUserId)
                return RedirectToAction("MyOrders");

            var model = new InvoiceViewModel
            {
                Sale = sale,
                UsdToBdtRate = FetchUsdToBdtRate()
            };

            return View(model);
        }

        // Employee & Admin: View all incoming orders
        [HttpGet]
        [Route("Manage")]
       public IActionResult Manage()
        {
            if (!IsLoggedIn() || (!IsAdmin() && !IsEmployee()))
                return RedirectToAction("Login", "Account");

            List<SaleResponseDto> sales = new();
            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Sales").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                sales = JsonConvert.DeserializeObject<List<SaleResponseDto>>(data) ?? new();
            }

            return View(sales);
        }

        // Employee & Admin: Update order status (PATCH)
        [HttpPost]
        [Route("UpdateStatus")]
        public IActionResult UpdateStatus(int saleId, string status)
        {
            if (!IsLoggedIn() || (!IsAdmin() && !IsEmployee()))
                return RedirectToAction("Login", "Account");

            var dto = new UpdateSaleStatusDto { Status = status };
            var content = new StringContent(
                JsonConvert.SerializeObject(dto),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = _httpClient
                .PatchAsync($"{_httpClient.BaseAddress}/Sales/{saleId}/status", content).Result;

            if (response.IsSuccessStatusCode)
                TempData["Success"] = $"Order #{saleId} updated to '{status}'.";
            else
                TempData["Error"] = $"Could not update Order #{saleId}: {response.Content.ReadAsStringAsync().Result}";

            return RedirectToAction("Manage");
        }

        // Admin-only: Financial & Sales Dashboard
        [HttpGet]
        [Route("Dashboard")]
        public IActionResult Dashboard(int lowStockThreshold = 10)
        {
            if (!IsLoggedIn() || !IsAdmin())
                return RedirectToAction("Login", "Account");

            SalesDashboardDto dashboard = new();
            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Sales/dashboard?lowStockThreshold={lowStockThreshold}").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                dashboard = JsonConvert.DeserializeObject<SalesDashboardDto>(data) ?? new();
            }

            var model = new AdminDashboardViewModel
            {
                Dashboard = dashboard,
                UsdToBdtRate = FetchUsdToBdtRate()
            };

            return View(model);
        }
    }
}