using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;
using System.Linq;

namespace Inspinia.Controllers
{
    [Authorize]
    [Route("api/remittance-companies")]
    public class RemittanceCompaniesApiController : Controller
    {
        private readonly ApplicationDbContext _db;
        public RemittanceCompaniesApiController(ApplicationDbContext context)
        {
            _db = context;
        }
        
        [HttpGet("list")]
        public IActionResult List()
        {
            var data = _db.RemittanceCompanies
                .OrderBy(x => x.Id)
                .Select(x => new {
                    id = x.Id,
                    name = x.Name,
                    linkNumber = x.LinkNumber,
                    entity = x.Direction
                })
                .ToList();
            return Json(new { data });
        }
        
        [HttpPost("add")]
        public IActionResult Add([FromBody] RemittanceCompany model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                return BadRequest(new { success = false, message = "اسم الشركة مطلوب" });
            model.CreatedAt = System.DateTime.UtcNow;
            model.IsActive = true;
            _db.RemittanceCompanies.Add(model);
            _db.SaveChanges();
            return Ok(new { success = true, id = model.Id });
        }
        
        [HttpPost("edit/{id}")]
        public IActionResult Edit(int id, [FromBody] RemittanceCompany model)
        {
            var entity = _db.RemittanceCompanies.Find(id);
            if (entity == null) return NotFound(new { success = false });
            entity.Name = model.Name;
            entity.LinkNumber = model.LinkNumber;
            entity.Direction = model.Direction;
            entity.DisableNetwork = model.DisableNetwork;
            entity.LinkCategory = model.LinkCategory;
            entity.NetworkCategory = model.NetworkCategory;
            entity.BindingSide = model.BindingSide;
            _db.SaveChanges();
            return Ok(new { success = true });
        }
        
        [HttpPost("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var entity = _db.RemittanceCompanies.Find(id);
            if (entity == null) return NotFound(new { success = false });
            _db.RemittanceCompanies.Remove(entity);
            _db.SaveChanges();
            return Ok(new { success = true });
        }
    }
}
