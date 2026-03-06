using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    [Authorize]
    public class HRReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HRReportsController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("HRReports/GetSummary")]
        public async Task<IActionResult> GetSummary(DateTime? dateFrom = null, DateTime? dateTo = null, string employee = null, string status = null)
        {
            var empQuery = _db.Employees.AsNoTracking();
            var totalEmployees = await empQuery.CountAsync();
            var activeEmployees = await empQuery.Where(e => e.IsActive).CountAsync();

            var lr = _db.LeaveRequests.AsNoTracking();
            if (dateFrom.HasValue) lr = lr.Where(x => x.CreatedAt.Date >= dateFrom.Value.Date);
            if (dateTo.HasValue) lr = lr.Where(x => x.CreatedAt.Date <= dateTo.Value.Date);
            if (!string.IsNullOrWhiteSpace(employee)) lr = lr.Where(x => (x.EmployeeName ?? "").Contains(employee));
            if (!string.IsNullOrWhiteSpace(status)) lr = lr.Where(x => (x.Status ?? "") == status);

            var totalLeaves = await lr.CountAsync();
            var pendingLeaves = await lr.Where(x => x.Status == "pending").CountAsync();
            var approvedLeaves = await lr.Where(x => x.Status == "approved").CountAsync();
            var rejectedLeaves = await lr.Where(x => x.Status == "rejected").CountAsync();

            var recentLeaves = await lr
                .OrderByDescending(x => x.CreatedAt)
                .Take(20)
                .Select(x => new
                {
                    id = x.Id,
                    employeeName = x.EmployeeName,
                    startDate = x.StartDate,
                    endDate = x.EndDate,
                    periodHours = x.PeriodHours,
                    totalHours = x.TotalHours,
                    status = x.Status,
                    createdAt = x.CreatedAt,
                    createdBy = x.CreatedBy
                }).ToListAsync();

            return Json(new
            {
                metrics = new
                {
                    totalEmployees,
                    activeEmployees,
                    totalLeaves,
                    pendingLeaves,
                    approvedLeaves,
                    rejectedLeaves
                },
                leaves = recentLeaves
            });
        }
    }
}
