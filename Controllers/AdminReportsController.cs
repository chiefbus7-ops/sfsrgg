using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using System.Linq;
using System;
using System.Globalization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class AdminReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminReportsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("PrintReport")]
        public IActionResult PrintReport(string? fromDate, string? toDate, string? status)
        {
            var customers = _context.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) customers = customers.Where(c => (c.Status ?? "") == status);
            if (DateTime.TryParseExact(fromDate ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fd))
                customers = customers.Where(c => c.CreatedAt.Date >= fd.Date);
            if (DateTime.TryParseExact(toDate ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var td))
                customers = customers.Where(c => c.CreatedAt.Date <= td.Date);

            var employees = _context.Employees.AsQueryable();
            var totalEmployees = employees.Count();
            var activeEmployees = employees.Count(e => e.IsActive);

            var totalCustomers = customers.Count();
            var activeCustomers = customers.Count(c => (c.Status ?? "") == "فعال");
            var totalBalance = customers.Sum(c => c.Balance);

            var topAgents = customers
                .Where(c => c.Agent != null)
                .GroupBy(c => c.Agent!.Name)
                .Select(g => new
                {
                    agentName = g.Key,
                    customersCount = g.Count(),
                    balance = g.Sum(x => x.Balance)
                })
                .OrderByDescending(x => x.balance)
                .Take(10)
                .ToList();

            return Json(new
            {
                printedAt = DateTime.Now.ToString("HH:mm:ss , dd/MM/yyyy"),
                filters = new { fromDate, toDate, status },
                metrics = new
                {
                    totalEmployees,
                    activeEmployees,
                    totalCustomers,
                    activeCustomers,
                    totalBalance
                },
                topAgents
            });
        }
    }
}
