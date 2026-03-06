using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers
{
    [Route("GameCardsApi")]
    public class GameCardsApiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public GameCardsApiController(ApplicationDbContext db) { _db = db; }

        [HttpGet("List")]
        public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 30,
            [FromQuery] string? id = null, [FromQuery] string? serviceName = null,
            [FromQuery] string? linkService = null, [FromQuery] string? sendSms = null, [FromQuery] string? smsTemplate = null)
        {
            var q = _db.GameCardServices.AsQueryable();
            if (!string.IsNullOrWhiteSpace(id))
            {
                q = q.Where(x => x.Id.ToString().Contains(id));
            }
            if (!string.IsNullOrWhiteSpace(serviceName))
            {
                q = q.Where(x => x.ServiceName != null && x.ServiceName.Contains(serviceName));
            }
            if (!string.IsNullOrWhiteSpace(linkService))
            {
                q = q.Where(x => x.LinkService == linkService);
            }
            if (!string.IsNullOrWhiteSpace(sendSms))
            {
                q = q.Where(x => (x.SendSms ? "1" : "0") == sendSms);
            }
            if (!string.IsNullOrWhiteSpace(smsTemplate))
            {
                q = q.Where(x => x.SmsTemplate != null && x.SmsTemplate.Contains(smsTemplate));
            }
            var total = await q.CountAsync();
            var items = await q
                .OrderBy(x => x.Id)
                .Skip(Math.Max(0, (page - 1) * pageSize))
                .Take(pageSize)
                .Select(x => new {
                    x.Id,
                    x.ServiceName,
                    x.LinkService,
                    SendSms = x.SendSms ? 1 : 0,
                    x.SmsTemplate,
                    Fields = x.Fields
                })
                .ToListAsync();
            return Json(new { totalCount = total, items });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var e = await _db.GameCardServices.FindAsync(id);
            if (e == null) return NotFound();
            return Json(new {
                e.Id,
                e.ServiceName,
                e.LinkService,
                SendSms = e.SendSms ? 1 : 0,
                e.SmsTemplate,
                Fields = e.Fields
            });
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromForm] string serviceName, [FromForm] string linkService,
            [FromForm] string sendSms, [FromForm] string smsTemplate, [FromForm] string? fields = null)
        {
            var entity = new GameCardService
            {
                ServiceName = serviceName?.Trim() ?? "",
                LinkService = linkService?.Trim() ?? "",
                SendSms = sendSms == "1",
                SmsTemplate = smsTemplate,
                Fields = fields,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            _db.GameCardServices.Add(entity);
            await _db.SaveChangesAsync();
            return Json(new { id = entity.Id });
        }

        [HttpPost("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromForm] string serviceName, [FromForm] string linkService,
            [FromForm] string sendSms, [FromForm] string smsTemplate, [FromForm] string? fields = null)
        {
            var e = await _db.GameCardServices.FindAsync(id);
            if (e == null) return NotFound();
            e.ServiceName = serviceName?.Trim() ?? e.ServiceName;
            e.LinkService = linkService?.Trim() ?? e.LinkService;
            e.SendSms = sendSms == "1";
            e.SmsTemplate = smsTemplate;
            e.Fields = fields;
            e.UpdatedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.GameCardServices.FindAsync(id);
            if (e == null) return NotFound();
            _db.GameCardServices.Remove(e);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
