using elEkhwaAPI.Data;
using elEkhwaAPI.DTOs;
using elEkhwaAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elEkhwaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // جلب كل الفئات مع عدد منتجات كل فئة
        [HttpGet]
        public async Task<ActionResult<List<CategoryResponseDto>>> GetAll()
        {
            var categories = await _context.Categories
                .Include(c => c.products)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ProductsCount = c.products.Count
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/Categories/5
        // جلب فئة واحدة بالـ ID
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryResponseDto>> GetById(int id)
        {
            var category = await _context.Categories
                .Include(c => c.products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new { message = "الفئة غير موجودة" });

            return Ok(new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ProductsCount = category.products.Count
            });
        }

        // ===== Admin Only Endpoints (للأدمن بس) =====

        // POST: api/Categories
        // إضافة فئة جديدة
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CategoryResponseDto>> Create(CategoryRequestDto dto)
        {
            // التحقق إن الاسم مش موجود بالفعل
            var exists = await _context.Categories
                .AnyAsync(c => c.Name == dto.Name);

            if (exists)
                return BadRequest(new { message = "اسم الفئة موجود بالفعل" });

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description!
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ProductsCount = 0
            });
        }

        // PUT: api/Categories/5
        // تعديل فئة موجودة
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CategoryResponseDto>> Update(int id, CategoryRequestDto dto)
        {
            var category = await _context.Categories
                .Include(c => c.products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new { message = "الفئة غير موجودة" });

            // التحقق إن الاسم الجديد مش بيتعارض مع فئة تانية
            var nameExists = await _context.Categories
                .AnyAsync(c => c.Name == dto.Name && c.Id != id);

            if (nameExists)
                return BadRequest(new { message = "اسم الفئة موجود بالفعل" });

            category.Name = dto.Name;
            category.Description = dto.Description!;

            await _context.SaveChangesAsync();

            return Ok(new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ProductsCount = category.products.Count
            });
        }

        // DELETE: api/Categories/5
        // حذف فئة
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .Include(c => c.products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new { message = "الفئة غير موجودة" });

            // منع حذف الفئة لو فيها منتجات
            if (category.products.Any())
                return BadRequest(new { message = $"لا يمكن حذف الفئة لأنها تحتوي على {category.products.Count} منتج. احذف المنتجات أولاً أو انقلها لفئة أخرى." });

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
