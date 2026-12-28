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
        public IActionResult CreateSale([FromBody] CreateSaleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sale = _saleService.CreateSale(dto);
            if (sale == null)
                return BadRequest(new { message = "Could not create sale. Please verify user, items, and stock availability." });

            return CreatedAtAction(nameof(GetById), new { id = sale.SaleId }, sale);
        }

        // GET: api/Sales (All orders - Employee/Admin)
        [HttpGet]
        public IActionResult GetAll()
        {
            var sales = _saleService.GetAllSales();
            return Ok(sales);
        }

        // GET: api/Sales/user/{userId} (Customer order history)
        [HttpGet("user/{userId:int}")]
        public IActionResult GetByUser(int userId)
        {
            var sales = _saleService.GetSalesByUser(userId);
            return Ok(sales);
        }

        // GET: api/Sales/{id} (Invoice details)
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var sale = _saleService.GetSaleById(id);
            if (sale == null)
                return NotFound(new { message = "Sale not found." });

            return Ok(sale);
        }

        // PATCH: api/Sales/{id}/status (Employee/Admin status update)
        [HttpPatch("{id:int}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] UpdateSaleStatusDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = _saleService.UpdateStatus(id, dto.Status);
            if (!success)
                return BadRequest(new { message = "Failed to update sale status. Sale may not exist, status may be invalid, or order is already cancelled." });

            return NoContent();
        }

        // GET: api/Sales/dashboard?lowStockThreshold=10 (Admin-only dashboard)
        [HttpGet("dashboard")]
        public IActionResult GetDashboard([FromQuery] int lowStockThreshold = 10)
        {
            var dashboard = _saleService.GetDashboard(lowStockThreshold);
            return Ok(dashboard);
        }
    }
}