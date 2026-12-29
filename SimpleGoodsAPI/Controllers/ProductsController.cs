using Microsoft.AspNetCore.Mvc;
using SimpleGoodsAPI.Attributes;
using SimpleGoodsBLL.DTOs.Products;
using SimpleGoodsBLL.Repository;

namespace SimpleGoodsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _productService.GetAll();
            return Ok(products);
        }

        [HttpGet("category/{categoryId:int}")]
        public IActionResult GetByCategory(int categoryId)
        {
            var products = _productService.GetByCategory(categoryId);
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetById(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        [Role("Admin", "Employee")]
        public IActionResult Create(SaveProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = _productService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, created);
        }

        [HttpPut("{id:int}")]
        [Role("Admin", "Employee")]
        public IActionResult Update(int id, SaveProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = _productService.Update(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Role("Admin", "Employee")]
        public IActionResult Delete(int id)
        {
            var deleted = _productService.Delete(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}