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
    public class WifiPackagesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WifiPackagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/WifiPackages/List
        [HttpGet("List")]
        public async Task<IActionResult> List(
            string id = null,
            string package = null,
            string category = null,
            decimal? priceMin = null,
            decimal? priceMax = null,
            string link = null,
            string code = null,
            int page = 1,
            int pageSize = 30)
        {
            try
            {
                var query = _context.WifiPackages
                    .Include(p => p.Category)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(id))
                {
                    if (int.TryParse(id, out int packageId))
                    {
                        query = query.Where(p => p.Id == packageId);
                    }
                }

                if (!string.IsNullOrWhiteSpace(package))
                {
                    query = query.Where(p => p.PackageName.Contains(package));
                }

                if (!string.IsNullOrWhiteSpace(category))
                {
                    if (int.TryParse(category, out int categoryId))
                    {
                        query = query.Where(p => p.CategoryId == categoryId);
                    }
                }

                if (priceMin.HasValue)
                {
                    query = query.Where(p => p.Price >= priceMin.Value);
                }

                if (priceMax.HasValue)
                {
                    query = query.Where(p => p.Price <= priceMax.Value);
                }

                if (!string.IsNullOrWhiteSpace(link))
                {
                    if (int.TryParse(link, out int connectionId))
                    {
                        query = query.Where(p => p.ConnectionId == connectionId);
                    }
                }

                if (!string.IsNullOrWhiteSpace(code))
                {
                    query = query.Where(p => p.UnifiedCode != null && p.UnifiedCode.Contains(code));
                }

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply pagination
                var items = await query
                    .OrderByDescending(p => p.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new
                    {
                        id = p.Id,
                        packageName = p.PackageName,
                        price = p.Price,
                        categoryId = p.CategoryId,
                        categoryName = p.Category != null ? p.Category.Category : null,
                        connectionId = p.ConnectionId,
                        unifiedCode = p.UnifiedCode,
                        internet = p.Internet,
                        sms = p.Sms,
                        calls = p.Calls,
                        description = p.Description,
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

        // GET: api/WifiPackages/Get/{id}
        [HttpGet("Get/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var package = await _context.WifiPackages
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (package == null)
                {
                    return NotFound(new { success = false, message = "الباقة غير موجودة" });
                }

                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        id = package.Id,
                        packageName = package.PackageName,
                        price = package.Price,
                        categoryId = package.CategoryId,
                        connectionId = package.ConnectionId,
                        unifiedCode = package.UnifiedCode,
                        callCode = package.CallCode,
                        internet = package.Internet,
                        sms = package.Sms,
                        calls = package.Calls,
                        description = package.Description,
                        providerAmount6 = package.ProviderAmount6,
                        providerBinding6 = package.ProviderBinding6,
                        providerBinding7 = package.ProviderBinding7,
                        providerBindingF = package.ProviderBindingF,
                        packageNameF = package.PackageNameF,
                        providerBinding8 = package.ProviderBinding8,
                        mainCategory = package.MainCategory,
                        convertToRobot = package.ConvertToRobot,
                        priceIncrease = package.PriceIncrease,
                        quantity = package.Quantity,
                        unitPrice = package.UnitPrice,
                        excludedProviders = package.ExcludedProviders,
                        createdAt = package.CreatedAt,
                        updatedAt = package.UpdatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في تحميل البيانات: " + ex.Message });
            }
        }

        // POST: api/WifiPackages/Create
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] WifiPackageDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new { success = false, message = "البيانات غير صحيحة" });
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(dto.PackageName))
                {
                    return BadRequest(new { success = false, message = "اسم الباقة مطلوب" });
                }

                if (dto.Price <= 0)
                {
                    return BadRequest(new { success = false, message = "السعر يجب أن يكون أكبر من الصفر" });
                }

                if (string.IsNullOrWhiteSpace(dto.CallCode))
                {
                    return BadRequest(new { success = false, message = "كود الاتصال مطلوب" });
                }

                if (dto.ConvertToRobot != 0 && dto.ConvertToRobot != 1)
                {
                    return BadRequest(new { success = false, message = "قيمة تحويل الباقة الى روبوت يجب أن تكون 0 أو 1" });
                }

                var package = new WifiPackage
                {
                    PackageName = dto.PackageName.Trim(),
                    Price = dto.Price,
                    CategoryId = dto.CategoryId > 0 ? dto.CategoryId : null,
                    ConnectionId = dto.ConnectionId > 0 ? dto.ConnectionId : null,
                    UnifiedCode = dto.UnifiedCode?.Trim(),
                    CallCode = dto.CallCode.Trim(),
                    Internet = dto.Internet?.Trim(),
                    Sms = dto.Sms?.Trim(),
                    Calls = dto.Calls?.Trim(),
                    Description = dto.Description?.Trim(),
                    ProviderAmount6 = dto.ProviderAmount6,
                    ProviderBinding6 = dto.ProviderBinding6?.Trim() ?? string.Empty,
                    ProviderBinding7 = dto.ProviderBinding7?.Trim() ?? string.Empty,
                    ProviderBindingF = dto.ProviderBindingF?.Trim() ?? string.Empty,
                    PackageNameF = dto.PackageNameF?.Trim() ?? string.Empty,
                    ProviderBinding8 = dto.ProviderBinding8?.Trim() ?? string.Empty,
                    MainCategory = dto.MainCategory?.Trim(),
                    ConvertToRobot = dto.ConvertToRobot,
                    PriceIncrease = dto.PriceIncrease,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    ExcludedProviders = dto.ExcludedProviders != null && dto.ExcludedProviders.Any()
                        ? JsonSerializer.Serialize(dto.ExcludedProviders)
                        : null,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = User.Identity?.Name
                };

                _context.WifiPackages.Add(package);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "تم إضافة الباقة بنجاح", id = package.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في إضافة الباقة: " + ex.Message });
            }
        }

        // POST: api/WifiPackages/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] WifiPackageDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                {
                    return BadRequest(new { success = false, message = "البيانات غير صحيحة" });
                }

                var package = await _context.WifiPackages.FindAsync(dto.Id);

                if (package == null)
                {
                    return NotFound(new { success = false, message = "الباقة غير موجودة" });
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(dto.PackageName))
                {
                    return BadRequest(new { success = false, message = "اسم الباقة مطلوب" });
                }

                if (dto.Price <= 0)
                {
                    return BadRequest(new { success = false, message = "السعر يجب أن يكون أكبر من الصفر" });
                }

                if (string.IsNullOrWhiteSpace(dto.CallCode))
                {
                    return BadRequest(new { success = false, message = "كود الاتصال مطلوب" });
                }

                if (dto.ConvertToRobot != 0 && dto.ConvertToRobot != 1)
                {
                    return BadRequest(new { success = false, message = "قيمة تحويل الباقة الى روبوت يجب أن تكون 0 أو 1" });
                }

                // Update fields
                package.PackageName = dto.PackageName.Trim();
                package.Price = dto.Price;
                package.CategoryId = dto.CategoryId > 0 ? dto.CategoryId : null;
                package.ConnectionId = dto.ConnectionId > 0 ? dto.ConnectionId : null;
                package.UnifiedCode = dto.UnifiedCode?.Trim();
                package.CallCode = dto.CallCode.Trim();
                package.Internet = dto.Internet?.Trim();
                package.Sms = dto.Sms?.Trim();
                package.Calls = dto.Calls?.Trim();
                package.Description = dto.Description?.Trim();
                package.ProviderAmount6 = dto.ProviderAmount6;
                package.ProviderBinding6 = dto.ProviderBinding6?.Trim() ?? string.Empty;
                package.ProviderBinding7 = dto.ProviderBinding7?.Trim() ?? string.Empty;
                package.ProviderBindingF = dto.ProviderBindingF?.Trim() ?? string.Empty;
                package.PackageNameF = dto.PackageNameF?.Trim() ?? string.Empty;
                package.ProviderBinding8 = dto.ProviderBinding8?.Trim() ?? string.Empty;
                package.MainCategory = dto.MainCategory?.Trim();
                package.ConvertToRobot = dto.ConvertToRobot;
                package.PriceIncrease = dto.PriceIncrease;
                package.Quantity = dto.Quantity;
                package.UnitPrice = dto.UnitPrice;
                package.ExcludedProviders = dto.ExcludedProviders != null && dto.ExcludedProviders.Any()
                    ? JsonSerializer.Serialize(dto.ExcludedProviders)
                    : null;
                package.UpdatedAt = DateTime.UtcNow;
                package.UpdatedBy = User.Identity?.Name;

                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "تم تحديث الباقة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في تحديث الباقة: " + ex.Message });
            }
        }

        // POST: api/WifiPackages/Delete
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            try
            {
                var package = await _context.WifiPackages.FindAsync(id);

                if (package == null)
                {
                    return NotFound(new { success = false, message = "الباقة غير موجودة" });
                }

                _context.WifiPackages.Remove(package);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "تم حذف الباقة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في حذف الباقة: " + ex.Message });
            }
        }

        // POST: api/WifiPackages/DeleteMultiple
        [HttpPost("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] int[] ids)
        {
            try
            {
                if (ids == null || ids.Length == 0)
                {
                    return BadRequest(new { success = false, message = "لم يتم تحديد أي باقات للحذف" });
                }

                var packages = await _context.WifiPackages
                    .Where(p => ids.Contains(p.Id))
                    .ToListAsync();

                if (packages.Count == 0)
                {
                    return NotFound(new { success = false, message = "لم يتم العثور على الباقات المحددة" });
                }

                _context.WifiPackages.RemoveRange(packages);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = $"تم حذف {packages.Count} باقة بنجاح" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطأ في حذف الباقات: " + ex.Message });
            }
        }
    }

    // DTO for WifiPackage operations
    public class WifiPackageDto
    {
        public int Id { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? CategoryId { get; set; }
        public int? ConnectionId { get; set; }
        public string? UnifiedCode { get; set; }
        public string CallCode { get; set; } = string.Empty;
        public string? Internet { get; set; }
        public string? Sms { get; set; }
        public string? Calls { get; set; }
        public string? Description { get; set; }
        public decimal ProviderAmount6 { get; set; }
        public string? ProviderBinding6 { get; set; }
        public string? ProviderBinding7 { get; set; }
        public string? ProviderBindingF { get; set; }
        public string? PackageNameF { get; set; }
        public string? ProviderBinding8 { get; set; }
        public string? MainCategory { get; set; }
        public int ConvertToRobot { get; set; }
        public int PriceIncrease { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public List<int>? ExcludedProviders { get; set; }
    }
}
