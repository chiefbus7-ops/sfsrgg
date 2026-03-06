using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;

namespace Inspinia.Controllers
{
    public class TrainingController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TrainingController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var employees = _db.Employees
                .Where(e => e.IsActive)
                .OrderBy(e => e.FullName)
                .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.FullName })
                .ToList();
            ViewBag.Employees = employees;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var items = await _db.Set<EmployeeShiftSchedule>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();
            var result = items.Select(x => new
            {
                id = x.Id,
                employeeId = x.EmployeeId,
                employeeName = _db.Employees.Where(e => e.Id == x.EmployeeId).Select(e => e.FullName).FirstOrDefault(),
                monthlySalary = x.MonthlySalary,
                satShifts = x.SatShifts,
                sunShifts = x.SunShifts,
                monShifts = x.MonShifts,
                tueShifts = x.TueShifts,
                wedShifts = x.WedShifts,
                thuShifts = x.ThuShifts,
                friShifts = x.FriShifts,
                createdAt = x.CreatedAt
            });
            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] EmployeeShiftSchedule input)
        {
            if (input == null || input.EmployeeId <= 0)
                return BadRequest(new { ok = false, message = "الموظف مطلوب" });

            input.CreatedAt = DateTime.UtcNow;
            _db.Set<EmployeeShiftSchedule>().Add(input);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true, id = input.Id });
        }

        [HttpPut]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromBody] EmployeeShiftSchedule input)
        {
            if (input == null || input.Id <= 0)
                return BadRequest(new { ok = false, message = "معرّف غير صالح" });
            var entity = await _db.Set<EmployeeShiftSchedule>().FindAsync(input.Id);
            if (entity == null)
                return NotFound(new { ok = false, message = "غير موجود" });
            entity.EmployeeId = input.EmployeeId;
            entity.MonthlySalary = input.MonthlySalary;
            entity.SatShifts = input.SatShifts;
            entity.SunShifts = input.SunShifts;
            entity.MonShifts = input.MonShifts;
            entity.TueShifts = input.TueShifts;
            entity.WedShifts = input.WedShifts;
            entity.ThuShifts = input.ThuShifts;
            entity.FriShifts = input.FriShifts;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Set<EmployeeShiftSchedule>().FindAsync(id);
            if (entity == null)
                return NotFound(new { ok = false });
            _db.Set<EmployeeShiftSchedule>().Remove(entity);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
