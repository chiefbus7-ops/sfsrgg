using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Inspinia.Models;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class WhatsAppMessageFormattingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public WhatsAppMessageFormattingsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: WhatsAppMessageFormattings
        public async Task<IActionResult> Index()
        {
            var items = await _db.WhatsAppMessageFormattings
                .OrderByDescending(x => x.UpdateDate)
                .Take(500)
                .ToListAsync();
            var viewModel = new WhatsAppMessageFormattingsIndexVm
            {
                WhatsAppMessageFormattings = items
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var items = await _db.WhatsAppMessageFormattings
                .OrderByDescending(x => x.UpdateDate)
                .ToListAsync();
            return Json(items);
        }

        public class CreateDto
        {
            public string waKey { get; set; }
            public string waTemplate { get; set; }
            public string Title { get; set; }
        }
        public class EditDto
        {
            public int Id { get; set; }
            public string waKey { get; set; }
            public string waTemplate { get; set; }
            public string Title { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.waKey) || string.IsNullOrWhiteSpace(dto.waTemplate))
                return BadRequest(new { ok = false, message = "المدخلات غير صالحة" });
            var now = DateTime.UtcNow;
            var item = new WhatsAppMessageFormatting
            {
                MessageType = dto.waKey?.Trim(),
                MessageContent = dto.waTemplate?.Trim(),
                MessageTitle = string.IsNullOrWhiteSpace(dto.Title) ? $"رسالة واتساب - {dto.waKey}" : dto.Title.Trim(),
                CreateDate = now,
                UpdateDate = now,
                Status = 1
            };
            _db.WhatsAppMessageFormattings.Add(item);
            await _db.SaveChangesAsync();
            return Json(new { ok = true, id = item.Id });
        }

        [HttpPut]
        public async Task<IActionResult> Edit([FromBody] EditDto dto)
        {
            if (dto == null || dto.Id <= 0 || string.IsNullOrWhiteSpace(dto.waKey) || string.IsNullOrWhiteSpace(dto.waTemplate))
                return BadRequest(new { ok = false, message = "المدخلات غير صالحة" });
            var item = await _db.WhatsAppMessageFormattings.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (item == null) return NotFound(new { ok = false, message = "غير موجود" });
            item.MessageType = dto.waKey.Trim();
            item.MessageContent = dto.waTemplate.Trim();
            item.MessageTitle = string.IsNullOrWhiteSpace(dto.Title) ? item.MessageTitle : dto.Title.Trim();
            item.UpdateDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Json(new { ok = true });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.WhatsAppMessageFormattings.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound(new { ok = false, message = "غير موجود" });
            _db.WhatsAppMessageFormattings.Remove(item);
            await _db.SaveChangesAsync();
            return Json(new { ok = true });
        }
    }
}
