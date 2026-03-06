using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using System.Linq;
using System;
using System.Globalization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class DailyCustomerReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DailyCustomerReportsController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("PrintReport")]
        public IActionResult PrintReport(string? date, string? number, string? name, string? store, string? phone, string? address, string? status, int? limit)
        {
            var query = _context.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
            if (!string.IsNullOrWhiteSpace(number) && int.TryParse(number, out var num)) query = query.Where(x => x.Id == num);
            if (!string.IsNullOrWhiteSpace(name)) query = query.Where(x => x.Name != null && x.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(store)) query = query.Where(x => x.StoreName != null && x.StoreName.Contains(store));
            if (!string.IsNullOrWhiteSpace(phone)) query = query.Where(x => x.Phone != null && x.Phone.Contains(phone));
            if (!string.IsNullOrWhiteSpace(address)) query = query.Where(x => x.Address != null && x.Address.Contains(address));
            if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                query = query.Where(x => x.CreatedAt.Date == d.Date);

            var rowsQuery = query.OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    storeName = x.StoreName,
                    phone = x.Phone,
                    address = x.Address,
                    createdAt = x.CreatedAt.ToString("dd/MM/yyyy"),
                    status = x.Status,
                    agentName = x.Agent != null ? x.Agent.Name : "",
                    connected = x.Connected,
                    currency = x.Currency,
                    balance = x.Balance
                });
            var rows = (limit.HasValue && limit.Value > 0 ? rowsQuery.Take(limit.Value) : rowsQuery).ToList();
            return Json(new { printedAt = DateTime.Now.ToString("HH:mm:ss , dd/MM/yyyy"), filters = new { date, number, name, store, phone, address, status, limit }, rows });
        }
    }
}
