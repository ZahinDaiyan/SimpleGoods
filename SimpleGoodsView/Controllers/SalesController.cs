using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SimpleGoodsBLL.DTOs.Sales;
using SimpleGoodsView.Attributes;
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

        private decimal? FetchUsdToBdtRate()
        {
            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                var response = client.GetAsync("https://api.frankfurter.dev/v2/rate/usd/bdt").Result;
                if (!response.IsSuccessStatusCode)
                    return null;

                var json = response.Content.ReadAsStringAsync().Result;
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("rate", out var rateElement) &&
                    rateElement.TryGetDecimal(out var rate))
                {
                    return rate;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Customer: Own order history
        [HttpGet]
        [Route("MyOrders")]
        [Role]
        public IActionResult MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            List<SaleResponseDto> sales = new();
            AttachAuthToken();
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
        [Role]
        public IActionResult Invoice(int id)
        {
            AttachAuthToken();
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
        [Role("Admin", "Employee")]
        public IActionResult Manage()
        {
            List<SaleResponseDto> sales = new();
            AttachAuthToken();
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
        [Role("Admin", "Employee")]
        public IActionResult UpdateStatus(int saleId, string status)
        {
            var dto = new UpdateSaleStatusDto { Status = status };
            var content = new StringContent(
                JsonConvert.SerializeObject(dto),
                Encoding.UTF8,
                "application/json");

            AttachAuthToken();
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
        [Role("Admin")]
        public IActionResult Dashboard(int lowStockThreshold = 10)
        {
            SalesDashboardDto dashboard = new();
            AttachAuthToken();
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