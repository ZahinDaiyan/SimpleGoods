using Microsoft.AspNetCore.Mvc;
using SimpleGoodsAPI.Attributes;
using SimpleGoodsBLL.DTOs.Categories;
using SimpleGoodsBLL.Repository;

namespace SimpleGoodsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _categoryService.GetAll();
            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var category = _categoryService.GetById(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost]
        [Role("Admin", "Employee")]
        public IActionResult Create([FromBody] SaveCategoryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = _categoryService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.CategoryId }, created);
        }

        [HttpPut("{id:int}")]
        [Role("Admin", "Employee")]
        public IActionResult Update(int id, [FromBody] SaveCategoryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = _categoryService.Update(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Role("Admin", "Employee")]
        public IActionResult Delete(int id)
        {
            var deleted = _categoryService.Delete(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}