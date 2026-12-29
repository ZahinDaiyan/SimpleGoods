using Microsoft.AspNetCore.Mvc;
using SimpleGoodsAPI.Attributes;
using SimpleGoodsBLL.DTOs.Auth;
using SimpleGoodsBLL.DTOs.Sales;
using SimpleGoodsBLL.Repository;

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

        private UserResponseDto? CurrentUser =>
            HttpContext.Items["CurrentUser"] as UserResponseDto;

        private bool IsStaff =>
            CurrentUser?.Roles.Any(r =>
                string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(r, "Employee", StringComparison.OrdinalIgnoreCase)) == true;

        // POST: api/Sales (Checkout)
        [HttpPost]
        [Role]
        public IActionResult CreateSale(CreateSaleDto dto)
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
        [Role("Admin", "Employee")]
        public IActionResult GetAll()
        {
            var sales = _saleService.GetAllSales();
            return Ok(sales);
        }

        // GET: api/Sales/user/{userId} (Customer order history or Staff)
        [HttpGet("user/{userId:int}")]
        [Role]
        public IActionResult GetByUser(int userId)
        {
            if (!IsStaff && CurrentUser?.UserId != userId)
                return Forbid();

            var sales = _saleService.GetSalesByUser(userId);
            return Ok(sales);
        }

        // GET: api/Sales/{id} (Invoice details)
        [HttpGet("{id:int}")]
        [Role]
        public IActionResult GetById(int id)
        {
            var sale = _saleService.GetSaleById(id);
            if (sale == null)
                return NotFound(new { message = "Sale not found." });

            return Ok(sale);
        }

        // PATCH: api/Sales/{id}/status (Employee/Admin status update)
        [HttpPatch("{id:int}/status")]
        [Role("Admin", "Employee")]
        public IActionResult UpdateStatus(int id, UpdateSaleStatusDto dto)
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
        [Role("Admin")]
        public IActionResult GetDashboard([FromQuery] int lowStockThreshold = 10)
        {
            var dashboard = _saleService.GetDashboard(lowStockThreshold);
            return Ok(dashboard);
        }
    }
}