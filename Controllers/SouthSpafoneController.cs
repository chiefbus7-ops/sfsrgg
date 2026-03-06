using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using Npgsql.EntityFrameworkCore.PostgreSQL;

namespace Inspinia.Controllers
{
    [Authorize]
    public class SouthSpafoneController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SouthSpafoneController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var query = _context.PricingRatiosByAmount.AsNoTracking();

            query = query.Where(r =>
                (r.ServiceName != null && EF.Functions.ILike(r.ServiceName, "%سبافون%")) ||
                (r.Network != null && EF.Functions.ILike(r.Network, "%south%")) ||
                (r.Network != null && EF.Functions.ILike(r.Network, "%الجنوب%")) ||
                (r.GroupName != null && EF.Functions.ILike(r.GroupName, "%سبافون%")));

            var data = await query
                .OrderBy(r => r.MinAmount)
                .ToListAsync();

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetPricing(int? id, string? category, decimal? price)
        {
            var query = _context.PricingRatiosByAmount
                .AsNoTracking()
                .Where(r =>
                    (r.ServiceName != null && EF.Functions.ILike(r.ServiceName, "%سبافون%")) ||
                    (r.Network != null && EF.Functions.ILike(r.Network, "%south%")) ||
                    (r.Network != null && EF.Functions.ILike(r.Network, "%الجنوب%")) ||
                    (r.GroupName != null && EF.Functions.ILike(r.GroupName, "%سبافون%")));

            if (id.HasValue)
            {
                query = query.Where(r => r.Id == id.Value);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var keyword = category.Trim();
                var pattern = $"%{keyword}%";
                query = query.Where(r =>
                    (r.GroupName != null && EF.Functions.ILike(r.GroupName, pattern)) ||
                    (r.ServiceName != null && EF.Functions.ILike(r.ServiceName, pattern)));
            }

            if (price.HasValue)
            {
                query = query.Where(r => r.Safafon == price.Value);
            }

            var data = await query
                .OrderBy(r => r.MinAmount)
                .ToListAsync();

            return Json(new { success = true, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] string packageName, [FromForm] decimal price)
        {
            if (string.IsNullOrWhiteSpace(packageName))
            {
                return Json(new { success = false, message = "اسم الفئة مطلوب" });
            }
            if (price <= 0)
            {
                return Json(new { success = false, message = "السعر غير صالح" });
            }

            var entity = new PricingRatioByAmount
            {
                GroupName = packageName.Trim(),
                ServiceName = packageName.Trim(),
                Network = "south",
                MinAmount = 0,
                MaxAmount = 0,
                Safafon = price
            };

            _context.PricingRatiosByAmount.Add(entity);
            await _context.SaveChangesAsync();

            return Json(new { success = true, data = entity });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromForm] int id, [FromForm] string packageName, [FromForm] decimal price)
        {
            var entity = await _context.PricingRatiosByAmount.FirstOrDefaultAsync(r => r.Id == id);
            if (entity == null)
            {
                return Json(new { success = false, message = "العنصر غير موجود" });
            }
            if (!string.IsNullOrWhiteSpace(packageName))
            {
                entity.GroupName = packageName.Trim();
                entity.ServiceName = packageName.Trim();
            }
            if (price > 0)
            {
                entity.Safafon = price;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, data = entity });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromForm] int id)
        {
            var entity = await _context.PricingRatiosByAmount.FirstOrDefaultAsync(r => r.Id == id);
            if (entity == null)
            {
                return Json(new { success = false, message = "العنصر غير موجود" });
            }

            _context.PricingRatiosByAmount.Remove(entity);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
