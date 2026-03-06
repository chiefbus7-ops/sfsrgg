using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        
        public ServicesController(ApplicationDbContext db) => _db = db;

        /// <summary>قائمة الخدمات للجدول</summary>
        [HttpGet("List")]
        public async Task<ApiResponse<object>> List(
            string search = null,
            int page = 1,
            int pageSize = 50)
        {
            try
            {
                var query = _db.Services.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim();
                    query = query.Where(s => s.Name.Contains(term));
                }

                var totalCount = await query.CountAsync();
                var items = await query
                    .OrderByDescending(s => s.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new
                    {
                        id = s.Id,
                        name = s.Name,
                        isActive = s.IsActive,
                        createdAt = s.CreatedAt
                    })
                    .ToListAsync();

                return new ApiResponse<object>
                {
                    success = true,
                    data = new
                    {
                        items,
                        totalCount,
                        page,
                        pageSize,
                        totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                    },
                    message = $"total={totalCount}"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { success = false, message = "خطأ في تحميل الخدمات: " + ex.Message };
            }
        }

        /// <summary>جلب خدمة واحدة للتعديل</summary>
        [HttpGet("Get/{id}")]
        public async Task<ApiResponse<object>> Get(long id)
        {
            try
            {
                var service = await _db.Services.AsNoTracking()
                    .Where(s => s.Id == id)
                    .Select(s => new
                    {
                        id = s.Id,
                        name = s.Name,
                        isActive = s.IsActive
                    })
                    .FirstOrDefaultAsync();

                if (service == null)
                    return new ApiResponse<object> { success = false, message = "الخدمة غير موجودة" };

                return new ApiResponse<object> { success = true, data = service };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { success = false, message = "خطأ في تحميل الخدمة: " + ex.Message };
            }
        }

        /// <summary>إضافة خدمة جديدة</summary>
        [HttpPost("Create")]
        public async Task<ApiResponse<object>> Create([FromBody] ServiceCreateDto dto)
        {
            try
            {
                var err = ValidateCreateDto(dto);
                if (err != null)
                    return new ApiResponse<object> { success = false, message = err };

                var entity = new Service
                {
                    Name = dto.Name.Trim(),
                    IsActive = dto.IsActive,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                _db.Services.Add(entity);
                await _db.SaveChangesAsync();

                return new ApiResponse<object> { success = true, data = new { id = entity.Id }, message = "تم إضافة الخدمة بنجاح" };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { success = false, message = "خطأ أثناء الحفظ: " + ex.Message };
            }
        }

        /// <summary>تحديث خدمة</summary>
        [HttpPut("Update/{id}")]
        public async Task<ApiResponse<object>> Update(long id, [FromBody] ServiceUpdateDto dto)
        {
            try
            {
                var entity = await _db.Services.FindAsync(id);
                if (entity == null)
                    return new ApiResponse<object> { success = false, message = "الخدمة غير موجودة" };

                var err = ValidateUpdateDto(dto);
                if (err != null)
                    return new ApiResponse<object> { success = false, message = err };

                entity.Name = dto.Name?.Trim() ?? entity.Name;
                entity.IsActive = dto.IsActive;
                entity.UpdatedAt = DateTimeOffset.UtcNow;

                await _db.SaveChangesAsync();

                return new ApiResponse<object> { success = true, message = "تم تحديث الخدمة بنجاح" };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { success = false, message = "خطأ أثناء التحديث: " + ex.Message };
            }
        }

        /// <summary>حذف خدمة</summary>
        [HttpDelete("Delete/{id}")]
        public async Task<ApiResponse<object>> Delete(long id)
        {
            try
            {
                var entity = await _db.Services.FindAsync(id);
                if (entity == null)
                    return new ApiResponse<object> { success = false, message = "الخدمة غير موجودة" };

                _db.Services.Remove(entity);
                await _db.SaveChangesAsync();

                return new ApiResponse<object> { success = true, message = "تم حذف الخدمة بنجاح" };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { success = false, message = "خطأ أثناء الحذف: " + ex.Message };
            }
        }

        /// <summary>تفعيل/تعطيل خدمة</summary>
        [HttpPost("ToggleStatus/{id}")]
        public async Task<ApiResponse<object>> ToggleStatus(long id)
        {
            try
            {
                var entity = await _db.Services.FindAsync(id);
                if (entity == null)
                    return new ApiResponse<object> { success = false, message = "الخدمة غير موجودة" };

                entity.IsActive = !entity.IsActive;
                entity.UpdatedAt = DateTimeOffset.UtcNow;

                await _db.SaveChangesAsync();

                return new ApiResponse<object> 
                { 
                    success = true, 
                    data = new { isActive = entity.IsActive },
                    message = entity.IsActive ? "تم تفعيل الخدمة" : "تم تعطيل الخدمة" 
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { success = false, message = "خطأ أثناء تغيير الحالة: " + ex.Message };
            }
        }

        // Validation methods
        private string ValidateCreateDto(ServiceCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return "اسم الخدمة مطلوب";

            if (dto.Name.Length > 250)
                return "اسم الخدمة طويل جداً (أقصى طول 250 حرف)";

            return null;
        }

        private string ValidateUpdateDto(ServiceUpdateDto dto)
        {
            if (dto.Name != null && string.IsNullOrWhiteSpace(dto.Name))
                return "اسم الخدمة لا يمكن أن يكون فارغاً";

            if (dto.Name != null && dto.Name.Length > 250)
                return "اسم الخدمة طويل جداً (أقصى طول 250 حرف)";

            return null;
        }
    }

    // DTOs
    public class ServiceCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public class ServiceUpdateDto
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool success { get; set; }
        public T data { get; set; }
        public string message { get; set; } = string.Empty;
    }
}