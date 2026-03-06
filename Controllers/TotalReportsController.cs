using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using System.Linq;
using System;
using System.Globalization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class TotalReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TotalReportsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("PrintReport")]
        public IActionResult PrintReport(string? fromDate, string? toDate, string? status)
        {
            var query = _context.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
            if (DateTime.TryParseExact(fromDate ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fd))
                query = query.Where(x => x.CreatedAt.Date >= fd.Date);
            if (DateTime.TryParseExact(toDate ?? "", "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var td))
                query = query.Where(x => x.CreatedAt.Date <= td.Date);

            var totalCount = query.Count();
            var activeCount = query.Count(x => x.Status == "فعال");
            var totalBalance = query.Sum(x => x.Balance);

            var byCurrency = query.GroupBy(x => x.Currency)
                .Select(g => new
                {
                    currency = g.Key,
                    count = g.Count(),
                    balance = g.Sum(x => x.Balance)
                })
                .OrderByDescending(x => x.balance)
                .ToList();

            return Json(new
            {
                printedAt = DateTime.Now.ToString("HH:mm:ss , dd/MM/yyyy"),
                filters = new { fromDate, toDate, status },
                metrics = new { totalCount, activeCount, totalBalance },
                byCurrency
            });
        }
    }
}
