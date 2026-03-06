using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/employee-devices")]
    [Authorize]
    public class EmployeeDevicesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public EmployeeDevicesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("Employees")]
        public async Task<IActionResult> Employees()
        {
            var data = await _db.Employees
                .Where(e => e.IsActive && !e.IsDeleted)
                .OrderByDescending(e => e.Id)
                .Select(e => new { id = e.Id, name = e.FullName })
                .ToListAsync();
            return Ok(new { success = true, items = data });
        }

        [HttpGet("List")]
        public async Task<IActionResult> List(
            [FromQuery] long? id,
            [FromQuery] string employee = null,
            [FromQuery] string deviceNumber = null,
            [FromQuery] string byEmployeeNumber = null,
            [FromQuery] DateTime? dateFrom = null,
            [FromQuery] DateTime? dateTo = null,
            [FromQuery] string employeeNumber = null,
            [FromQuery] string customerId = null,
            [FromQuery] string customerName = null,
            [FromQuery] string employeeId = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 30)
        {
            var q = _db.EmployeeDevices.AsQueryable();

            if (id.HasValue) q = q.Where(x => x.Id == id.Value);
            if (!string.IsNullOrWhiteSpace(employee))
            {
                var empFilter = employee.Trim();
                q = q.Where(x => x.EmployeeId.ToString() == empFilter);
            }
            if (!string.IsNullOrWhiteSpace(customerId))
            {
                var cid = customerId.Trim();
                q = q.Where(x => x.EmployeeId.ToString().Contains(cid));
            }
            if (!string.IsNullOrWhiteSpace(customerName))
            {
                var cn = customerName.Trim();
                q = q.Where(x => (x.EmployeeName ?? "").Contains(cn));
            }
            if (!string.IsNullOrWhiteSpace(deviceNumber))
            {
                var dv = deviceNumber.Trim();
                q = q.Where(x => x.DeviceNumber.Contains(dv));
            }
            if (!string.IsNullOrWhiteSpace(byEmployeeNumber))
            {
                var by = byEmployeeNumber.Trim();
                q = q.Where(x => x.CreatedByEmployeeId != null && x.CreatedByEmployeeId.Value.ToString().Contains(by));
            }
            if (!string.IsNullOrWhiteSpace(employeeNumber))
            {
                var en = employeeNumber.Trim();
                q = q.Where(x => x.EmployeeId.ToString().Contains(en));
            }
            if (!string.IsNullOrWhiteSpace(employeeId))
            {
                var eid = employeeId.Trim();
                q = q.Where(x => x.CreatedByEmployeeId != null && x.CreatedByEmployeeId.Value.ToString().Contains(eid));
            }
            if (dateFrom.HasValue) q = q.Where(x => x.CreatedAtUtc >= dateFrom.Value);
            if (dateTo.HasValue) q = q.Where(x => x.CreatedAtUtc <= dateTo.Value);

            var total = await q.CountAsync();
            var items = await q
                .OrderByDescending(x => x.Id)
                .Skip(Math.Max(0, (page - 1) * pageSize))
                .Take(pageSize)
                .Select(x => new
                {
                    id = x.Id,
                    customerId = x.EmployeeId,
                    customerName = x.EmployeeName,
                    deviceNumber = x.DeviceNumber,
                    employeeId = x.CreatedByEmployeeId,
                    createdAtUtc = x.CreatedAtUtc,
                    createdAtIso = DateTime.SpecifyKind(x.CreatedAtUtc, DateTimeKind.Utc).ToString("o")
                })
                .ToListAsync();

            return Ok(new { success = true, totalCount = total, items });
        }

        public class CreateEmployeeDeviceDto
        {
            public long EmployeeId { get; set; } // backward compatibility
            public long? CustomerId { get; set; } // preferred for customer devices
            public string DeviceNumber { get; set; }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDeviceDto dto)
        {
            var effectiveCustomerId = (dto?.CustomerId.HasValue == true && dto.CustomerId.Value > 0)
                ? dto.CustomerId.Value
                : (dto != null ? dto.EmployeeId : 0);
            if (dto == null || effectiveCustomerId <= 0 || string.IsNullOrWhiteSpace(dto.DeviceNumber))
                return BadRequest(new { success = false, message = "invalid" });

            var exists = await _db.EmployeeDevices.AnyAsync(x => x.EmployeeId == effectiveCustomerId && x.DeviceNumber == dto.DeviceNumber);
            if (exists)
                return Conflict(new { success = false, message = "duplicate" });

            long? createdBy = null;
            var entity = new Glory77.Models.EmployeeDevice
            {
                EmployeeId = effectiveCustomerId,
                DeviceNumber = dto.DeviceNumber.Trim(),
                CreatedByEmployeeId = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.EmployeeDevices.Add(entity);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, id = entity.Id });
        }

        [HttpDelete("Delete/{id:long}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var entity = await _db.EmployeeDevices.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return NotFound(new { success = false });
            _db.EmployeeDevices.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }

        public class DeleteBulkDto
        {
            public long[] Ids { get; set; } = Array.Empty<long>();
        }

        [HttpPost("DeleteBulk")]
        public async Task<IActionResult> DeleteBulk([FromBody] DeleteBulkDto dto)
        {
            var ids = (dto?.Ids ?? Array.Empty<long>()).Where(x => x > 0).Distinct().ToArray();
            if (ids.Length == 0) return BadRequest(new { success = false, message = "no_ids" });
            var entities = await _db.EmployeeDevices.Where(x => ids.Contains(x.Id)).ToListAsync();
            if (entities.Count == 0) return NotFound(new { success = false, message = "not_found" });
            _db.EmployeeDevices.RemoveRange(entities);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, deleted = entities.Count });
        }

        [HttpDelete("DeleteAll")]
        public async Task<IActionResult> DeleteAll()
        {
            var all = await _db.EmployeeDevices.ToListAsync();
            if (all.Count == 0) return Ok(new { success = true, deleted = 0 });
            _db.EmployeeDevices.RemoveRange(all);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, deleted = all.Count });
        }
    }
}
