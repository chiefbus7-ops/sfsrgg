using Microsoft.AspNetCore.Mvc;
using Glory77.Data;
using System.Linq;

namespace Inspinia.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/customers
        [HttpGet]
        public IActionResult GetCustomers([FromQuery] string term = "")
        {
            var query = _context.Customers
                .AsQueryable()
                .Where(c => c.Status == "فعال");

            if (!string.IsNullOrWhiteSpace(term))
            {
                var t = term.Trim();
                query = query.Where(c => c.Name.Contains(t) || c.StoreName.Contains(t));
            }

            var customers = query
                .Select(c => new { id = c.Id, name = (c.Name ?? "").Trim() })
                .Distinct()
                .OrderBy(c => c.name)
                .ToList();

            return Ok(customers);
        }
    }
}
