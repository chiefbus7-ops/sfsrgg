using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;
using System.Linq;

namespace Inspinia.Controllers
{
    [Authorize]
    public class YemenForgePackagesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public YemenForgePackagesController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public IActionResult Get(int id)
        {
            var pkg = _db.YemenForgePackages.Find(id);
            if (pkg == null) return NotFound(new { success = false, message = "غير موجود" });
            return Ok(new { success = true, data = pkg });
        }

        [HttpGet]
        public IActionResult GetData(string? name, decimal? priceMin, decimal? priceMax)
        {
            var q = _db.YemenForgePackages.AsQueryable();
            if (!string.IsNullOrWhiteSpace(name))
            {
                var term = name.Trim();
                q = q.Where(x => x.Name.Contains(term));
            }
            if (priceMin.HasValue) q = q.Where(x => x.Price >= priceMin.Value);
            if (priceMax.HasValue) q = q.Where(x => x.Price <= priceMax.Value);
            var data = q.OrderBy(x => x.Id).ToList();
            return Ok(new { success = true, data });
        }

        [HttpPost]
        public IActionResult Create([FromBody] YemenForgePackage model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Name))
                return BadRequest(new { success = false, message = "بيانات غير صالحة" });
            _db.YemenForgePackages.Add(model);
            _db.SaveChanges();
            return Ok(new { success = true, id = model.Id });
        }

        [HttpPost]
        public IActionResult Edit([FromBody] YemenForgePackage model)
        {
            var existing = _db.YemenForgePackages.Find(model.Id);
            if (existing == null) return NotFound(new { success = false, message = "غير موجود" });
            existing.Name = model.Name;
            existing.Price = model.Price;
            _db.SaveChanges();
            return Ok(new { success = true });
        }

        [HttpPost]
        public IActionResult Delete([FromBody] int id)
        {
            var existing = _db.YemenForgePackages.Find(id);
            if (existing == null) return NotFound(new { success = false, message = "غير موجود" });
            _db.YemenForgePackages.Remove(existing);
            _db.SaveChanges();
            return Ok(new { success = true });
        }
    }
}
