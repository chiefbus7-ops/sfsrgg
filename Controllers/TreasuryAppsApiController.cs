using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Inspinia.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    [Authorize]
    [Route("TreasuryAppsApi")]
    public class TreasuryAppsApiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TreasuryAppsApiController(ApplicationDbContext db) => _db = db;

        private async Task EnsureTableAsync()
        {
            // Attempts to create table/index if they don't exist (idempotent)
            var sql = @"
                CREATE TABLE IF NOT EXISTS treasury_apps (
                    id SERIAL PRIMARY KEY,
                    app_name varchar(200) NOT NULL,
                    created_at timestamptz NOT NULL DEFAULT NOW(),
                    created_by varchar(100)
                );
                CREATE INDEX IF NOT EXISTS ix_treasury_apps_name ON treasury_apps (app_name);
            ";
            try
            {
                await _db.Database.ExecuteSqlRawAsync(sql);
            }
            catch
            {
                // Fail silently; subsequent queries may still work if table exists
            }
        }

        [HttpGet("List")]
        public async Task<IActionResult> List()
        {
            await EnsureTableAsync();
            var data = await _db.TreasuryApps
                .OrderBy(x => x.Id)
                .Select(x => new
                {
                    id = x.Id,
                    appName = x.AppName,
                    createdAt = x.CreatedAt,
                    createdBy = x.CreatedBy
                })
                .ToListAsync();
            return Json(data);
        }

        public class CreateDto { public string AppName { get; set; } }
        public class EditDto { public int Id { get; set; } public string AppName { get; set; } }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateDto dto)
        {
            await EnsureTableAsync();
            if (dto == null || string.IsNullOrWhiteSpace(dto.AppName))
                return BadRequest(new { ok = false, message = "اسم التطبيق مطلوب" });
            var entity = new TreasuryApp
            {
                AppName = dto.AppName.Trim(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = User?.Identity?.Name ?? "system"
            };
            _db.TreasuryApps.Add(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true, id = entity.Id });
        }

        [HttpPut("Edit")]
        public async Task<IActionResult> Edit([FromBody] EditDto dto)
        {
            await EnsureTableAsync();
            if (dto == null || dto.Id <= 0 || string.IsNullOrWhiteSpace(dto.AppName))
                return BadRequest(new { ok = false, message = "بيانات غير صحيحة" });
            var entity = await _db.TreasuryApps.FindAsync(dto.Id);
            if (entity == null)
                return NotFound(new { ok = false, message = "غير موجود" });
            entity.AppName = dto.AppName.Trim();
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            await EnsureTableAsync();
            var entity = await _db.TreasuryApps.FindAsync(id);
            if (entity == null)
                return NotFound(new { ok = false });
            _db.TreasuryApps.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
