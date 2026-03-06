using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Inspinia.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class SmartWhatsAppResponsesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SmartWhatsAppResponsesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: SmartWhatsAppResponses
        public async Task<IActionResult> Index()
        {
            var items = await _db.SmartWhatsAppResponses
                .OrderByDescending(x => x.UpdateDate)
                .Take(500)
                .ToListAsync();
            var viewModel = new SmartWhatsAppResponsesIndexVm
            {
                SmartWhatsAppResponses = items
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var items = await _db.SmartWhatsAppResponses
                .OrderByDescending(x => x.UpdateDate)
                .ToListAsync();
            return Json(items);
        }

        public class CreateDto
        {
            public string Keyword { get; set; }
            public string Response { get; set; }
            public string Category { get; set; }
        }
        public class EditDto
        {
            public int Id { get; set; }
            public string Keyword { get; set; }
            public string Response { get; set; }
            public string Category { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Keyword) || string.IsNullOrWhiteSpace(dto.Response))
                return BadRequest(new { ok = false, message = "المدخلات غير صالحة" });
            var now = DateTime.UtcNow;
            var item = new SmartWhatsAppResponse
            {
                Keyword = dto.Keyword?.Trim(),
                Response = dto.Response?.Trim(),
                Category = string.IsNullOrWhiteSpace(dto.Category) ? null : dto.Category.Trim(),
                CreateDate = now,
                UpdateDate = now,
                Status = 1
            };
            _db.SmartWhatsAppResponses.Add(item);
            await _db.SaveChangesAsync();
            return Json(new { ok = true, id = item.Id });
        }

        [HttpPut]
        public async Task<IActionResult> Edit([FromBody] EditDto dto)
        {
            if (dto == null || dto.Id <= 0 || string.IsNullOrWhiteSpace(dto.Keyword) || string.IsNullOrWhiteSpace(dto.Response))
                return BadRequest(new { ok = false, message = "المدخلات غير صالحة" });
            var item = await _db.SmartWhatsAppResponses.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (item == null) return NotFound(new { ok = false, message = "غير موجود" });
            item.Keyword = dto.Keyword.Trim();
            item.Response = dto.Response.Trim();
            item.Category = string.IsNullOrWhiteSpace(dto.Category) ? item.Category : dto.Category.Trim();
            item.UpdateDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Json(new { ok = true });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.SmartWhatsAppResponses.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound(new { ok = false, message = "غير موجود" });
            _db.SmartWhatsAppResponses.Remove(item);
            await _db.SaveChangesAsync();
            return Json(new { ok = true });
        }
    }
}
