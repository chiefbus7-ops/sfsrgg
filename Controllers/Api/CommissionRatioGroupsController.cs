using System.Linq;
using System.Threading.Tasks;
using Glory77.Data;
using Inspinia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommissionRatioGroupsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public CommissionRatioGroupsController(ApplicationDbContext db) => _db = db;

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var items = await _db.CommissionRatioGroups
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    id = x.Id,
                    groupName = x.GroupName,
                    pricingGroupName = x.PricingGroupName,
                    fromAmount = x.AmountFrom,
                    toAmount = x.AmountTo,
                    mobile = x.Mobile,
                    mtn = x.Mtn,
                    sabafon = x.Sabafon,
                    y = x.Y,
                    mobileWholesale = x.MobileWholesale,
                    mtnWholesale = x.MtnWholesale,
                    sabafonWholesale = x.SabafonWholesale,
                    landlineInternet = x.LandlineInternet,
                    phone = x.Phone
                })
                .ToListAsync();
            return Ok(items);
        }

        public class CommissionRatioGroupDto
        {
            public string GroupName { get; set; }
            public string PricingGroupName { get; set; }
            public decimal AmountFrom { get; set; }
            public decimal AmountTo { get; set; }
            public decimal? Mobile { get; set; }
            public decimal? Mtn { get; set; }
            public decimal? Sabafon { get; set; }
            public decimal? Y { get; set; }
            public decimal? MobileWholesale { get; set; }
            public decimal? MtnWholesale { get; set; }
            public decimal? SabafonWholesale { get; set; }
            public decimal? LandlineInternet { get; set; }
            public decimal? Phone { get; set; }
            public decimal? SabafonSouth { get; set; }
            public decimal? AdenNet { get; set; }
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] CommissionRatioGroupDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.GroupName))
                return BadRequest(new { error = "الاسم مطلوب" });

            var entity = new CommissionRatioGroup
            {
                GroupName = dto.GroupName.Trim(),
                PricingGroupName = dto.PricingGroupName?.Trim(),
                AmountFrom = dto.AmountFrom,
                AmountTo = dto.AmountTo,
                Mobile = dto.Mobile,
                Mtn = dto.Mtn,
                Sabafon = dto.Sabafon,
                Y = dto.Y,
                MobileWholesale = dto.MobileWholesale,
                MtnWholesale = dto.MtnWholesale,
                SabafonWholesale = dto.SabafonWholesale,
                LandlineInternet = dto.LandlineInternet,
                Phone = dto.Phone,
                SabafonSouth = dto.SabafonSouth,
                AdenNet = dto.AdenNet,
                Status = 1
            };
            _db.CommissionRatioGroups.Add(entity);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, id = entity.Id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CommissionRatioGroupDto dto)
        {
            var entity = await _db.CommissionRatioGroups.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return NotFound(new { error = "السجل غير موجود" });
            if (dto == null) return BadRequest(new { error = "بيانات غير صالحة" });

            entity.GroupName = dto.GroupName?.Trim() ?? entity.GroupName;
            entity.PricingGroupName = dto.PricingGroupName?.Trim();
            entity.AmountFrom = dto.AmountFrom;
            entity.AmountTo = dto.AmountTo;
            entity.Mobile = dto.Mobile;
            entity.Mtn = dto.Mtn;
            entity.Sabafon = dto.Sabafon;
            entity.Y = dto.Y;
            entity.MobileWholesale = dto.MobileWholesale;
            entity.MtnWholesale = dto.MtnWholesale;
            entity.SabafonWholesale = dto.SabafonWholesale;
            entity.LandlineInternet = dto.LandlineInternet;
            entity.Phone = dto.Phone;
            entity.SabafonSouth = dto.SabafonSouth;
            entity.AdenNet = dto.AdenNet;
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.CommissionRatioGroups.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return NotFound(new { error = "السجل غير موجود" });
            _db.CommissionRatioGroups.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
    }
}
