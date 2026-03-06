using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers.Api
{
    [ApiController]
    [Route("api/providers-outgoing-orders")]
    public class ProvidersOutgoingOrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ProvidersOutgoingOrdersController(ApplicationDbContext db)
        {
            _db = db;
        }
        
        public class OutgoingOrderDto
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
            [FromQuery] string remittance = null
        )
        {
            var q = _db.ProviderOutgoingOrders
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
            
            var data = await q
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new OutgoingOrderDto{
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
                    Date = x.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                    Reply = x.Reply ?? "",
                    SystemStatus = x.SystemStatus ?? "",
                    ProviderStatus = x.ProviderStatus ?? ""
                })
                .ToListAsync();
            
            return Ok(new { data });
        }
    }
}
