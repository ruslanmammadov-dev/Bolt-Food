using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bolt_Food.Models;
using Bolt_Food.DTOs;

namespace Bolt_Food.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoodsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FoodsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FoodItemDto>>> GetFoods(
            [FromQuery] int? categoryId)
        {
            var query = _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.IsAvailable)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(f => f.CategoryId == categoryId.Value);

            var foods = await query
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new FoodItemDto
                {
                    Id = f.Id,
                    Name = f.Name,
                    Description = f.Description,
                    Price = f.Price,
                    ImageUrl = f.ImageUrl,
                    CategoryId = f.CategoryId,
                    CategoryName = f.Category != null ? f.Category.Name : null,
                    CategoryIcon = f.Category != null ? f.Category.Icon : null,
                    IsAvailable = f.IsAvailable,
                    CreatedAt = f.CreatedAt
                })
                .ToListAsync();

            return Ok(foods);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FoodItemDto>> GetFood(int id)
        {
            var f = await _context.FoodItems
                .Include(f => f.Category)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (f == null) return NotFound();

            return Ok(new FoodItemDto
            {
                Id = f.Id,
                Name = f.Name,
                Description = f.Description,
                Price = f.Price,
                ImageUrl = f.ImageUrl,
                CategoryId = f.CategoryId,
                CategoryName = f.Category?.Name,
                CategoryIcon = f.Category?.Icon,
                IsAvailable = f.IsAvailable,
                CreatedAt = f.CreatedAt
            });
        }

        [HttpPost]
        public async Task<ActionResult<FoodItemDto>> PostFood(CreateFoodItemDto dto)
        {
            var food = new FoodItem
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                IsAvailable = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.FoodItems.Add(food);
            await _context.SaveChangesAsync();

            await _context.Entry(food).Reference(f => f.Category).LoadAsync();

            return CreatedAtAction(nameof(GetFood), new { id = food.Id }, new FoodItemDto
            {
                Id = food.Id,
                Name = food.Name,
                Description = food.Description,
                Price = food.Price,
                ImageUrl = food.ImageUrl,
                CategoryId = food.CategoryId,
                CategoryName = food.Category?.Name,
                CategoryIcon = food.Category?.Icon,
                IsAvailable = food.IsAvailable,
                CreatedAt = food.CreatedAt
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var food = await _context.FoodItems.FindAsync(id);
            if (food == null) return NotFound();

            _context.FoodItems.Remove(food);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
