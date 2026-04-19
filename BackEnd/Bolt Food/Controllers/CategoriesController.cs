using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bolt_Food.Models;
using Bolt_Food.DTOs;

namespace Bolt_Food.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ImageUrl = c.ImageUrl,
                    Icon = c.Icon
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            var c = await _context.Categories.FindAsync(id);
            if (c == null) return NotFound();

            return Ok(new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = c.ImageUrl,
                Icon = c.Icon
            });
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> PostCategory(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                ImageUrl = dto.ImageUrl,
                Icon = dto.Icon
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl,
                Icon = category.Icon
            };

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, CreateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            category.Name = dto.Name;
            category.ImageUrl = dto.ImageUrl;
            category.Icon = dto.Icon;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
