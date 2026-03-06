using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Inspinia.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class ProDistributionPrinciplesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ProDistributionPrinciplesController(ApplicationDbContext db) => _db = db;

        // GET: ProDistributionPrinciples
        public async Task<IActionResult> Index()
        {
            var items = await _db.ProDistributionPrinciples
                .AsNoTracking()
                .OrderByDescending(p => p.UpdateDate)
                .ThenByDescending(p => p.Id)
                .ToListAsync();
            var viewModel = new ProDistributionPrinciplesIndexVm
            {
                ProDistributionPrinciples = items
            };
            return View(viewModel);
        }

        [HttpGet("ProDistributionPrinciples/List")]
        public async Task<IActionResult> List()
        {
            var data = await _db.ProDistributionPrinciples
                .AsNoTracking()
                .OrderByDescending(p => p.UpdateDate)
                .Select(p => new { p.Id, name = p.PrincipleName, p.Description, p.DistributionRules })
                .ToListAsync();
            return Ok(data);
        }

        public class ProDistributionCreateDto
        {
            public string PrincipleName { get; set; }
            public string Description { get; set; }
            public string DistributionRules { get; set; }
            public List<ProviderItem> Providers { get; set; } = new();
        }
        public class ProviderItem
        {
            public string Code { get; set; } // ym / you / sf
            public int Queue { get; set; }
            public List<string> Networks { get; set; } = new();
        }

        [HttpPost("ProDistributionPrinciples/Create")]
        public async Task<IActionResult> Create([FromBody] ProDistributionCreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.PrincipleName))
                return BadRequest(new { message = "الاسم مطلوب" });
            var now = DateTime.UtcNow;
            var entity = new ProDistributionPrinciple
            {
                PrincipleName = dto.PrincipleName.Trim(),
                Description = dto.Description?.Trim(),
                DistributionRules = dto.DistributionRules?.Trim(),
                CreateDate = now,
                UpdateDate = now,
                Status = 1,
                Notes = null
            };
            _db.ProDistributionPrinciples.Add(entity);
            if (dto.Providers != null)
            {
                foreach (var p in dto.Providers)
                {
                    var prov = new ProDistributionProvider
                    {
                        Principle = entity,
                        ProviderCode = p.Code,
                        QueueNumber = p.Queue
                    };
                    _db.ProDistributionProviders.Add(prov);
                    if (p.Networks != null)
                    {
                        foreach (var n in p.Networks)
                        {
                            _db.ProDistributionProviderNetworks.Add(new ProDistributionProviderNetwork
                            {
                                ProDistributionProvider = prov,
                                NetworkName = n
                            });
                        }
                    }
                }
            }
            await _db.SaveChangesAsync();
            return Ok(new { id = entity.Id });
        }

        public class ProDistributionUpdateDto
        {
            public int Id { get; set; }
            public string PrincipleName { get; set; }
            public string Description { get; set; }
            public string DistributionRules { get; set; }
            public List<ProviderItem> Providers { get; set; } = new();
        }

        [HttpPost("ProDistributionPrinciples/Update")]
        public async Task<IActionResult> Update([FromBody] ProDistributionUpdateDto dto)
        {
            if (dto == null || dto.Id <= 0) return BadRequest(new { message = "معرّف غير صالح" });
            var entity = await _db.ProDistributionPrinciples.FirstOrDefaultAsync(p => p.Id == dto.Id);
            if (entity == null) return NotFound(new { message = "العنصر غير موجود" });
            if (!string.IsNullOrWhiteSpace(dto.PrincipleName)) entity.PrincipleName = dto.PrincipleName.Trim();
            entity.Description = dto.Description?.Trim();
            entity.DistributionRules = dto.DistributionRules?.Trim();
            entity.UpdateDate = DateTime.UtcNow;
            // استبدال روابط المزودين بالكامل
            var oldProviders = await _db.ProDistributionProviders.Where(x => x.PrincipleId == entity.Id).ToListAsync();
            if (oldProviders.Count > 0)
            {
                var oldIds = oldProviders.Select(x => x.Id).ToList();
                var oldNetworks = await _db.ProDistributionProviderNetworks.Where(x => oldIds.Contains(x.ProDistributionProviderId)).ToListAsync();
                _db.ProDistributionProviderNetworks.RemoveRange(oldNetworks);
                _db.ProDistributionProviders.RemoveRange(oldProviders);
            }
            if (dto.Providers != null)
            {
                foreach (var p in dto.Providers)
                {
                    var prov = new ProDistributionProvider
                    {
                        PrincipleId = entity.Id,
                        ProviderCode = p.Code,
                        QueueNumber = p.Queue
                    };
                    _db.ProDistributionProviders.Add(prov);
                    if (p.Networks != null)
                    {
                        foreach (var n in p.Networks)
                        {
                            _db.ProDistributionProviderNetworks.Add(new ProDistributionProviderNetwork
                            {
                                ProDistributionProvider = prov,
                                NetworkName = n
                            });
                        }
                    }
                }
            }
            await _db.SaveChangesAsync();
            return Ok(new { id = entity.Id });
        }

        [HttpPost("ProDistributionPrinciples/Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.ProDistributionPrinciples.FindAsync(id);
            if (entity == null) return NotFound();
            _db.ProDistributionPrinciples.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
