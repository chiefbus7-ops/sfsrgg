using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using System.Linq;
using ASP.Net_Core_MVC.Full.Models;
using System;
using System.Globalization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class EmployeeReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public EmployeeReportsController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("PrintReport")]
        public IActionResult PrintReport(string? date, string? number, string? name, string? phone, string? username, string? status, int? limit)
        {
            var query = _db.Employees.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
            {
                var isActive = string.Equals(status, "فعال", StringComparison.OrdinalIgnoreCase);
                query = query.Where(e => e.IsActive == isActive);
            }
            if (!string.IsNullOrWhiteSpace(number) && long.TryParse(number, out var num))
                query = query.Where(e => e.Id == num);
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(e => e.FullName.Contains(name));
            if (!string.IsNullOrWhiteSpace(phone))
                query = query.Where(e => e.PhoneNumber.Contains(phone));
            if (!string.IsNullOrWhiteSpace(username))
                query = query.Where(e => (e.Username ?? "").Contains(username));
            if (!string.IsNullOrWhiteSpace(date) &&
                DateTime.TryParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                query = query.Where(e => e.CreatedAt.Date == d.Date);

            var rowsQuery = query
                .OrderByDescending(e => e.Id)
                .Select(e => new
                {
                    id = e.Id,
                    name = e.FullName,
                    phone = e.PhoneNumber,
                    username = e.Username,
                    status = e.IsActive ? "فعال" : "غير فعال",
                    createdAt = e.CreatedAt.ToString("dd/MM/yyyy"),
                    account = e.AccountName,
                    lastLogin = e.LastLoginAt.HasValue ? e.LastLoginAt.Value.ToString("dd/MM/yyyy HH:mm") : ""
                });
            var rows = (limit.HasValue && limit.Value > 0 ? rowsQuery.Take(limit.Value) : rowsQuery).ToList();
            return Json(new { printedAt = DateTime.Now.ToString("HH:mm:ss , dd/MM/yyyy"), filters = new { date, number, name, phone, username, status, limit }, rows });
        }
    }
}
