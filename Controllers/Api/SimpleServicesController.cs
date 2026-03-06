using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimpleServicesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        
        public SimpleServicesController(ApplicationDbContext db) => _db = db;

        [HttpGet("List")]
        public async Task<IActionResult> List([FromQuery] int pageSize = 1000)
        {
            pageSize = Math.Clamp(pageSize, 1, 5000);

            var data = await _db.Services.AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Id)
                .Take(pageSize)
                .Select(x => new { id = x.Id, name = x.Name })
                .ToListAsync();

            return Ok(new { success = true, data });
        }
    }
}