using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using System.Linq;
using System;
using System.Globalization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CommissionPaymentsReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CommissionPaymentsReportsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("PrintReport")]
        public IActionResult PrintReport(string? fromDate, string? toDate, string? customer, string? agent, string? status, string? currency)
        {
            var baseCustomers = _context.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(customer)) baseCustomers = baseCustomers.Where(c => (c.Name ?? "").Contains(customer));
            if (!string.IsNullOrWhiteSpace(agent)) baseCustomers = baseCustomers.Where(c => c.Agent != null && (c.Agent.Name ?? "").Contains(agent));
            if (!string.IsNullOrWhiteSpace(status)) baseCustomers = baseCustomers.Where(c => (c.Status ?? "") == status);
            if (!string.IsNullOrWhiteSpace(currency)) baseCustomers = baseCustomers.Where(c => (c.Currency ?? "") == currency);
            if (DateTime.TryParseExact(fromDate ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fd))
                baseCustomers = baseCustomers.Where(c => c.CreatedAt.Date >= fd.Date);
            if (DateTime.TryParseExact(toDate ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var td))
                baseCustomers = baseCustomers.Where(c => c.CreatedAt.Date <= td.Date);

            var rows = baseCustomers
                .OrderByDescending(c => c.Id)
                .Take(200)
                .Select(c => new
                {
                    id = c.Id,
                    date = c.CreatedAt.ToString("dd/MM/yyyy"),
                    customerName = c.Name,
                    agentName = c.Agent != null ? c.Agent.Name : "",
                    commissionAmount = 0m,
                    status = "مسدد",
                    currency = c.Currency ?? "",
                    reference = "",
                    note = ""
                })
                .ToList();

            return Json(new
            {
                printedAt = DateTime.Now.ToString("HH:mm:ss , dd/MM/yyyy"),
                filters = new { fromDate, toDate, customer, agent, status, currency },
                rows
            });
        }
    }
}
