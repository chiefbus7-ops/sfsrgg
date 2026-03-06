using System.Linq;
using Glory77.Data;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Glory77.Models;

namespace Glory77.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public PermissionsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("tree")]
        public IActionResult Tree()
        {
            var data = _db.Modules
                .OrderBy(m => m.OrderNo)
                .GroupJoin(
                    _db.Permissions.OrderBy(p => p.Id),
                    m => m.Id,
                    p => p.ModuleId,
                    (m, perms) => new
                    {
                        moduleId = m.Id,
                        moduleName = m.NameAr,
                        permissions = perms.Select(p => new { id = p.Id, name = p.NameAr }).ToList()
                    }
                );
            return Ok(data.ToList());
        }

        [HttpGet]
        public IActionResult Get()
        {
            var data =
                from p in _db.Permissions
                join m in _db.Modules on p.ModuleId equals m.Id
                join a in _db.Actions on p.ActionId equals a.Id
                orderby m.OrderNo, a.Code
                group new { p, m, a } by new { m.Id, m.NameAr } into g
                select new
                {
                    module_id = g.Key.Id,
                    module_name = g.Key.NameAr,
                    permissions = g.Select(x => new
                    {
                        id = x.p.Id,
                        code = x.m.Key + "." + x.a.Code,
                        name = x.a.NameAr
                    }).ToList()
                };

            return Ok(data.ToList());
        }

        [HttpPost("save")]
        public IActionResult Save([FromBody] UserPermissionsSaveDto dto)
        {
            var existing = _db.UserPermissionLinks
                .Where(x => x.UserId == dto.UserId)
                .ToList();

            var selected = dto.PermissionIds?.ToHashSet() ?? new HashSet<int>();

            var toRemove = existing.Where(e => !selected.Contains(e.PermissionId)).ToList();
            if (toRemove.Count > 0)
                _db.UserPermissionLinks.RemoveRange(toRemove);

            foreach (var pid in selected)
            {
                if (!existing.Any(e => e.PermissionId == pid))
                {
                    _db.UserPermissionLinks.Add(new UserPermissionLink
                    {
                        UserId = dto.UserId,
                        PermissionId = pid
                    });
                }
            }

            _db.SaveChanges();
            return Ok(new { success = true });
        }
    }
}
