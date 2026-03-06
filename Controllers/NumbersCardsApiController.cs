using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers
{
    [Route("NumbersCardsApi")]
    public class NumbersCardsApiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public NumbersCardsApiController(ApplicationDbContext db) { _db = db; }

        [HttpGet("List")]
        public async Task<IActionResult> List(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 30,
            [FromQuery] string? number = null,
            [FromQuery] string? cardOrNumber = null,
            [FromQuery] string? service = null,
            [FromQuery] string? category = null,
            [FromQuery] string? price = null,
            [FromQuery] string? saleStatus = null,
            [FromQuery] string? customer = null,
            [FromQuery] string? addedDate = null,
            [FromQuery] string? preparedDate = null)
        {
            try
            {
                page = Math.Max(1, page);
                pageSize = Math.Clamp(pageSize, 1, 200);
                var q = _db.NumbersCards.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(number))
                    q = q.Where(x => x.Id.ToString().Contains(number));
                if (!string.IsNullOrWhiteSpace(cardOrNumber))
                    q = q.Where(x => x.CardOrNumber != null && x.CardOrNumber.Contains(cardOrNumber));
                if (!string.IsNullOrWhiteSpace(service))
                    q = q.Where(x => x.Service == service);
                if (!string.IsNullOrWhiteSpace(category))
                    q = q.Where(x => x.Category == category);
                if (!string.IsNullOrWhiteSpace(price) && decimal.TryParse(price, out var p))
                    q = q.Where(x => x.Price == p);
                if (!string.IsNullOrWhiteSpace(saleStatus))
                    q = q.Where(x => (x.SaleStatus ?? "") == saleStatus);
                if (!string.IsNullOrWhiteSpace(customer))
                    q = q.Where(x => x.Customer != null && x.Customer.Contains(customer));
                if (!string.IsNullOrWhiteSpace(addedDate) && DateTimeOffset.TryParse(addedDate, out var ad))
                    q = q.Where(x => x.AddedAt.HasValue && x.AddedAt.Value.Date == ad.Date);
                if (!string.IsNullOrWhiteSpace(preparedDate) && DateTimeOffset.TryParse(preparedDate, out var pd))
                    q = q.Where(x => x.PreparedAt.HasValue && x.PreparedAt.Value.Date == pd.Date);

                var total = await q.CountAsync();
                var items = await q
                    .OrderByDescending(x => x.Id)
                    .Skip(Math.Max(0, (page - 1) * pageSize))
                    .Take(pageSize)
                    .Select(x => new {
                        x.Id,
                        GroupId = x.GroupId,
                        CardOrNumber = x.CardOrNumber,
                        x.Service,
                        x.Category,
                        x.Price,
                        SaleStatus = x.SaleStatus,
                        Customer = x.Customer,
                        AddedAt = x.AddedAt,
                        PreparedAt = x.PreparedAt
                    })
                    .ToListAsync();
                return Json(new { totalCount = total, items });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to list numbers/cards", detail = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var e = await _db.NumbersCards.FindAsync(id);
            if (e == null) return NotFound();
            return Json(new {
                e.Id,
                e.CardOrNumber,
                e.Service,
                e.Category,
                e.Price,
                e.SaleStatus,
                e.Customer,
                e.AddedAt,
                e.PreparedAt,
                e.GroupId,
                e.SerialFrom,
                e.SerialTo
            });
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromForm] string service,
            [FromForm] string category,
            [FromForm] string cards,
            [FromForm] string? serialFrom,
            [FromForm] string? serialTo,
            [FromForm] string? groupId,
            [FromForm] decimal? price = null)
        {
            var now = DateTimeOffset.UtcNow;
            var lines = (cards ?? "").Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(s => s.Trim())
                                     .Where(s => s.Length > 0)
                                     .ToList();
            if (lines.Count == 0)
            {
                // If no cards provided, create one placeholder with serial range or group info
                lines.Add($"{serialFrom}-{serialTo}".Trim('-'));
            }
            foreach (var line in lines)
            {
                var entity = new NumbersCard
                {
                    CardOrNumber = line,
                    Service = service?.Trim() ?? "",
                    Category = category?.Trim() ?? "",
                    Price = price,
                    SaleStatus = null,
                    Customer = null,
                    AddedAt = now,
                    PreparedAt = null,
                    GroupId = groupId,
                    SerialFrom = serialFrom,
                    SerialTo = serialTo,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                _db.NumbersCards.Add(entity);
            }
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("Update/{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] string service,
            [FromForm] string category,
            [FromForm] string cards,
            [FromForm] string? serialFrom,
            [FromForm] string? serialTo,
            [FromForm] string? groupId,
            [FromForm] decimal? price = null,
            [FromForm] string? saleStatus = null,
            [FromForm] string? customer = null,
            [FromForm] string? addedAt = null,
            [FromForm] string? preparedAt = null)
        {
            var e = await _db.NumbersCards.FindAsync(id);
            if (e == null) return NotFound();
            e.Service = service?.Trim() ?? e.Service;
            e.Category = category?.Trim() ?? e.Category;
            var firstLine = (cards ?? "").Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(firstLine)) e.CardOrNumber = firstLine.Trim();
            e.SerialFrom = serialFrom;
            e.SerialTo = serialTo;
            e.GroupId = groupId;
            e.Price = price ?? e.Price;
            e.SaleStatus = saleStatus ?? e.SaleStatus;
            e.Customer = customer ?? e.Customer;
            if (DateTimeOffset.TryParse(addedAt, out var ad)) e.AddedAt = ad;
            if (DateTimeOffset.TryParse(preparedAt, out var pd)) e.PreparedAt = pd;
            e.UpdatedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.NumbersCards.FindAsync(id);
            if (e == null) return NotFound();
            _db.NumbersCards.Remove(e);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
