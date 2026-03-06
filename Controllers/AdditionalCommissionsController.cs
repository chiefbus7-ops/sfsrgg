using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers
{
    [Authorize]
    public class AdditionalCommissionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdditionalCommissionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetData(decimal? amountMin, decimal? amountMax, decimal? percentage, string? group, string? network)
        {
            var q = _context.AdditionalCommissions.AsQueryable();
            if (amountMin.HasValue) q = q.Where(x => x.FromAmount >= amountMin.Value);
            if (amountMax.HasValue) q = q.Where(x => x.ToAmount <= amountMax.Value);
            if (percentage.HasValue) q = q.Where(x => x.Percentage == percentage.Value);
            if (!string.IsNullOrWhiteSpace(group)) q = q.Where(x => x.Group.Contains(group));
            if (!string.IsNullOrWhiteSpace(network)) q = q.Where(x => x.Networks.Contains(network));

            var data = q
                .OrderByDescending(x => x.Id)
                .Select((x) => new {
                    id = x.Id,
                    number = x.Id,
                    fromAmount = x.FromAmount,
                    toAmount = x.ToAmount,
                    percentage = x.Percentage,
                    group = x.Group,
                    networks = x.Networks
                })
                .ToList();

            return Json(new { data });
        }

        [HttpGet]
        public IActionResult Get(int id)
        {
            var x = _context.AdditionalCommissions.FirstOrDefault(a => a.Id == id);
            if (x == null) return Json(new { success = false, message = "السجل غير موجود" });
            return Json(new { success = true, data = new {
                id = x.Id,
                fromAmount = x.FromAmount,
                toAmount = x.ToAmount,
                percentage = x.Percentage,
                group = x.Group,
                networks = x.Networks
            }});
        }

        [HttpPost]
        public IActionResult Create([FromBody] AdditionalCommission payload)
        {
            if (payload == null) return Json(new { success = false, message = "بيانات غير صالحة" });
            var entity = new AdditionalCommission
            {
                FromAmount = payload.FromAmount,
                ToAmount = payload.ToAmount,
                Percentage = payload.Percentage,
                Group = payload.Group ?? string.Empty,
                Networks = payload.Networks ?? string.Empty
            };
            _context.AdditionalCommissions.Add(entity);
            _context.SaveChanges();
            return Json(new { success = true, id = entity.Id });
        }

        [HttpPost]
        public IActionResult Edit([FromBody] AdditionalCommission payload)
        {
            if (payload == null || payload.Id <= 0) return Json(new { success = false, message = "بيانات غير صالحة" });
            var x = _context.AdditionalCommissions.FirstOrDefault(a => a.Id == payload.Id);
            if (x == null) return Json(new { success = false, message = "السجل غير موجود" });
            x.FromAmount = payload.FromAmount;
            x.ToAmount = payload.ToAmount;
            x.Percentage = payload.Percentage;
            x.Group = payload.Group ?? string.Empty;
            x.Networks = payload.Networks ?? string.Empty;
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var x = _context.AdditionalCommissions.FirstOrDefault(a => a.Id == id);
            if (x == null) return Json(new { success = false, message = "السجل غير موجود" });
            _context.AdditionalCommissions.Remove(x);
            _context.SaveChanges();
            return Json(new { success = true });
        }
    }
}
