using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers
{
    [Route("GiftCardsApi")]
    public class GiftCardsApiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public GiftCardsApiController(ApplicationDbContext db) { _db = db; }

        [HttpGet("List")]
        public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 30,
            [FromQuery] string? id = null, [FromQuery] string? categoryName = null,
            [FromQuery] string? categoryPrice = null, [FromQuery] string? service = null,
            [FromQuery] string? priceUSD = null, [FromQuery] string? unifiedLinkNumber = null,
            [FromQuery] string? linkNumber = null)
        {
            var q = _db.GiftCardServices.AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(id))
                q = q.Where(x => x.Id.ToString().Contains(id));
            
            if (!string.IsNullOrWhiteSpace(categoryName))
                q = q.Where(x => x.CategoryName.Contains(categoryName));
            
            if (!string.IsNullOrWhiteSpace(categoryPrice) && decimal.TryParse(categoryPrice, out var price))
                q = q.Where(x => x.CategoryPrice == price);
            
            if (!string.IsNullOrWhiteSpace(service))
                q = q.Where(x => x.Service == service);
            
            if (!string.IsNullOrWhiteSpace(priceUSD) && decimal.TryParse(priceUSD, out var usdPrice))
                q = q.Where(x => x.CategoryPriceUSD == usdPrice);
            
            if (!string.IsNullOrWhiteSpace(unifiedLinkNumber))
                q = q.Where(x => x.UnifiedLinkNumber != null && x.UnifiedLinkNumber.Contains(unifiedLinkNumber));
            
            if (!string.IsNullOrWhiteSpace(linkNumber))
                q = q.Where(x => x.LinkNumber.Contains(linkNumber));
            
            var total = await q.CountAsync();
            var items = await q
                .OrderBy(x => x.Id)
                .Skip(Math.Max(0, (page - 1) * pageSize))
                .Take(pageSize)
                .Select(x => new {
                    x.Id,
                    x.CategoryName,
                    x.CategoryPrice,
                    x.Service,
                    x.CategoryPriceUSD,
                    x.UnifiedLinkNumber,
                    x.LinkNumber,
                    x.LinkAmount
                })
                .ToListAsync();
            return Json(new { totalCount = total, items });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var e = await _db.GiftCardServices.FindAsync(id);
            if (e == null) return NotFound();
            return Json(new {
                e.Id,
                e.CategoryName,
                e.CategoryPrice,
                e.CategoryPriceUSD,
                e.Service,
                e.UnifiedLinkNumber,
                e.LinkNumber,
                e.LinkAmount
            });
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromForm] string categoryName, [FromForm] decimal categoryPrice,
            [FromForm] decimal categoryPriceUSD, [FromForm] string service,
            [FromForm] string? unifiedLinkNumber, [FromForm] string linkNumber, [FromForm] decimal? linkAmount)
        {
            var entity = new GiftCardService
            {
                CategoryName = categoryName?.Trim() ?? "",
                CategoryPrice = categoryPrice,
                CategoryPriceUSD = categoryPriceUSD,
                Service = service?.Trim() ?? "",
                UnifiedLinkNumber = unifiedLinkNumber?.Trim(),
                LinkNumber = linkNumber?.Trim() ?? "",
                LinkAmount = linkAmount,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            _db.GiftCardServices.Add(entity);
            await _db.SaveChangesAsync();
            return Json(new { id = entity.Id });
        }

        [HttpPost("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromForm] string categoryName, [FromForm] decimal categoryPrice,
            [FromForm] decimal categoryPriceUSD, [FromForm] string service,
            [FromForm] string? unifiedLinkNumber, [FromForm] string linkNumber, [FromForm] decimal? linkAmount)
        {
            var e = await _db.GiftCardServices.FindAsync(id);
            if (e == null) return NotFound();
            
            e.CategoryName = categoryName?.Trim() ?? e.CategoryName;
            e.CategoryPrice = categoryPrice;
            e.CategoryPriceUSD = categoryPriceUSD;
            e.Service = service?.Trim() ?? e.Service;
            e.UnifiedLinkNumber = unifiedLinkNumber?.Trim();
            e.LinkNumber = linkNumber?.Trim() ?? e.LinkNumber;
            e.LinkAmount = linkAmount;
            e.UpdatedAt = DateTimeOffset.UtcNow;
            
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.GiftCardServices.FindAsync(id);
            if (e == null) return NotFound();
            _db.GiftCardServices.Remove(e);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
