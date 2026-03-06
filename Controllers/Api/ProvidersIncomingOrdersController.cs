using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers.Api
{
    [ApiController]
    [Route("api/providers-incoming-orders")]
    public class ProvidersIncomingOrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ProvidersIncomingOrdersController(ApplicationDbContext db)
        {
            _db = db;
        }
        
        public class IncomingOrderDto
        {
            public long Id { get; set; }
            public string Number { get; set; } = "";
            public string Provider { get; set; } = "";
            public decimal Amount { get; set; }
            public string ExchangeCompany { get; set; } = "";
            public string Sender { get; set; } = "";
            public string SenderMobile { get; set; } = "";
            public string Recipient { get; set; } = "";
            public string RecipientMobile { get; set; } = "";
            public string Note { get; set; } = "";
            public string RemittanceNumber { get; set; } = "";
            public string VoucherNumber { get; set; } = "";
            public string Date { get; set; } = "";
            public string Reply { get; set; } = "";
            public string SystemStatus { get; set; } = "";
            public string ProviderStatus { get; set; } = "";
        }
        
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string number = null,
            [FromQuery] string provider = null,
            [FromQuery] string exchange = null,
            [FromQuery] string remittance = null,
            [FromQuery] string voucher = null
        )
        {
            var q = _db.ProviderIncomingOrders
                .AsNoTracking()
                .Include(x => x.Provider)
                .Include(x => x.RemittanceCompany)
                .AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(number))
                q = q.Where(x => x.Number != null && x.Number.Contains(number));
            if (!string.IsNullOrWhiteSpace(provider))
                q = q.Where(x => x.Provider != null && x.Provider.ProviderName != null && x.Provider.ProviderName.Contains(provider));
            if (!string.IsNullOrWhiteSpace(exchange))
                q = q.Where(x => x.RemittanceCompany != null && x.RemittanceCompany.Name != null && x.RemittanceCompany.Name.Contains(exchange));
            if (!string.IsNullOrWhiteSpace(remittance))
                q = q.Where(x => x.RemittanceNumber != null && x.RemittanceNumber.Contains(remittance));
            if (!string.IsNullOrWhiteSpace(voucher))
                q = q.Where(x => x.VoucherNumber != null && x.VoucherNumber.Contains(voucher));
            
            var data = await q
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new IncomingOrderDto{
                    Id = x.Id,
                    Number = x.Number ?? "",
                    Provider = x.Provider != null ? (x.Provider.ProviderName ?? "") : "",
                    Amount = x.Amount,
                    ExchangeCompany = x.RemittanceCompany != null ? (x.RemittanceCompany.Name ?? "") : "",
                    Sender = x.SenderName ?? "",
                    SenderMobile = x.SenderMobile ?? "",
                    Recipient = x.ReceiverName ?? "",
                    RecipientMobile = x.ReceiverMobile ?? "",
                    Note = x.Note ?? "",
                    RemittanceNumber = x.RemittanceNumber ?? "",
                    VoucherNumber = x.VoucherNumber ?? "",
                    Date = x.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                    Reply = x.Reply ?? "",
                    SystemStatus = x.SystemStatus ?? "",
                    ProviderStatus = x.ProviderStatus ?? ""
                })
                .ToListAsync();
            
            return Ok(new { data });
        }
        
        public class CreateIncomingOrderDto
        {
            public string Number { get; set; }
            public int? ProviderId { get; set; }
            public decimal Amount { get; set; }
            public int? RemittanceCompanyId { get; set; }
            public string SenderName { get; set; }
            public string SenderMobile { get; set; }
            public string ReceiverName { get; set; }
            public string ReceiverMobile { get; set; }
            public string Note { get; set; }
            public string RemittanceNumber { get; set; }
            public string VoucherNumber { get; set; }
            public string Reply { get; set; }
            public string SystemStatus { get; set; }
            public string ProviderStatus { get; set; }
        }
        
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateIncomingOrderDto dto)
        {
            if (dto == null) return BadRequest(new { success = false, message = "بيانات غير صالحة" });
            if (dto.Amount < 0) return BadRequest(new { success = false, message = "المبلغ غير صالح" });
            
            var entity = new ProviderIncomingOrder
            {
                Number = dto.Number,
                ProviderId = dto.ProviderId,
                Amount = dto.Amount,
                RemittanceCompanyId = dto.RemittanceCompanyId,
                SenderName = dto.SenderName,
                SenderMobile = dto.SenderMobile,
                ReceiverName = dto.ReceiverName,
                ReceiverMobile = dto.ReceiverMobile,
                Note = dto.Note,
                RemittanceNumber = dto.RemittanceNumber,
                VoucherNumber = dto.VoucherNumber,
                Reply = dto.Reply,
                SystemStatus = dto.SystemStatus,
                ProviderStatus = dto.ProviderStatus,
                CreatedAt = System.DateTime.UtcNow
            };
            _db.ProviderIncomingOrders.Add(entity);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, id = entity.Id });
        }
    }
}
