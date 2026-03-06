using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using Npgsql.EntityFrameworkCore.PostgreSQL;

namespace Inspinia.Controllers
{
    [Authorize]
    public class AdenNetController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdenNetController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // For now, just return the view without any specific model data
            // The Aden Net page is primarily client-side rendered
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetPricing(int? id, string? category, decimal? price)
        {
            var query = _context.PricingRatiosByAmount
                .AsNoTracking()
                .Where(r =>
                    (r.ServiceName != null && EF.Functions.ILike(r.ServiceName, "%عدن%")) ||
                    (r.GroupName != null && EF.Functions.ILike(r.GroupName, "%عدن%")) ||
                    (r.Network != null && EF.Functions.ILike(r.Network, "%aden%")) ||
                    (r.Network != null && EF.Functions.ILike(r.Network, "%عدن%")));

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
                query = query.Where(r => r.Internet == price.Value || r.Mobile == price.Value || r.MobileRecharge == price.Value);
            }

            var data = await query
                .OrderBy(r => r.MinAmount)
                .ToListAsync();

            return Json(new { success = true, data });
        }
    }
}
