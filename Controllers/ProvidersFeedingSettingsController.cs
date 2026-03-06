using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Glory77.Data;
using Glory77.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    [Authorize]
    public class ProvidersFeedingSettingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ProvidersFeedingSettingsController(ApplicationDbContext db)
        {
            _db = db;
        }
        
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpGet]
        public async Task<IActionResult> Init()
        {
            try
            {
                var providers = await _db.Providers
                    .AsNoTracking()
                    .OrderBy(p => p.ProviderName)
                    .Select(p => new { id = p.Id, name = p.ProviderName ?? "" })
                    .ToListAsync();
                
                var companies = await _db.RemittanceCompanies
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new { id = c.Id, name = c.Name })
                    .ToListAsync();
                
                var settings = await _db.ProviderFeedingSettings
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync();

                var providerMap = providers.ToDictionary(p => p.id, p => p.name ?? "");
                var companyMap = companies.ToDictionary(c => c.id, c => c.name ?? "");

                var data = settings.Select(x => new
                {
                    id = x.Id,
                    providerId = x.ProviderId,
                    providerName = providerMap.TryGetValue(x.ProviderId, out var pn) ? pn : "",
                    minBalance = x.MinBalance,
                    feedAmount = x.FeedAmount,
                    transferCompanyId = x.TransferCompanyId,
                    transferCompanyName = companyMap.TryGetValue(x.TransferCompanyId, out var cn) ? cn : "",
                    senderName = x.SenderName,
                    senderMobile = x.SenderMobile,
                    receiverName = x.ReceiverName,
                    receiverMobile = x.ReceiverMobile,
                    transferNote = x.TransferNote,
                    clientAccount = x.ClientAccount,
                    notifyAccountNumbers = x.NotifyAccountNumbers,
                    notifyReceiverMobile = x.NotifyReceiverMobile,
                    notifyMyMobile = x.NotifyMyMobile,
                    createdAt = x.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    providerApproval = x.ProviderApproval
                }).ToList();

                return Json(new { success = true, providers, companies, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, providers = Array.Empty<object>(), companies = Array.Empty<object>(), data = Array.Empty<object>() });
            }
        }
        
        public class ProviderFeedingSettingDto
        {
            public int? id { get; set; }
            public int providerId { get; set; }
            public decimal minBalance { get; set; }
            public decimal feedAmount { get; set; }
            public int transferCompanyId { get; set; }
            public string senderName { get; set; } = "";
            public string senderMobile { get; set; } = "";
            public string receiverName { get; set; } = "";
            public string receiverMobile { get; set; } = "";
            public string? transferNote { get; set; }
            public string? clientAccount { get; set; }
            public string? notifyAccountNumbers { get; set; }
            public string? notifyReceiverMobile { get; set; }
            public string? notifyMyMobile { get; set; }
        }
        
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] ProviderFeedingSettingDto dto)
        {
            if (dto == null) return BadRequest(new { success = false, message = "بيانات غير صالحة" });
            if (dto.providerId <= 0 || dto.minBalance <= 0 || dto.feedAmount <= 0 || dto.transferCompanyId <= 0
                || string.IsNullOrWhiteSpace(dto.senderName) || string.IsNullOrWhiteSpace(dto.senderMobile)
                || string.IsNullOrWhiteSpace(dto.receiverName) || string.IsNullOrWhiteSpace(dto.receiverMobile)
                || string.IsNullOrWhiteSpace(dto.transferNote))
            {
                return BadRequest(new { success = false, message = "حقول مطلوبة مفقودة" });
            }
            
            ProviderFeedingSetting entity;
            if (dto.id.HasValue && dto.id.Value > 0)
            {
                entity = await _db.ProviderFeedingSettings.FirstOrDefaultAsync(x => x.Id == dto.id.Value);
                if (entity == null) return NotFound(new { success = false, message = "السجل غير موجود" });
            }
            else
            {
                entity = new ProviderFeedingSetting { CreatedAt = System.DateTime.UtcNow, ProviderApproval = "بانتظار الموافقة" };
                _db.ProviderFeedingSettings.Add(entity);
            }
            
            entity.ProviderId = dto.providerId;
            entity.MinBalance = dto.minBalance;
            entity.FeedAmount = dto.feedAmount;
            entity.TransferCompanyId = dto.transferCompanyId;
            entity.SenderName = dto.senderName;
            entity.SenderMobile = dto.senderMobile;
            entity.ReceiverName = dto.receiverName;
            entity.ReceiverMobile = dto.receiverMobile;
            entity.TransferNote = dto.transferNote;
            entity.ClientAccount = dto.clientAccount;
            entity.NotifyAccountNumbers = dto.notifyAccountNumbers;
            entity.NotifyReceiverMobile = dto.notifyReceiverMobile;
            entity.NotifyMyMobile = dto.notifyMyMobile;
            
            await _db.SaveChangesAsync();
            return Json(new { success = true, id = entity.Id });
        }
        
        public class DeleteDto { public int[] ids { get; set; } = new int[0]; }
        
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] DeleteDto dto)
        {
            if (dto == null || dto.ids == null || dto.ids.Length == 0)
                return BadRequest(new { success = false, message = "لم يتم تحديد سجلات للحذف" });
            
            var items = await _db.ProviderFeedingSettings.Where(x => dto.ids.Contains(x.Id)).ToListAsync();
            if (items.Count == 0) return NotFound(new { success = false, message = "لا توجد سجلات مطابقة" });
            _db.ProviderFeedingSettings.RemoveRange(items);
            await _db.SaveChangesAsync();
            return Json(new { success = true, deleted = items.Count });
        }
    }
}
