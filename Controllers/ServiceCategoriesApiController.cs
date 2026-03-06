using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Glory77.Data;
using Glory77.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Glory77.Controllers
{
    [Route("api/service-categories")]
    [ApiController]
    public class ServiceCategoriesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ServiceCategoriesApiController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] string? number, [FromQuery] string? category,
            [FromQuery] string? services, [FromQuery] int page = 1, [FromQuery] int pageSize = 30)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var q = _db.ServiceCategories.AsNoTracking()
                .Include(x => x.CategoryServices).ThenInclude(cs => cs.Service)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(number) && long.TryParse(number, out var id))
                q = q.Where(x => x.Id == id);

            if (!string.IsNullOrWhiteSpace(category))
                q = q.Where(x => x.Name.Contains(category));

            if (!string.IsNullOrWhiteSpace(services))
                q = q.Where(x => x.CategoryServices.Any(s => s.Service.Name.Contains(services)));

            var total = await q.CountAsync();

            var data = await q
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    network = x.Network,
                    displayType = x.DisplayType,
                    imagePath = x.ImagePath,
                    iconClass = x.IconClass,
                    iconColor = x.IconColor,
                    iconBgColor = x.IconBgColor,
                    textColor = x.TextColor,
                    textBgColor = x.TextBgColor,
                    services = x.CategoryServices.Select(cs => new { id = cs.ServiceId, name = cs.Service.Name }).ToList()
                })
                .ToListAsync();

            return Ok(new { total, page, pageSize, data });
        }

        [HttpPost]
        [RequestSizeLimit(20_000_000)]
        public async Task<IActionResult> Create([FromForm] CreateCategoryRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Name required");
            if (string.IsNullOrWhiteSpace(req.Network)) return BadRequest("Network required");
            if (req.ServiceIds == null || req.ServiceIds.Count == 0) return BadRequest("At least one service required");

            string? imagePath = null;

            if (string.Equals(req.DisplayType, "image", StringComparison.OrdinalIgnoreCase))
            {
                if (req.Image == null || req.Image.Length == 0) return BadRequest("Image required for display_type=image");

                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "service-categories");
                Directory.CreateDirectory(uploadsDir);

                var ext = Path.GetExtension(req.Image.FileName);
                var fileName = $"{Guid.NewGuid():N}{ext}";
                var fullPath = Path.Combine(uploadsDir, fileName);

                await using (var fs = System.IO.File.Create(fullPath))
                    await req.Image.CopyToAsync(fs);

                imagePath = $"/uploads/service-categories/{fileName}";
            }

            var entity = new ServiceCategory
            {
                Name = req.Name.Trim(),
                Network = req.Network.Trim(),
                DisplayType = string.Equals(req.DisplayType, "image", StringComparison.OrdinalIgnoreCase) ? "image" : "icon",
                ImagePath = imagePath,
                IconClass = req.IconClass,
                IconColor = req.IconColor,
                IconBgColor = req.IconBgColor,
                TextColor = req.TextColor,
                TextBgColor = req.TextBgColor,
                GameNotes = req.GameNotes,
                UpdatedAt = DateTimeOffset.UtcNow,
                CreatedAt = DateTimeOffset.UtcNow
            };

            entity.CategoryServices = req.ServiceIds
                .Distinct()
                .Select(id => new ServiceCategoryService { ServiceId = id })
                .ToList();

            if (req.GameIds?.Count > 0)
            {
                entity.CategoryGames = req.GameIds
                    .Distinct()
                    .Select(id => new ServiceCategoryGame { GameId = id })
                    .ToList();
            }

            _db.ServiceCategories.Add(entity);
            await _db.SaveChangesAsync();

            return Ok(new { id = entity.Id });
        }
    }
}
