using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Glory77.Controllers.Api
{
    /// <summary>
    /// API لصفحة باقات واي - يستخدم بيانات BaqatWifi حسب الصفحة (لا يستخدم WifiPackage).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BaqatWifiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BaqatWifiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/BaqatWifi/List
        [HttpGet("List")]
        public async Task<IActionResult> List(
            string id = null,
            string package = null,
            string code = null,
            decimal? priceMin = null,
            decimal? priceMax = null,
            string internet = null,
            string sms = null,
            string calls = null,
            int? quantityMin = null,
            int? quantityMax = null,
            decimal? unitPriceMin = null,
            decimal? unitPriceMax = null,
            int page = 1,
            int pageSize = 30)
        {
            try
            {
                var query = _context.BaqatWifi.AsQueryable();

                if (!string.IsNullOrWhiteSpace(id) && int.TryParse(id, out int packageId))
                    query = query.Where(p => p.Id == packageId);

                if (!string.IsNullOrWhiteSpace(package))
                    query = query.Where(p => p.PackageName.Contains(package));

                if (!string.IsNullOrWhiteSpace(code))
                    query = query.Where(p => p.UnifiedCode != null && p.UnifiedCode.Contains(code));

                if (priceMin.HasValue)
                    query = query.Where(p => p.Price >= priceMin.Value);

                if (priceMax.HasValue)
                    query = query.Where(p => p.Price <= priceMax.Value);

                if (!string.IsNullOrWhiteSpace(internet))
                    query = query.Where(p => p.Internet != null && p.Internet.Contains(internet));

                if (!string.IsNullOrWhiteSpace(sms))
                    query = query.Where(p => p.Sms != null && p.Sms.Contains(sms));

                if (!string.IsNullOrWhiteSpace(calls))
                    query = query.Where(p => p.Calls != null && p.Calls.Contains(calls));

                if (quantityMin.HasValue)
                    query = query.Where(p => p.Quantity >= quantityMin.Value);

                if (quantityMax.HasValue)
                    query = query.Where(p => p.Quantity <= quantityMax.Value);

                if (unitPriceMin.HasValue)
                    query = query.Where(p => p.UnitPrice >= unitPriceMin.Value);

                if (unitPriceMax.HasValue)
                    query = query.Where(p => p.UnitPrice <= unitPriceMax.Value);

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(p => p.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new
                    {
                        id = p.Id,
                        packageName = p.PackageName,
                        price = p.Price,
                        unifiedCode = p.UnifiedCode,
                        internet = p.Internet,
                        sms = p.Sms,
                        calls = p.Calls,
                        quantity = p.Quantity,
                        unitPrice = p.UnitPrice,
                        createdAt = p.CreatedAt,
                        updatedAt = p.UpdatedAt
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

        // GET: api/BaqatWifi/Get/{id}
        [HttpGet("Get/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var item = await _context.BaqatWifi.FindAsync(id);
                if (item == null)
                    return NotFound(new { success = false, message = "الباقة غير موجودة" });

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        id = item.Id,
                        packageName = item.PackageName,
                        price = item.Price,
                        unifiedCode = item.UnifiedCode,
                        callCode = item.CallCode,
                        quantity = item.Quantity,
                        unitPrice = item.UnitPrice,
                        sms = item.Sms,
                        calls = item.Calls,
                        internet = item.Internet,
                        createdAt = item.CreatedAt,
                        updatedAt = item.UpdatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في تحميل البيانات: " + ex.Message });
            }
        }

        // POST: api/BaqatWifi/Create
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] BaqatWifiDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new { success = false, message = "البيانات غير صحيحة" });

                if (string.IsNullOrWhiteSpace(dto.PackageName))
                    return BadRequest(new { success = false, message = "اسم الباقة مطلوب" });

                if (dto.Price <= 0)
                    return BadRequest(new { success = false, message = "السعر يجب أن يكون أكبر من الصفر" });

                if (string.IsNullOrWhiteSpace(dto.CallCode))
                    return BadRequest(new { success = false, message = "كود الاتصال مطلوب" });

                if (dto.Quantity <= 0)
                    return BadRequest(new { success = false, message = "الكمية يجب أن تكون أكبر من الصفر" });

                if (dto.UnitPrice <= 0)
                    return BadRequest(new { success = false, message = "سعر الوحدة يجب أن يكون أكبر من الصفر" });

                var item = new BaqatWifi
                {
                    PackageName = dto.PackageName.Trim(),
                    Price = dto.Price,
                    UnifiedCode = dto.UnifiedCode?.Trim(),
                    CallCode = dto.CallCode.Trim(),
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    Sms = dto.Sms?.Trim(),
                    Calls = dto.Calls?.Trim(),
                    Internet = dto.Internet?.Trim(),
                    CreatedAt = DateTime.UtcNow
                };

                _context.BaqatWifi.Add(item);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "تم إضافة الباقة بنجاح", id = item.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في إضافة الباقة: " + ex.Message });
            }
        }

        // POST: api/BaqatWifi/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] BaqatWifiDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                    return BadRequest(new { success = false, message = "البيانات غير صحيحة" });

                var item = await _context.BaqatWifi.FindAsync(dto.Id);
                if (item == null)
                    return NotFound(new { success = false, message = "الباقة غير موجودة" });

                if (string.IsNullOrWhiteSpace(dto.PackageName))
                    return BadRequest(new { success = false, message = "اسم الباقة مطلوب" });

                if (dto.Price <= 0)
                    return BadRequest(new { success = false, message = "السعر يجب أن يكون أكبر من الصفر" });

                if (string.IsNullOrWhiteSpace(dto.CallCode))
                    return BadRequest(new { success = false, message = "كود الاتصال مطلوب" });

                if (dto.Quantity <= 0)
                    return BadRequest(new { success = false, message = "الكمية يجب أن تكون أكبر من الصفر" });

                if (dto.UnitPrice <= 0)
                    return BadRequest(new { success = false, message = "سعر الوحدة يجب أن يكون أكبر من الصفر" });

                item.PackageName = dto.PackageName.Trim();
                item.Price = dto.Price;
                item.UnifiedCode = dto.UnifiedCode?.Trim();
                item.CallCode = dto.CallCode.Trim();
                item.Quantity = dto.Quantity;
                item.UnitPrice = dto.UnitPrice;
                item.Sms = dto.Sms?.Trim();
                item.Calls = dto.Calls?.Trim();
                item.Internet = dto.Internet?.Trim();
                item.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "تم تحديث الباقة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في تحديث الباقة: " + ex.Message });
            }
        }

        // POST: api/BaqatWifi/Delete
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            try
            {
                var item = await _context.BaqatWifi.FindAsync(id);
                if (item == null)
                    return NotFound(new { success = false, message = "الباقة غير موجودة" });

                _context.BaqatWifi.Remove(item);
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "تم حذف الباقة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في حذف الباقة: " + ex.Message });
            }
        }
    }

    /// <summary>
    /// DTO حسب بيانات صفحة باقات واي.
    /// </summary>
    public class BaqatWifiDto
    {
        public int Id { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? UnifiedCode { get; set; }
        public string CallCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Sms { get; set; }
        public string? Calls { get; set; }
        public string? Internet { get; set; }
    }
}
