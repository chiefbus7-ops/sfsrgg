using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Glory77.Controllers.Api
{
    public class NetworkProviderDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? DisplayName { get; set; }
        public bool IsDirect { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }

    [ApiController]
    [Route("api/network-providers")]
    public class NetworkProvidersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public NetworkProvidersController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] bool? active = true)
        {
            var q = _db.NetworkProviders.AsNoTracking();

            if (active.HasValue)
                q = q.Where(x => x.IsActive == active.Value);

            var list = await q
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .Select(x => new NetworkProviderDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    DisplayName = x.DisplayName,
                    IsDirect = x.IsDirect,
                    SortOrder = x.SortOrder,
                    IsActive = x.IsActive
                })
                .ToListAsync();

            return Ok(list);
        }
    }
}
