using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Inspinia.Controllers.Admin
{
    [Authorize]
    [Route("admin/warehouses")]
    public class WarehousesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WarehousesController> _logger;

        public WarehousesController(ApplicationDbContext context, ILogger<WarehousesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["Title"] = "المخازن";
            return View();
        }

        [HttpGet("List")]
        [AllowAnonymous]
        public IActionResult List(
            int draw = 1,
            int start = 0,
            int length = 10,
            string? searchValue = null
        )
        {
            try
            {
                var dtSearch = Request.Query["search[value]"].ToString();
                var search = !string.IsNullOrWhiteSpace(dtSearch) ? dtSearch : (searchValue ?? "");
                search = search.Trim();

                var q = _context.Warehouses.AsNoTracking();
                var recordsTotal = q.Count();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var s = search.ToLowerInvariant();
                    q = q.Where(x =>
                        (x.Name != null && x.Name.ToLower().Contains(s)) ||
                        (x.AccountName != null && x.AccountName.ToLower().Contains(s)) ||
                        (x.AccountNumber != null && x.AccountNumber.ToLower().Contains(s))
                    );
                }

                var recordsFiltered = q.Count();

                var page = q.OrderByDescending(x => x.CreatedAt)
                    .Skip(start)
                    .Take(length)
                    .Select(t => new
                    {
                        id = t.Id,
                        name = t.Name,
                        accountName = t.AccountName ?? "",
                        accountNumber = t.AccountNumber ?? "",
                        isMainDirect = t.IsMainDirect ? 1 : 0,
                        accountSource = t.AccountSource ?? "",
                        createdAt = t.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                    })
                    .ToList();

                return Json(new
                {
                    draw = draw == 0 ? int.TryParse(Request.Query["draw"], out var d) ? d : 1 : draw,
                    recordsTotal,
                    recordsFiltered,
                    data = page
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Warehouses/List server-side failed");
                return Json(new { draw = 1, recordsTotal = 0, recordsFiltered = 0, data = new object[0], error = "server_error" });
            }
        }

        [HttpPost("Create")]
        public IActionResult Create([FromBody] WarehouseDto dto)
        {
            try
            {
                if (dto == null)
                    return Json(new { success = false, message = "البيانات غير صحيحة" });

                var entity = new Warehouse
                {
                    Name = dto.Name?.Trim() ?? "",
                    AccountName = dto.AccountName?.Trim(),
                    AccountNumber = dto.AccountNumber?.Trim(),
                    IsMainDirect = dto.IsMainDirect == 1,
                    AccountSource = dto.AccountSource?.Trim(),
                    CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified)
                };

                _context.Warehouses.Add(entity);
                _context.SaveChanges();

                return Json(new { success = true, message = "تم حفظ المخزن بنجاح!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating warehouse");
                var message = $"حدث خطأ أثناء الحفظ: {ex.Message}";
                if (ex.InnerException != null)
                    message += $" - {ex.InnerException.Message}";
                return Json(new { success = false, message });
            }
        }

        [HttpPost("Update")]
        public IActionResult Update([FromBody] WarehouseUpdateDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                    return Json(new { success = false, message = "المعرف غير صحيح" });

                var entity = _context.Warehouses.FirstOrDefault(t => t.Id == dto.Id);
                if (entity == null)
                    return Json(new { success = false, message = "السجل غير موجود" });

                entity.Name = dto.Name?.Trim() ?? "";
                entity.AccountName = dto.AccountName?.Trim();
                entity.AccountNumber = dto.AccountNumber?.Trim();
                entity.IsMainDirect = dto.IsMainDirect == 1;
                entity.AccountSource = dto.AccountSource?.Trim();

                _context.Warehouses.Update(entity);
                _context.SaveChanges();

                return Json(new { success = true, message = "تم تعديل المخزن بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating warehouse");
                var message = $"حدث خطأ أثناء التعديل: {ex.Message}";
                if (ex.InnerException != null)
                    message += $" - {ex.InnerException.Message}";
                return Json(new { success = false, message });
            }
        }

        [HttpPost("Delete")]
        public IActionResult Delete(int id)
        {
            try
            {
                var entity = _context.Warehouses.Find(id);
                if (entity == null)
                {
                    return Json(new { success = false, message = "السجل غير موجود" });
                }

                _context.Warehouses.Remove(entity);
                _context.SaveChanges();

                return Json(new { success = true, message = "تم حذف المخزن بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting warehouse");
                return Json(new { success = false, message = "حدث خطأ أثناء الحذف" });
            }
        }

        [HttpGet("Get")]
        public IActionResult Get(int id)
        {
            try
            {
                var entity = _context.Warehouses.FirstOrDefault(t => t.Id == id);
                if (entity == null)
                {
                    return Json(new { success = false, message = "السجل غير موجود" });
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        id = entity.Id,
                        name = entity.Name,
                        accountName = entity.AccountName,
                        accountNumber = entity.AccountNumber,
                        isMainDirect = entity.IsMainDirect ? 1 : 0,
                        accountSource = entity.AccountSource,
                        createdAt = entity.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting warehouse");
                return Json(new { success = false, message = "حدث خطأ أثناء جلب البيانات" });
            }
        }

        public class WarehouseDto
        {
            public string? Name { get; set; }
            public string? AccountName { get; set; }
            public string? AccountNumber { get; set; }
            public int IsMainDirect { get; set; } // 1 or 0
            public string? AccountSource { get; set; }
        }

        public class WarehouseUpdateDto
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public string? AccountName { get; set; }
            public string? AccountNumber { get; set; }
            public int IsMainDirect { get; set; } // 1 or 0
            public string? AccountSource { get; set; }
        }
    }
}
