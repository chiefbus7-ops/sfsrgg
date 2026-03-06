using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Inspinia.Models;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class WhatsAppMarketingController : Controller
    {
        private readonly ApplicationDbContext _db;
        public WhatsAppMarketingController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: WhatsAppMarketing
        public async Task<IActionResult> Index()
        {
            var list = await _db.WhatsAppMarketingCampaigns
                .OrderByDescending(x => x.Id)
                .ToListAsync();
            var viewModel = new WhatsAppMarketingIndexVm
            {
                WhatsAppMarketingCampaigns = list
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var list = await _db.WhatsAppMarketingCampaigns
                .OrderByDescending(x => x.Id).ToListAsync();
            return Json(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WhatsAppMarketingCampaign input)
        {
            if (input == null || string.IsNullOrWhiteSpace(input.CampaignName) || string.IsNullOrWhiteSpace(input.Message))
                return BadRequest(new { ok = false, message = "CampaignName and Message are required" });
            if (input.ScheduleDate == default) input.ScheduleDate = DateTime.UtcNow;
            if (input.Status == 0) input.Status = 1;
            _db.WhatsAppMarketingCampaigns.Add(input);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true, id = input.Id });
        }

        [HttpPut]
        public async Task<IActionResult> Edit([FromBody] WhatsAppMarketingCampaign input)
        {
            if (input == null || input.Id <= 0)
                return BadRequest(new { ok = false, message = "Invalid id" });
            var entity = await _db.WhatsAppMarketingCampaigns.FindAsync(input.Id);
            if (entity == null) return NotFound(new { ok = false, message = "Not found" });
            entity.CampaignName = input.CampaignName;
            entity.TargetGroup = input.TargetGroup;
            entity.Message = input.Message;
            entity.ScheduleDate = input.ScheduleDate;
            entity.Status = input.Status;
            entity.Notes = input.Notes;
            entity.Whatsapp = input.Whatsapp;
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.WhatsAppMarketingCampaigns.FindAsync(id);
            if (entity == null) return NotFound(new { ok = false });
            _db.WhatsAppMarketingCampaigns.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
