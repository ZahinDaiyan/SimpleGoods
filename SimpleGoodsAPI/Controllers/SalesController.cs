using Microsoft.AspNetCore.Mvc;
using SimpleGoodsBAL.DTOs.Sales;
using SimpleGoodsBAL.Repository;

namespace SimpleGoodsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        // POST: api/Sales (Checkout)
        [HttpPost]
        public async Task<IActionResult> CreateSale([FromBody] CreateSaleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (sale, error) = await _saleService.CreateSaleAsync(dto);
            if (error != null)
                return BadRequest(new { message = error });

            return CreatedAtAction(nameof(GetById), new { id = sale!.SaleId }, sale);
        }

        // GET: api/Sales (All orders - Employee/Admin)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sales = await _saleService.GetAllSalesAsync();
            return Ok(sales);
        }

        // GET: api/Sales/user/{userId} (Customer order history)
        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var sales = await _saleService.GetSalesByUserAsync(userId);
            return Ok(sales);
        }

        // GET: api/Sales/{id} (Invoice details)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sale = await _saleService.GetSaleByIdAsync(id);
            if (sale == null)
                return NotFound(new { message = "Sale not found." });

            return Ok(sale);
        }

        // PATCH: api/Sales/{id}/status (Employee/Admin status update)
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateSaleStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, error) = await _saleService.UpdateStatusAsync(id, dto.Status);
            if (!success)
            {
                if (error == "Sale not found.")
                    return NotFound(new { message = error });

                return BadRequest(new { message = error });
            }

            return NoContent();
        }

        // GET: api/Sales/dashboard?lowStockThreshold=10 (Admin-only dashboard)
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard([FromQuery] int lowStockThreshold = 10)
        {
            var dashboard = await _saleService.GetDashboardAsync(lowStockThreshold);
            return Ok(dashboard);
        }
    }
}