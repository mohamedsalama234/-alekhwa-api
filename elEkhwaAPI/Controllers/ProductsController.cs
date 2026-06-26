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
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // جلب كل المنتجات (المتاحة بس للموقع العام)
        [HttpGet]
        public async Task<ActionResult<List<ProductResponseDto>>> GetAll(
            [FromQuery] int? categoryId,
            [FromQuery] bool? isAvailable)
        {
            // بنبني الـ Query بشكل ديناميكي حسب الـ Filters
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            // لو في فلتر على الفئة
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            // لو في فلتر على التوفر (الموقع العام يشوف المتاح بس)
            if (isAvailable.HasValue)
                query = query.Where(p => p.IsAvailable == isAvailable.Value);

            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    IsAvailable = p.IsAvailable,
                    CreatedAt = p.CreatedAt,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category!.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound(new { message = "المنتج غير موجود" });

            return Ok(new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                IsAvailable = product.IsAvailable,
                CreatedAt = product.CreatedAt,
                CategoryId = product.CategoryId,
                CategoryName = product.Category!.Name
            });
        }

        // ===== Admin Only Endpoints =====

        // POST: api/Products
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductResponseDto>> Create(ProductRequestDto dto)
        {
            // التحقق إن الفئة موجودة
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExists)
                return BadRequest(new { message = "الفئة المحددة غير موجودة" });

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                Price = dto.Price,
                IsAvailable = dto.IsAvailable,
                CategoryId = dto.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // جلب الـ Category Name عشان نرجعها في الـ Response
            await _context.Entry(product).Reference(p => p.Category).LoadAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                IsAvailable = product.IsAvailable,
                CreatedAt = product.CreatedAt,
                CategoryId = product.CategoryId,
                CategoryName = product.Category!.Name
            });
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductResponseDto>> Update(int id, ProductRequestDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound(new { message = "المنتج غير موجود" });

            // التحقق إن الفئة الجديدة موجودة
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExists)
                return BadRequest(new { message = "الفئة المحددة غير موجودة" });

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.ImageUrl = dto.ImageUrl;
            product.Price = dto.Price;
            product.IsAvailable = dto.IsAvailable;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();

            // لو الفئة اتغيرت، نجيب بياناتها الجديدة
            if (product.Category?.Id != dto.CategoryId)
                await _context.Entry(product).Reference(p => p.Category).LoadAsync();

            return Ok(new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                IsAvailable = product.IsAvailable,
                CreatedAt = product.CreatedAt,
                CategoryId = product.CategoryId,
                CategoryName = product.Category!.Name
            });
        }

        // PATCH: api/Products/5/toggle-availability
        // تغيير حالة التوفر بس (إخفاء/إظهار منتج) من غير ما تعدل كل البيانات
        [HttpPatch("{id}/toggle-availability")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "المنتج غير موجود" });

            product.IsAvailable = !product.IsAvailable;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = product.IsAvailable ? "تم إظهار المنتج" : "تم إخفاء المنتج",
                isAvailable = product.IsAvailable
            });
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "المنتج غير موجود" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
