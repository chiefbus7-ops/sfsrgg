using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System.Text.Json;
using System.Linq;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class YouCategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public YouCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/YouCategories/List
        [HttpGet("List")]
        public async Task<IActionResult> List(
            string category = null,
            decimal? priceMin = null,
            decimal? priceMax = null,
            string id = null,
            int page = 1,
            int pageSize = 30)
        {
            try
            {
                var query = _context.YouCategories.AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(category))
                {
                    query = query.Where(c => c.Category.Contains(category));
                }

                if (priceMin.HasValue)
                {
                    query = query.Where(c => c.Price >= priceMin.Value);
                }

                if (priceMax.HasValue)
                {
                    query = query.Where(c => c.Price <= priceMax.Value);
                }

                if (!string.IsNullOrWhiteSpace(id))
                {
                    if (int.TryParse(id, out int categoryId))
                    {
                        query = query.Where(c => c.Id == categoryId);
                    }
                }

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply pagination
                var items = await query
                    .OrderByDescending(c => c.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new
                    {
                        id = c.Id,
                        category = c.Category,
                        price = c.Price,
                        bindingAmount = c.BindingAmount,
                        providerBindingNumber = c.ProviderBindingNumber,
                        robotFlag = c.RobotFlag,
                        quantity = c.Quantity,
                        unitPrice = c.UnitPrice,
                        excludedProviders = c.ExcludedProviders,
                        createdAt = c.CreatedAt,
                        updatedAt = c.UpdatedAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = items,
                    totalCount = totalCount,
                    page = page,
                    pageSize = pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في تحميل البيانات: " + ex.Message });
            }
        }

        // GET: api/YouCategories/Get/{id}
        [HttpGet("Get/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var category = await _context.YouCategories.FindAsync(id);

                if (category == null)
                {
                    return NotFound(new { success = false, message = "الفئة غير موجودة" });
                }

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        id = category.Id,
                        category = category.Category,
                        price = category.Price,
                        bindingAmount = category.BindingAmount,
                        providerBindingNumber = category.ProviderBindingNumber,
                        robotFlag = category.RobotFlag,
                        quantity = category.Quantity,
                        unitPrice = category.UnitPrice,
                        excludedProviders = category.ExcludedProviders,
                        createdAt = category.CreatedAt,
                        updatedAt = category.UpdatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في تحميل البيانات: " + ex.Message });
            }
        }

        // POST: api/YouCategories/Create
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] YouCategoryDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new { success = false, message = "البيانات غير صحيحة" });
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(dto.Category))
                {
                    return BadRequest(new { success = false, message = "اسم الفئة مطلوب" });
                }

                if (dto.Price <= 0)
                {
                    return BadRequest(new { success = false, message = "السعر يجب أن يكون أكبر من الصفر" });
                }

                if (dto.RobotFlag != 0 && dto.RobotFlag != 1)
                {
                    return BadRequest(new { success = false, message = "قيمة تحويل الفئة الى روبوت يجب أن تكون 0 أو 1" });
                }

                var category = new YouCategory
                {
                    Category = dto.Category.Trim(),
                    Price = dto.Price,
                    BindingAmount = dto.BindingAmount,
                    ProviderBindingNumber = dto.ProviderBindingNumber?.Trim(),
                    RobotFlag = dto.RobotFlag,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    ExcludedProviders = dto.ExcludedProviders != null && dto.ExcludedProviders.Any()
                        ? JsonSerializer.Serialize(dto.ExcludedProviders)
                        : null,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = User.Identity?.Name
                };

                _context.YouCategories.Add(category);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "تم إضافة الفئة بنجاح", id = category.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في إضافة الفئة: " + ex.Message });
            }
        }

        // POST: api/YouCategories/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] YouCategoryDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                {
                    return BadRequest(new { success = false, message = "البيانات غير صحيحة" });
                }

                var category = await _context.YouCategories.FindAsync(dto.Id);

                if (category == null)
                {
                    return NotFound(new { success = false, message = "الفئة غير موجودة" });
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(dto.Category))
                {
                    return BadRequest(new { success = false, message = "اسم الفئة مطلوب" });
                }

                if (dto.Price <= 0)
                {
                    return BadRequest(new { success = false, message = "السعر يجب أن يكون أكبر من الصفر" });
                }

                if (dto.RobotFlag != 0 && dto.RobotFlag != 1)
                {
                    return BadRequest(new { success = false, message = "قيمة تحويل الفئة الى روبوت يجب أن تكون 0 أو 1" });
                }

                // Update fields
                category.Category = dto.Category.Trim();
                category.Price = dto.Price;
                category.BindingAmount = dto.BindingAmount;
                category.ProviderBindingNumber = dto.ProviderBindingNumber?.Trim();
                category.RobotFlag = dto.RobotFlag;
                category.Quantity = dto.Quantity;
                category.UnitPrice = dto.UnitPrice;
                category.ExcludedProviders = dto.ExcludedProviders != null && dto.ExcludedProviders.Any()
                    ? JsonSerializer.Serialize(dto.ExcludedProviders)
                    : null;
                category.UpdatedAt = DateTime.UtcNow;
                category.UpdatedBy = User.Identity?.Name;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "تم تحديث الفئة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في تحديث الفئة: " + ex.Message });
            }
        }

        // POST: api/YouCategories/Delete
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            try
            {
                var category = await _context.YouCategories.FindAsync(id);

                if (category == null)
                {
                    return NotFound(new { success = false, message = "الفئة غير موجودة" });
                }

                _context.YouCategories.Remove(category);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "تم حذف الفئة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في حذف الفئة: " + ex.Message });
            }
        }

        // POST: api/YouCategories/DeleteMultiple
        [HttpPost("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] int[] ids)
        {
            try
            {
                if (ids == null || ids.Length == 0)
                {
                    return BadRequest(new { success = false, message = "لم يتم تحديد أي فئات للحذف" });
                }

                var categories = await _context.YouCategories
                    .Where(c => ids.Contains(c.Id))
                    .ToListAsync();

                if (categories.Count == 0)
                {
                    return NotFound(new { success = false, message = "لم يتم العثور على الفئات المحددة" });
                }

                _context.YouCategories.RemoveRange(categories);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = $"تم حذف {categories.Count} فئة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في حذف الفئات: " + ex.Message });
            }
        }
    }

    // DTO for YouCategory operations
    public class YouCategoryDto
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal BindingAmount { get; set; }
        public string? ProviderBindingNumber { get; set; }
        public int RobotFlag { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public List<int>? ExcludedProviders { get; set; }
    }
}
