using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Glory77.Models;  // Changed from Inspinia.Models to Glory77.Models
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;

namespace Glory77.Controllers  // Changed from Inspinia.Controllers to Glory77.Controllers
{
    [Authorize]
    public class SuppliesDiscountsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SuppliesDiscountsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SuppliesDiscounts
        public IActionResult Index()
        {
            var items = _context.SuppliesDiscounts
                .AsNoTracking()
                .OrderByDescending(x => x.UpdateDate)
                .ThenByDescending(x => x.Id)
                .ToList();
            var viewModel = new SuppliesDiscountsIndexVm { SuppliesDiscounts = items };
            return View(viewModel);
        }

        // GET: /SuppliesDiscounts/List
        [HttpGet]
        public IActionResult List(
            string? id, string? name, string? type, string? status,
            decimal? percMin, decimal? percMax,
            decimal? fixedMin, decimal? fixedMax,
            int page = 1, int pageSize = 30)
        {
            var q = _context.SuppliesDiscounts.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(id) && int.TryParse(id, out var idNum))
                q = q.Where(d => d.Id == idNum);
            if (!string.IsNullOrWhiteSpace(name))
                q = q.Where(d => d.Name != null && d.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(status) && int.TryParse(status, out var st))
                q = q.Where(d => d.Status == st);
            if (percMin.HasValue) q = q.Where(d => d.DiscountPercentage >= percMin.Value);
            if (percMax.HasValue) q = q.Where(d => d.DiscountPercentage <= percMax.Value);
            if (fixedMin.HasValue) q = q.Where(d => d.FixedDiscount >= fixedMin.Value);
            if (fixedMax.HasValue) q = q.Where(d => d.FixedDiscount <= fixedMax.Value);

            var totalCount = q.Count();
            var items = q.OrderByDescending(d => d.Id)
                         .Skip(Math.Max(0, (page - 1) * pageSize))
                         .Take(pageSize)
                         .Select(d => new {
                             id = d.Id,
                             name = d.Name,
                             description = d.Description,
                             discountPercentage = d.DiscountPercentage,
                             fixedDiscount = d.FixedDiscount,
                             status = d.Status,
                             notes = d.Notes,
                             createDate = d.CreateDate,
                             updateDate = d.UpdateDate
                         })
                         .ToList();
            return Json(new { items, totalCount });
        }

        // POST: /SuppliesDiscounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] SuppliesDiscount dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { message = "بيانات غير صالحة" });
            var item = new SuppliesDiscount
            {
                Name = dto.Name,
                Description = dto.Description,
                DiscountPercentage = dto.DiscountPercentage,
                FixedDiscount = dto.FixedDiscount,
                Status = dto.Status == 0 ? 0 : 1,
                Notes = dto.Notes,
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow
            };
            _context.SuppliesDiscounts.Add(item);
            _context.SaveChanges();
            return Json(new { id = item.Id });
        }

        // POST: /SuppliesDiscounts/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] SuppliesDiscount dto)
        {
            if (dto == null || dto.Id <= 0)
                return BadRequest(new { message = "معرف غير صالح" });
            var item = _context.SuppliesDiscounts.FirstOrDefault(d => d.Id == dto.Id);
            if (item == null) return NotFound(new { message = "السجل غير موجود" });
            item.Name = dto.Name;
            item.Description = dto.Description;
            item.DiscountPercentage = dto.DiscountPercentage;
            item.FixedDiscount = dto.FixedDiscount;
            item.Status = dto.Status == 0 ? 0 : 1;
            item.Notes = dto.Notes;
            item.UpdateDate = DateTime.UtcNow;
            _context.SaveChanges();
            return Json(new { success = true });
        }

        // POST: /SuppliesDiscounts/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromForm] int id)
        {
            var item = _context.SuppliesDiscounts.FirstOrDefault(d => d.Id == id);
            if (item == null) return NotFound(new { message = "السجل غير موجود" });
            _context.SuppliesDiscounts.Remove(item);
            _context.SaveChanges();
            return Json(new { success = true });
        }
    }
}
