using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class PricingRatiosByAmountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PricingRatiosByAmountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetPricingRatios([FromBody] DataTablesRequest request)
        {
            var baseQuery = _context.PricingRatiosByAmount.AsNoTracking();

            if (request?.Search?.Value != null)
            {
                var keyword = request.Search.Value.Trim();
                baseQuery = baseQuery.Where(r =>
                    (r.GroupName ?? "").Contains(keyword) ||
                    (r.ServiceName ?? "").Contains(keyword) ||
                    (r.Network ?? "").Contains(keyword));
            }

            var uniqueQuery = baseQuery
                .GroupBy(r => new { r.GroupName, r.ServiceName, r.Network })
                .Select(g => g.OrderBy(x => x.MinAmount).FirstOrDefault());

            var total = await uniqueQuery.CountAsync();

            var start = request?.Start ?? 0;
            var length = request?.Length ?? 100;

            var data = await uniqueQuery
                .Skip(Math.Max(0, start))
                .Take(Math.Max(1, length))
                .ToListAsync();

            var response = new PricingRatiosByAmountDataTablesResponse
            {
                Draw = request?.Draw ?? 0,
                RecordsTotal = total,
                RecordsFiltered = total,
                Data = data
            };

            return Json(response);
        }
    }

    public class PricingRatiosByAmountDataTablesResponse
    {
        public int Draw { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }
        public List<PricingRatioByAmount> Data { get; set; }
    }
}
