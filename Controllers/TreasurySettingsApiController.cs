using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using Inspinia.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    [Authorize]
    [Route("TreasurySettingsApi")]
    public class TreasurySettingsApiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TreasurySettingsApiController(ApplicationDbContext db) => _db = db;

        private async Task EnsureTableAsync()
        {
            var sql = @"
                CREATE TABLE IF NOT EXISTS treasury_settings (
                    id SERIAL PRIMARY KEY,
                    app_id integer,
                    app_name varchar(200),
                    group_name varchar(200),
                    api_url varchar(500),
                    account_number varchar(100),
                    username varchar(150),
                    password text,
                    source_account_id integer,
                    employee_id bigint,
                    use_global_linking boolean NOT NULL DEFAULT false,
                    created_at timestamptz NOT NULL DEFAULT NOW(),
                    updated_at timestamptz
                );
                CREATE INDEX IF NOT EXISTS ix_treasury_settings_app ON treasury_settings (app_id);
                CREATE INDEX IF NOT EXISTS ix_treasury_settings_group ON treasury_settings (group_name);
            ";
            try { await _db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }

        [HttpGet("List")]
        public async Task<IActionResult> List(string number = null, string app = null, string group = null, string apiUrl = null, string accountNumber = null, string username = null, string account = null)
        {
            await EnsureTableAsync();
            var q = _db.TreasurySettings
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Select(x => new
                {
                    id = x.Id,
                    app = x.AppName,
                    group = x.GroupName,
                    apiUrl = x.ApiUrl,
                    accountNumber = x.AccountNumber,
                    username = x.Username,
                    account = x.SourceAccount != null ? (x.SourceAccount.AccountNumber + " - " + x.SourceAccount.AccountName) : null,
                    employee = x.Employee != null ? x.Employee.FullName : null,
                    useGlobalLinking = x.UseGlobalLinking,
                    createdAt = x.CreatedAt
                });
            if (!string.IsNullOrWhiteSpace(number))
                q = q.Where(x => (x.id.ToString()).Contains(number));
            if (!string.IsNullOrWhiteSpace(app))
                q = q.Where(x => (x.app ?? "").Contains(app));
            if (!string.IsNullOrWhiteSpace(group))
                q = q.Where(x => (x.group ?? "").Contains(group));
            if (!string.IsNullOrWhiteSpace(apiUrl))
                q = q.Where(x => (x.apiUrl ?? "").Contains(apiUrl));
            if (!string.IsNullOrWhiteSpace(accountNumber))
                q = q.Where(x => (x.accountNumber ?? "").Contains(accountNumber));
            if (!string.IsNullOrWhiteSpace(username))
                q = q.Where(x => (x.username ?? "").Contains(username));
            if (!string.IsNullOrWhiteSpace(account))
                q = q.Where(x => (x.account ?? "").Contains(account));
            var data = await q.ToListAsync();
            return Json(data);
        }

        public class CreateDto
        {
            public int? AppId { get; set; }
            public string AppName { get; set; }
            public string GroupName { get; set; }
            public string ApiUrl { get; set; }
            public string AccountNumber { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public int? SourceAccountId { get; set; }
            public long? EmployeeId { get; set; }
            public bool UseGlobalLinking { get; set; }
        }
        public class EditDto : CreateDto { public int Id { get; set; } }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateDto dto)
        {
            await EnsureTableAsync();
            if (dto == null) return BadRequest(new { ok = false });
            var entity = new TreasurySetting
            {
                AppId = dto.AppId,
                AppName = dto.AppName?.Trim(),
                GroupName = dto.GroupName?.Trim(),
                ApiUrl = dto.ApiUrl?.Trim(),
                AccountNumber = dto.AccountNumber?.Trim(),
                Username = dto.Username?.Trim(),
                Password = dto.Password,
                SourceAccountId = dto.SourceAccountId,
                EmployeeId = dto.EmployeeId,
                UseGlobalLinking = dto.UseGlobalLinking,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.TreasurySettings.Add(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true, id = entity.Id });
        }

        [HttpPut("Edit")]
        public async Task<IActionResult> Edit([FromBody] EditDto dto)
        {
            await EnsureTableAsync();
            if (dto == null || dto.Id <= 0) return BadRequest(new { ok = false });
            var entity = await _db.TreasurySettings.FindAsync(dto.Id);
            if (entity == null) return NotFound(new { ok = false });
            entity.AppId = dto.AppId;
            entity.AppName = dto.AppName?.Trim();
            entity.GroupName = dto.GroupName?.Trim();
            entity.ApiUrl = dto.ApiUrl?.Trim();
            entity.AccountNumber = dto.AccountNumber?.Trim();
            entity.Username = dto.Username?.Trim();
            entity.Password = dto.Password;
            entity.SourceAccountId = dto.SourceAccountId;
            entity.EmployeeId = dto.EmployeeId;
            entity.UseGlobalLinking = dto.UseGlobalLinking;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }

        [HttpGet("View")]
        public async Task<IActionResult> View(int id)
        {
            await EnsureTableAsync();
            var x = await _db.TreasurySettings
                .Include(t => t.SourceAccount)
                .Include(t => t.Employee)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (x == null) return NotFound(new { ok = false });
            return Json(new
            {
                id = x.Id,
                appId = x.AppId,
                appName = x.AppName,
                groupName = x.GroupName,
                apiUrl = x.ApiUrl,
                accountNumber = x.AccountNumber,
                username = x.Username,
                password = x.Password,
                sourceAccountId = x.SourceAccountId,
                employeeId = x.EmployeeId,
                useGlobalLinking = x.UseGlobalLinking
            });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            await EnsureTableAsync();
            var entity = await _db.TreasurySettings.FindAsync(id);
            if (entity == null) return NotFound(new { ok = false });
            _db.TreasurySettings.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
