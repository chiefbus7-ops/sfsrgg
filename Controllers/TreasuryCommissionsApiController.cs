using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    [Authorize]
    [Route("TreasuryCommissionsApi")]
    public class TreasuryCommissionsApiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TreasuryCommissionsApiController(ApplicationDbContext db) => _db = db;

        private async Task EnsureTableAsync()
        {
            var sql = @"
                CREATE TABLE IF NOT EXISTS treasury_commissions (
                    id SERIAL PRIMARY KEY,
                    app_id integer,
                    app_name varchar(200),
                    group_name varchar(200),
                    amount_from numeric(18,2) NOT NULL DEFAULT 0,
                    amount_to numeric(18,2) NOT NULL DEFAULT 0,
                    commission_value numeric(18,4) NOT NULL DEFAULT 0,
                    is_percent boolean NOT NULL DEFAULT false,
                    created_at timestamptz NOT NULL DEFAULT NOW(),
                    updated_at timestamptz
                );
                CREATE INDEX IF NOT EXISTS ix_treasury_commissions_app ON treasury_commissions (app_id);
                CREATE INDEX IF NOT EXISTS ix_treasury_commissions_group ON treasury_commissions (group_name);
            ";
            try { await _db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }

        [HttpGet("List")]
        public async Task<IActionResult> List(string number = null, string app = null, string group = null, decimal? fromAmount = null, decimal? toAmount = null, string commission = null)
        {
            await EnsureTableAsync();
            var q = _db.TreasuryCommissions
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Select(x => new
                {
                    id = x.Id,
                    app = x.AppName,
                    group = x.GroupName,
                    amountFrom = x.AmountFrom,
                    amountTo = x.AmountTo,
                    commission = x.IsPercent ? (x.CommissionValue * 100m).ToString("0.####") + "%" : x.CommissionValue.ToString("0.####")
                });
            if (!string.IsNullOrWhiteSpace(number))
                q = q.Where(x => (x.id.ToString()).Contains(number));
            if (!string.IsNullOrWhiteSpace(app))
                q = q.Where(x => (x.app ?? "").Contains(app));
            if (!string.IsNullOrWhiteSpace(group))
                q = q.Where(x => (x.group ?? "").Contains(group));
            if (fromAmount.HasValue)
                q = q.Where(x => (x.amountFrom) >= fromAmount.Value);
            if (toAmount.HasValue)
                q = q.Where(x => (x.amountTo) <= toAmount.Value);
            if (!string.IsNullOrWhiteSpace(commission))
                q = q.Where(x => (x.commission ?? "").Contains(commission));
            var data = await q.ToListAsync();
            return Json(data);
        }

        public class CreateDto
        {
            public int? AppId { get; set; }
            public string AppName { get; set; }
            public string GroupName { get; set; }
            public decimal AmountFrom { get; set; }
            public decimal AmountTo { get; set; }
            public string Commission { get; set; }
        }
        public class EditDto : CreateDto { public int Id { get; set; } }

        private static (decimal value, bool isPercent) ParseCommission(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return (0m, false);
            var s = input.Trim();
            bool hasPercent = s.EndsWith("%");
            if (hasPercent) s = s.Substring(0, s.Length - 1).Trim();
            if (!decimal.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var n))
                return (0m, false);
            if (hasPercent) return (n / 100m, true);
            if (n <= 1m) return (n, true); // treat 0.02 as 2%
            return (n, false); // fixed amount like 100
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateDto dto)
        {
            await EnsureTableAsync();
            if (dto == null) return BadRequest(new { ok = false });
            var (val, isPct) = ParseCommission(dto.Commission);
            var entity = new TreasuryCommission
            {
                AppId = dto.AppId,
                AppName = dto.AppName?.Trim(),
                GroupName = dto.GroupName?.Trim(),
                AmountFrom = dto.AmountFrom,
                AmountTo = dto.AmountTo,
                CommissionValue = val,
                IsPercent = isPct,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.TreasuryCommissions.Add(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true, id = entity.Id });
        }

        [HttpPut("Edit")]
        public async Task<IActionResult> Edit([FromBody] EditDto dto)
        {
            await EnsureTableAsync();
            if (dto == null || dto.Id <= 0) return BadRequest(new { ok = false });
            var entity = await _db.TreasuryCommissions.FindAsync(dto.Id);
            if (entity == null) return NotFound(new { ok = false });
            var (val, isPct) = ParseCommission(dto.Commission);
            entity.AppId = dto.AppId;
            entity.AppName = dto.AppName?.Trim();
            entity.GroupName = dto.GroupName?.Trim();
            entity.AmountFrom = dto.AmountFrom;
            entity.AmountTo = dto.AmountTo;
            entity.CommissionValue = val;
            entity.IsPercent = isPct;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }

        [HttpGet("View")]
        public async Task<IActionResult> View(int id)
        {
            await EnsureTableAsync();
            var x = await _db.TreasuryCommissions.FirstOrDefaultAsync(t => t.Id == id);
            if (x == null) return NotFound(new { ok = false });
            return Json(new
            {
                id = x.Id,
                appId = x.AppId,
                appName = x.AppName,
                groupName = x.GroupName,
                amountFrom = x.AmountFrom,
                amountTo = x.AmountTo,
                commission = x.IsPercent ? (x.CommissionValue * 100m).ToString("0.####") + "%" : x.CommissionValue.ToString("0.####"),
                isPercent = x.IsPercent
            });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            await EnsureTableAsync();
            var entity = await _db.TreasuryCommissions.FindAsync(id);
            if (entity == null) return NotFound(new { ok = false });
            _db.TreasuryCommissions.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
