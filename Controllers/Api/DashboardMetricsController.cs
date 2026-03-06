using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using Inspinia.Models;
using Microsoft.AspNetCore.SignalR;
using Glory77.Hubs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/dashboard-metrics")]
    [Route("api/v1/dashboard-metrics")]
    public class DashboardMetricsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IAntiforgery _antiforgery;
        private readonly IHubContext<NotificationHub> _notifHub;
        public DashboardMetricsController(ApplicationDbContext db, IAntiforgery antiforgery, IHubContext<NotificationHub> notifHub)
        {
            _db = db;
            _antiforgery = antiforgery;
            _notifHub = notifHub;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var totals = await _db.RechargeOperations
                .Where(r => r.CreatedAt >= today && r.CreatedAt < tomorrow)
                .GroupBy(r => r.ServiceType)
                .Select(g => new { service = g.Key, total = g.Sum(x => x.Amount) })
                .ToListAsync();

            var providersCount = await _db.Providers.CountAsync();

            return Ok(new { totals, providersCount });
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> Transactions([FromQuery] int take = 10, [FromQuery] string? service = null)
        {
            var query = _db.RechargeOperations.AsQueryable();
            if (!string.IsNullOrWhiteSpace(service))
            {
                query = query.Where(r => r.ServiceType.Contains(service));
            }

            var list = await query
                .OrderByDescending(r => r.CreatedAt)
                .Take(Math.Max(1, Math.Min(take, 50)))
                .Select(r => new
                {
                    id = r.Id,
                    reference = r.ReferenceNumber,
                    service = r.ServiceType,
                    amount = r.Amount,
                    currency = r.Currency,
                    createdAt = r.CreatedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("flow")]
        public async Task<IActionResult> Flow()
        {
            var since = DateTime.UtcNow.AddHours(-24);
            var data = await _db.LiveOperations
                .Where(o => o.CreatedAt >= since)
                .GroupBy(o => o.Status)
                .Select(g => new { status = g.Key, count = g.Count() })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("water/summary")]
        public async Task<IActionResult> WaterSummary()
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var consumptionAmount = await _db.RechargeOperations
                .Where(r => r.CreatedAt >= today && r.CreatedAt < tomorrow)
                .Where(r => (r.ServiceType ?? "").ToLower().Contains("water") || (r.ServiceType ?? "").Contains("ماء") || (r.ServiceType ?? "").Contains("مياه"))
                .SumAsync(r => (decimal?)r.Amount) ?? 0m;

            var avgResponse = await _db.SystemConnections
                .Where(s => (s.ProviderType ?? "").ToLower().Contains("water") || (s.SystemName ?? "").Contains("مياه"))
                .Select(s => (int?)s.ResponseTime)
                .AverageAsync() ?? 0;

            var leaksCount = await _db.LiveOperations
                .Where(o => o.CreatedAt >= today && o.CreatedAt < tomorrow)
                .Where(o => (o.ServiceName ?? "").ToLower().Contains("water") || (o.ServiceName ?? "").Contains("ماء") || (o.ServiceName ?? "").Contains("مياه"))
                .Where(o => (o.Status ?? "").ToLower().Contains("error") || (o.Status ?? "").Contains("خطأ") || (o.Status ?? "").Contains("تحذير"))
                .CountAsync();

            var activePanelsCount = await _db.SystemConnections
                .Where(s => (s.ProviderType ?? "").ToLower().Contains("water") || (s.SystemName ?? "").Contains("مياه"))
                .Where(s => (s.ConnectionStatus ?? "").ToLower().Contains("connected") || (s.ConnectionStatus ?? "").ToLower().Contains("active") || (s.ConnectionStatus ?? "").Contains("نشط"))
                .CountAsync();

            return Ok(new {
                consumption = consumptionAmount,
                pressurePsi = Math.Round(avgResponse / 10.0, 1),
                leaksCount,
                activePanelsCount
            });
        }

        [HttpGet("water/panels")]
        public async Task<IActionResult> WaterPanels([FromQuery] int take = 5)
        {
            var list = await _db.SystemConnections
                .Where(s => (s.ProviderType ?? "").ToLower().Contains("water") || (s.SystemName ?? "").Contains("مياه"))
                .OrderByDescending(s => s.LastCheck ?? s.ConnectionTime ?? s.CreatedAt)
                .Take(Math.Max(1, Math.Min(take, 50)))
                .Select(s => new {
                    id = s.Id,
                    panel = s.SystemName,
                    status = s.ConnectionStatus,
                    ip = "-",
                    lastUpdate = s.LastCheck ?? s.ConnectionTime ?? s.CreatedAt
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("water/alerts")]
        public async Task<IActionResult> WaterAlerts([FromQuery] int take = 5)
        {
            var list = await _db.LiveOperations
                .Where(o => (o.ServiceName ?? "").ToLower().Contains("water") || (o.ServiceName ?? "").Contains("ماء") || (o.ServiceName ?? "").Contains("مياه"))
                .OrderByDescending(o => o.CreatedAt)
                .Take(Math.Max(1, Math.Min(take, 50)))
                .Select(o => new {
                    time = o.CreatedAt,
                    panel = o.RobotCode,
                    type = o.Status,
                    description = o.ServiceName,
                    state = o.Status
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost("water/alert")]
        public async Task<IActionResult> CreateWaterAlert([FromBody] WaterAlertDto dto)
        {
            var op = new LiveOperation
            {
                ServiceName = dto.ServiceName ?? "مياه",
                Phone = dto.Phone,
                Amount = dto.Amount,
                Status = dto.Status ?? "warning",
                Provider = dto.Provider,
                RobotCode = dto.PanelCode,
                CreatedAt = DateTime.UtcNow
            };
            _db.LiveOperations.Add(op);
            await _db.SaveChangesAsync();
            return Ok(new { id = op.Id });
        }

        [HttpPost("water/panel-status")]
        public async Task<IActionResult> UpdateWaterPanel([FromBody] WaterPanelStatusDto dto)
        {
            var name = dto.SystemName ?? dto.PanelCode ?? "WaterPanel";
            var existing = await _db.SystemConnections
                .FirstOrDefaultAsync(s => s.SystemName == name);
            if (existing == null)
            {
                existing = new SystemConnection
                {
                    SystemName = name,
                    ProviderType = "water",
                    CreatedAt = DateTime.UtcNow
                };
                _db.SystemConnections.Add(existing);
            }
            existing.ConnectionStatus = dto.ConnectionStatus ?? existing.ConnectionStatus;
            existing.ResponseTime = dto.ResponseTime > 0 ? dto.ResponseTime : existing.ResponseTime;
            existing.LastCheck = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(new { id = existing.Id });
        }

        [HttpGet("data-items")]
        public async Task<IActionResult> DataItems([FromQuery] string? service = null,
                                                   [FromQuery] string? customer = null,
                                                   [FromQuery] string? readiness = null,
                                                   [FromQuery] string? review = null,
                                                   [FromQuery] DateTime? dateFrom = null,
                                                   [FromQuery] DateTime? dateTo = null,
                                                   [FromQuery] string? phoneNumber = null,
                                                   [FromQuery] int? limit = 100)
        {
            var q = _db.DataItems.AsQueryable();
            if (!string.IsNullOrEmpty(service)) q = q.Where(d => d.Service.Contains(service));
            if (!string.IsNullOrEmpty(customer)) q = q.Where(d => d.Customer.Contains(customer));
            if (!string.IsNullOrEmpty(readiness)) q = q.Where(d => d.Readiness == readiness);
            if (!string.IsNullOrEmpty(review)) q = q.Where(d => d.Review == review);
            if (dateFrom.HasValue) q = q.Where(d => d.SubmissionDate >= dateFrom.Value);
            if (dateTo.HasValue) q = q.Where(d => d.SubmissionDate <= dateTo.Value);
            if (!string.IsNullOrEmpty(phoneNumber)) q = q.Where(d => d.PhoneNumber.Contains(phoneNumber));
            var take = Math.Max(1, Math.Min(limit ?? 100, 500));
            var list = await q.OrderByDescending(d => d.SubmissionDate)
                .Take(take)
                .Select(d => new DataItemDto
                {
                    id = d.Id,
                    service = d.Service,
                    device = d.Device,
                    card = d.Card,
                    executionLink = d.ExecutionLink,
                    phoneNumber = d.PhoneNumber,
                    simOrDevice = d.SimOrDevice,
                    submissionDate = d.SubmissionDate,
                    review = d.Review,
                    readiness = d.Readiness,
                    customer = d.Customer,
                    processPrice = d.ProcessPrice,
                    actualPrice = d.ActualPrice,
                    additionalAmount = d.AdditionalAmount,
                    cost = d.Cost,
                    currency = d.Currency,
                    customerNumber = d.CustomerNumber
                })
                .ToListAsync();
            return Ok(new { success = true, data = list, count = list.Count });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("data-items")]
        public async Task<IActionResult> CreateDataItem([FromBody] DataItemInputDto dto)
        {
            await _antiforgery.ValidateRequestAsync(HttpContext);
            if (dto == null) return BadRequest(new { success = false });
            var entity = new DataItem
            {
                Service = dto.service,
                Device = dto.device,
                Card = dto.card,
                ExecutionLink = dto.executionLink,
                PhoneNumber = dto.phoneNumber,
                SimOrDevice = dto.simOrDevice,
                SubmissionDate = dto.submissionDate ?? DateTime.UtcNow,
                Review = dto.review,
                Readiness = dto.readiness,
                Customer = dto.customer,
                ProcessPrice = dto.processPrice ?? 0m,
                ActualPrice = dto.actualPrice ?? 0m,
                AdditionalAmount = dto.additionalAmount ?? 0m,
                Cost = dto.cost ?? 0m,
                Currency = dto.currency,
                CustomerNumber = dto.customerNumber,
                Name = dto.name,
                Description = dto.description,
                Category = dto.category,
                Status = dto.status,
                Notes = dto.notes,
                CreatedDate = DateTime.UtcNow
            };
            _db.DataItems.Add(entity);
            await _db.SaveChangesAsync();
            await _notifHub.Clients.All.SendAsync("DataItemsUpdated");
            return Ok(new { success = true, id = entity.Id });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("data-items/{id}")]
        public async Task<IActionResult> UpdateDataItem(int id, [FromBody] DataItemInputDto dto)
        {
            await _antiforgery.ValidateRequestAsync(HttpContext);
            var item = await _db.DataItems.FindAsync(id);
            if (item == null) return NotFound(new { success = false });
            item.Service = dto.service;
            item.Device = dto.device;
            item.Card = dto.card;
            item.ExecutionLink = dto.executionLink;
            item.PhoneNumber = dto.phoneNumber;
            item.SimOrDevice = dto.simOrDevice;
            item.SubmissionDate = dto.submissionDate ?? item.SubmissionDate;
            item.Review = dto.review;
            item.Readiness = dto.readiness;
            item.Customer = dto.customer;
            item.ProcessPrice = dto.processPrice ?? item.ProcessPrice;
            item.ActualPrice = dto.actualPrice ?? item.ActualPrice;
            item.AdditionalAmount = dto.additionalAmount ?? item.AdditionalAmount;
            item.Cost = dto.cost ?? item.Cost;
            item.Currency = dto.currency;
            item.CustomerNumber = dto.customerNumber;
            item.Name = dto.name;
            item.Description = dto.description;
            item.Category = dto.category;
            item.Status = dto.status;
            item.Notes = dto.notes;
            await _db.SaveChangesAsync();
            await _notifHub.Clients.All.SendAsync("DataItemsUpdated");
            return Ok(new { success = true });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpDelete("data-items/{id}")]
        public async Task<IActionResult> DeleteDataItem(int id)
        {
            await _antiforgery.ValidateRequestAsync(HttpContext);
            var item = await _db.DataItems.FindAsync(id);
            if (item == null) return NotFound(new { success = false });
            _db.DataItems.Remove(item);
            await _db.SaveChangesAsync();
            await _notifHub.Clients.All.SendAsync("DataItemsUpdated");
            return Ok(new { success = true });
        }
    }

    public class WaterAlertDto
    {
        public string? ServiceName { get; set; }
        public string? Phone { get; set; }
        public decimal Amount { get; set; }
        public string? Status { get; set; }
        public string? Provider { get; set; }
        public string? PanelCode { get; set; }
    }

    public class WaterPanelStatusDto
    {
        public string? SystemName { get; set; }
        public string? PanelCode { get; set; }
        public string? ConnectionStatus { get; set; }
        public int ResponseTime { get; set; }
    }

    public class DataItemDto
    {
        public int id { get; set; }
        public string? service { get; set; }
        public string? device { get; set; }
        public string? card { get; set; }
        public string? executionLink { get; set; }
        public string? phoneNumber { get; set; }
        public string? simOrDevice { get; set; }
        public DateTime? submissionDate { get; set; }
        public string? review { get; set; }
        public string? readiness { get; set; }
        public string? customer { get; set; }
        public decimal? processPrice { get; set; }
        public decimal? actualPrice { get; set; }
        public decimal? additionalAmount { get; set; }
        public decimal? cost { get; set; }
        public string? currency { get; set; }
        public string? customerNumber { get; set; }
    }

    public class DataItemInputDto
    {
        public string? service { get; set; }
        public string? device { get; set; }
        public string? card { get; set; }
        public string? executionLink { get; set; }
        public string? phoneNumber { get; set; }
        public string? simOrDevice { get; set; }
        public DateTime? submissionDate { get; set; }
        public string? review { get; set; }
        public string? readiness { get; set; }
        public string? customer { get; set; }
        public decimal? processPrice { get; set; }
        public decimal? actualPrice { get; set; }
        public decimal? additionalAmount { get; set; }
        public decimal? cost { get; set; }
        public string? currency { get; set; }
        public string? customerNumber { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public string? category { get; set; }
        public int status { get; set; }
        public string? notes { get; set; }
    }
}