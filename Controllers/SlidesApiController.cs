using System;
using System.Linq;
using System.Threading.Tasks;
using Glory77.Data;
using Inspinia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/slides")]
    public class SlidesApiController : ControllerBase
    {
        // Resolve DbContext per-request to avoid constructor-time failures
        
        [HttpGet("list")]
        public async Task<IActionResult> List([FromQuery] string slideNumber, [FromQuery] string device, [FromQuery] string location, [FromQuery] string isWorking, [FromQuery] int page = 1, [FromQuery] int pageSize = 30)
        {
            try
            {
                var db = HttpContext.RequestServices.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
                if (db == null)
                {
                    return Ok(new { total = 0, items = Array.Empty<object>() });
                }
                if (!await db.Database.CanConnectAsync())
                {
                    return Ok(new { total = 0, items = Array.Empty<object>() });
                }
                var q = db.SimSlides.AsQueryable();
                if (!string.IsNullOrWhiteSpace(slideNumber)) q = q.Where(x => x.SlideNumber.Contains(slideNumber));
                if (!string.IsNullOrWhiteSpace(device)) q = q.Where(x => (x.Device ?? "").Contains(device));
                if (!string.IsNullOrWhiteSpace(location) && int.TryParse(location, out var loc)) q = q.Where(x => x.Location == loc);
                if (!string.IsNullOrWhiteSpace(isWorking))
                {
                    if (isWorking.Equals("true", StringComparison.OrdinalIgnoreCase) || isWorking == "1") q = q.Where(x => x.IsWorking == true);
                    else if (isWorking.Equals("false", StringComparison.OrdinalIgnoreCase) || isWorking == "0") q = q.Where(x => x.IsWorking == false);
                }
                var total = await q.CountAsync();
                var items = await q.OrderBy(x => x.Id)
                    .Skip(Math.Max(0, (page - 1) * pageSize))
                    .Take(pageSize)
                    .Select(x => new {
                        id = x.Id,
                        slideNumber = x.SlideNumber,
                        balance = x.Balance,
                        location = x.Location,
                        password = x.Password,
                        network = x.Network,
                        device = x.Device,
                        employeeId = x.EmployeeId,
                        employeeName = x.EmployeeName,
                        accountNumber = x.AccountNumber,
                        accountName = x.AccountName,
                        minAmount = x.MinAmount,
                        twoFactorSeconds = x.TwoFactorSeconds,
                        balanceQueryCode = x.BalanceQueryCode,
                        minAutoFeedBalance = x.MinAutoFeedBalance,
                        isWorking = x.IsWorking,
                        paymentDialCode = x.PaymentDialCode,
                        contactType = x.ContactType
                    })
                    .ToListAsync();
                return Ok(new { total, items });
            }
            catch
            {
                return Ok(new { total = 0, items = Array.Empty<object>() });
            }
        }
        
        public class SimSlideDto
        {
            public string SlideNumber { get; set; }
            public decimal? Balance { get; set; }
            public int? Location { get; set; }
            public string Password { get; set; }
            public string Network { get; set; }
            public string Device { get; set; }
            public int? EmployeeId { get; set; }
            public string EmployeeName { get; set; }
            public string AccountNumber { get; set; }
            public string AccountName { get; set; }
            public decimal? MinAmount { get; set; }
            public int? TwoFactorSeconds { get; set; }
            public string BalanceQueryCode { get; set; }
            public decimal? MinAutoFeedBalance { get; set; }
            public bool? IsWorking { get; set; }
            public string PaymentDialCode { get; set; }
            public string ContactType { get; set; }
        }
        
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] SimSlideDto dto)
        {
            var db = HttpContext.RequestServices.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
            if (db == null) return Ok(new { id = 0 });
            var e = new SimSlide
            {
                SlideNumber = dto.SlideNumber,
                Balance = dto.Balance,
                Location = dto.Location,
                Password = dto.Password,
                Network = dto.Network,
                Device = dto.Device,
                EmployeeId = dto.EmployeeId,
                EmployeeName = dto.EmployeeName,
                AccountNumber = dto.AccountNumber,
                AccountName = dto.AccountName,
                MinAmount = dto.MinAmount,
                TwoFactorSeconds = dto.TwoFactorSeconds,
                BalanceQueryCode = dto.BalanceQueryCode,
                MinAutoFeedBalance = dto.MinAutoFeedBalance,
                IsWorking = dto.IsWorking,
                PaymentDialCode = dto.PaymentDialCode,
                ContactType = dto.ContactType,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            db.SimSlides.Add(e);
            await db.SaveChangesAsync();
            return Ok(new { id = e.Id });
        }
        
        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SimSlideDto dto)
        {
            var db = HttpContext.RequestServices.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
            if (db == null) return Ok(new { ok = false });
            var e = await db.SimSlides.FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return NotFound();
            e.SlideNumber = dto.SlideNumber;
            e.Balance = dto.Balance;
            e.Location = dto.Location;
            e.Password = dto.Password;
            e.Network = dto.Network;
            e.Device = dto.Device;
            e.EmployeeId = dto.EmployeeId;
            e.EmployeeName = dto.EmployeeName;
            e.AccountNumber = dto.AccountNumber;
            e.AccountName = dto.AccountName;
            e.MinAmount = dto.MinAmount;
            e.TwoFactorSeconds = dto.TwoFactorSeconds;
            e.BalanceQueryCode = dto.BalanceQueryCode;
            e.MinAutoFeedBalance = dto.MinAutoFeedBalance;
            e.IsWorking = dto.IsWorking;
            e.PaymentDialCode = dto.PaymentDialCode;
            e.ContactType = dto.ContactType;
            e.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
        
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var db = HttpContext.RequestServices.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
            if (db == null) return Ok(new { ok = false });
            var e = await db.SimSlides.FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return NotFound();
            db.SimSlides.Remove(e);
            await db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
