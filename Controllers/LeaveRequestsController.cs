using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Inspinia.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    [Authorize]
    public class LeaveRequestsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public LeaveRequestsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: LeaveRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _db.LeaveRequests
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            var viewModel = new LeaveRequestsIndexVm
            {
                LeaveRequests = requests
            };

            return View(viewModel);
        }

        // GET: LeaveRequests/List
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var requests = await _db.LeaveRequests
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Json(requests);
        }

        // POST: LeaveRequests/Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeaveRequest input)
        {
            if (input == null || input.EmployeeId <= 0)
                return BadRequest(new { ok = false, message = "بيانات غير صحيحة" });

            input.CreatedAt = DateTime.UtcNow;
            input.CreatedBy = User?.Identity?.Name ?? "system";
            input.Status = "pending";

            // Calculate total hours from period_hours format (e.g., "1=4,2=3")
            if (!string.IsNullOrEmpty(input.PeriodHours))
            {
                decimal totalHours = 0;
                var periods = input.PeriodHours.Split(',');
                foreach (var period in periods)
                {
                    var parts = period.Split('=');
                    if (parts.Length == 2 && decimal.TryParse(parts[1], out decimal hours))
                    {
                        totalHours += hours;
                    }
                }
                input.TotalHours = totalHours;
            }

            // Set days count to 0 for hourly leave
            input.DaysCount = 0;

            _db.LeaveRequests.Add(input);
            await _db.SaveChangesAsync();

            return Ok(new { ok = true, id = input.Id });
        }

        // PUT: LeaveRequests/Edit
        [HttpPut]
        public async Task<IActionResult> Edit([FromBody] LeaveRequest input)
        {
            if (input == null || input.Id <= 0)
                return BadRequest(new { ok = false, message = "Invalid id" });

            var entity = await _db.LeaveRequests.FindAsync(input.Id);
            if (entity == null)
                return NotFound(new { ok = false, message = "Not found" });

            entity.EmployeeId = input.EmployeeId;
            entity.EmployeeName = input.EmployeeName;
            entity.LeaveType = input.LeaveType;
            entity.StartDate = input.StartDate;
            entity.EndDate = input.EndDate;
            entity.PeriodHours = input.PeriodHours;
            
            // Calculate total hours from period_hours format
            if (!string.IsNullOrEmpty(input.PeriodHours))
            {
                decimal totalHours = 0;
                var periods = input.PeriodHours.Split(',');
                foreach (var period in periods)
                {
                    var parts = period.Split('=');
                    if (parts.Length == 2 && decimal.TryParse(parts[1], out decimal hours))
                    {
                        totalHours += hours;
                    }
                }
                entity.TotalHours = totalHours;
            }
            
            entity.DaysCount = 0;
            entity.Reason = input.Reason;
            entity.Notes = input.Notes;

            await _db.SaveChangesAsync();

            return Ok(new { ok = true });
        }

        // PUT: LeaveRequests/Approve
        [HttpPut]
        public async Task<IActionResult> Approve([FromBody] dynamic data)
        {
            int id = data.id;
            var entity = await _db.LeaveRequests.FindAsync(id);
            if (entity == null)
                return NotFound(new { ok = false, message = "Not found" });

            entity.Status = "approved";
            entity.ApprovedBy = User?.Identity?.Name ?? "system";
            entity.ApprovalDate = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(new { ok = true });
        }

        // PUT: LeaveRequests/Reject
        [HttpPut]
        public async Task<IActionResult> Reject([FromBody] dynamic data)
        {
            int id = data.id;
            string reason = data.reason;
            
            var entity = await _db.LeaveRequests.FindAsync(id);
            if (entity == null)
                return NotFound(new { ok = false, message = "Not found" });

            entity.Status = "rejected";
            entity.ApprovedBy = User?.Identity?.Name ?? "system";
            entity.ApprovalDate = DateTime.UtcNow;
            entity.RejectionReason = reason;

            await _db.SaveChangesAsync();

            return Ok(new { ok = true });
        }

        // DELETE: LeaveRequests/Delete
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.LeaveRequests.FindAsync(id);
            if (entity == null)
                return NotFound(new { ok = false });

            _db.LeaveRequests.Remove(entity);
            await _db.SaveChangesAsync();

            return Ok(new { ok = true });
        }
    }
}
