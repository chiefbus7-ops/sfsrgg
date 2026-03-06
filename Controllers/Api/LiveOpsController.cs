using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/live-ops")]
    public class LiveOpsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public LiveOpsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET api/live-ops?sinceSeconds=10
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int sinceSeconds = 10)
        {
            var since = DateTime.UtcNow.AddSeconds(-Math.Abs(sinceSeconds));
            var ops = await _db.LiveOperations
                .Where(o => o.CreatedAt >= since)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    id = o.Id,
                    service_name = o.ServiceName,
                    phone = o.Phone,
                    amount = o.Amount,
                    status = o.Status,
                    provider = o.Provider,
                    robot_code = o.RobotCode,
                    time = o.CreatedAt
                })
                .ToListAsync();
            return Ok(ops);
        }

        // POST api/live-ops
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LiveOperationDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.ServiceName))
                return BadRequest(new { error = "بيانات غير صالحة" });

            var op = new LiveOperation
            {
                ServiceName = dto.ServiceName.Trim(),
                Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
                Amount = dto.Amount,
                Status = string.IsNullOrWhiteSpace(dto.Status) ? "pending" : dto.Status.Trim(),
                Provider = string.IsNullOrWhiteSpace(dto.Provider) ? null : dto.Provider.Trim(),
                RobotCode = string.IsNullOrWhiteSpace(dto.RobotCode) ? null : dto.RobotCode.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _db.LiveOperations.Add(op);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = op.Id,
                service_name = op.ServiceName,
                phone = op.Phone,
                amount = op.Amount,
                status = op.Status,
                provider = op.Provider,
                robot_code = op.RobotCode,
                time = op.CreatedAt
            });
        }

        public class LiveOperationDto
        {
            public string ServiceName { get; set; } = string.Empty;
            public string? Phone { get; set; }
            public decimal Amount { get; set; }
            public string? Status { get; set; }
            public string? Provider { get; set; }
            public string? RobotCode { get; set; }
        }
    }
}