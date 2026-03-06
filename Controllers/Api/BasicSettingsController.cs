using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasicSettingsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public BasicSettingsController(ApplicationDbContext db) => _db = db;

        [HttpGet("List")]
        public IActionResult List()
        {
            try
            {
                var basic = _db.BasicSettings.AsNoTracking().FirstOrDefault();
                if (basic == null)
                {
                    basic = new BasicSetting
                    {
                        DefaultCurrency = "YER",
                        SmsNotificationServices = "",
                        TransferBetweenAccountsNumber = "",
                        CommissionsAddedByAdminNumber = "",
                        ExchangeFundAccountNumber = "",
                        FullCardsSalesClientAccountNumber = "",
                        SmsPaymentNumbers = "",
                        AlkareemDirectAccountNumbers = "",
                        AlkareemNorthAccountNumbers = "",
                        AlkareemSouthAccountNumbers = "",
                        WhatsappNumbers = ""
                    };
                }
                var item = new
                {
                    id = basic.Id,
                    feederName = basic.FeederName ?? "",
                    feederPhone = basic.FeederPhone ?? "",
                    defaultCurrency = basic.DefaultCurrency ?? "",
                    smsPaymentWaitingMinutes = basic.SmsPaymentWaitingMinutes ?? 0,
                    additionalAmountForSmsPayment = basic.AdditionalAmountForSmsPayment ?? 0,
                    providerAmountType = basic.ProviderAmountType ?? "",
                    webAppUrl = basic.WebAppUrl ?? "",
                    updatedAt = basic.UpdatedAtUtc
                };
                return Ok(new { total = 1, items = new[] { item } });
            }
            catch
            {
                return Ok(new { total = 0, items = Array.Empty<object>() });
            }
        }

        public class DeleteRequest
        {
            public int[]? ids { get; set; }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteRequest request)
        {
            if (request?.ids == null || request.ids.Length == 0)
                return BadRequest(new { success = false, message = "لم يتم استلام معرفات للحذف" });

            var ids = request.ids.Distinct().ToArray();
            var entities = await _db.BasicSettings.Where(x => ids.Contains(x.Id)).ToListAsync();

            if (entities.Count == 0)
                return Ok(new { success = true, deleted = 0 });

            _db.BasicSettings.RemoveRange(entities);
            await _db.SaveChangesAsync();

            return Ok(new { success = true, deleted = entities.Count });
        }
    }
}
