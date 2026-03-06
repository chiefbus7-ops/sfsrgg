using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ASP.Net_Core_MVC.Full.Models;
using Inspinia.Services;
using Microsoft.EntityFrameworkCore;

using Glory77.Models;
using Glory77.Data;
using Glory77.Helpers;
namespace Inspinia.Controllers
{
    [Authorize]
    [Route("Employees")]
    public class EmployeesController : Controller
    {
        private readonly PermissionsService _permissionsService;
        private readonly DatabasePermissionsService _databasePermissionsService;
        private readonly ApplicationDbContext _db;
        public class CreateEmployeeApiRequest
        {
            public string FullName { get; set; }
            public string Phone { get; set; }
            public int AccountId { get; set; }
            public List<int> Permissions { get; set; }
        }

        public EmployeesController(PermissionsService permissionsService, DatabasePermissionsService databasePermissionsService, ApplicationDbContext context)
        {
            _permissionsService = permissionsService;
            _databasePermissionsService = databasePermissionsService;
            _db = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            // Retrieve data using the new ViewModel structure
            var vm = new EmployeesIndexVm
            {
                Employees = _db.Employees
                    .Where(e => e.IsActive)
                    .OrderByDescending(e => e.Id)
                    .Select(e => new EmployeeModel
                    {
                        Id = (int)e.Id,
                        FullName = e.FullName,
                        PhoneNumber = e.PhoneNumber ?? string.Empty,
                        AccountId = (int)(e.AccountId ?? 0)
                    }).ToList(),
                
                // تحميل الصلاحيات من الخدمة بدلاً من الكود المباشر لحل مشكلة CS8103
                PermissionCategories = _permissionsService.GetAllPermissions().Select(pc => new ASP.Net_Core_MVC.Full.Models.PermissionCategoryVm
                {
                    Category = pc.Category,
                    Pages = pc.Pages.Select(p => new ASP.Net_Core_MVC.Full.Models.PagePermissionVm
                    {
                        PageKey = p.PageKey,
                        PageTitle = p.PageTitle,
                        Options = p.Options.Select(o => new ASP.Net_Core_MVC.Full.Models.PermissionOptionVm
                        {
                            Key = o.Key,
                            DisplayName = o.DisplayName,
                            IsSelected = o.IsSelected
                        }).ToList()
                    }).ToList()
                }).ToList()
            };

            return View(vm);
        }

        [HttpGet("GetPermissionsForEmployee")]
        public IActionResult GetPermissionsForEmployee(long employeeId)
        {
            var data =
                from p in _db.Permissions
                join m in _db.Modules on p.ModuleId equals m.Id
                join ep in _db.EmployeePermissionLinks.Where(x => x.EmployeeId == employeeId)
                    on p.Id equals ep.PermissionId
                    into epj
                from ep in epj.DefaultIfEmpty()
                group new { p, ep } by new { m.Id, m.NameAr } into g
                select new PermissionGroupDto
                {
                    ModuleId = g.Key.Id,
                    ModuleName = g.Key.NameAr,
                    Permissions = g.Select(x => new PermissionItemDto
                    {
                        PermissionId = x.p.Id,
                        PermissionName = x.p.NameAr,
                        IsChecked = x.ep != null
                    }).ToList()
                };

            return Json(new { success = true, data = data.ToList() });
        }

        [HttpGet("GetEmployees")]
        public IActionResult GetEmployees(bool activeOnly = true)
        {
            var q = _db.Employees.AsNoTracking();
            if (activeOnly)
                q = q.Where(x => x.IsActive);
            var data = q
                .OrderBy(x => x.FullName)
                .Select(x => new { id = x.Id, name = x.FullName })
                .ToList();
            return Json(new { success = true, data });
        }

        /// <summary>
        /// جلب بيانات موظف واحد لعرضها في نافذة المشاهدة
        /// </summary>
        [HttpGet("GetEmployee")]
        public IActionResult GetEmployee(long id)
        {
            var employee = _db.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
                return NotFound(new { success = false, message = "الموظف غير موجود" });

            var accountName = employee.AccountName;
            if (string.IsNullOrEmpty(accountName) && employee.AccountId.HasValue)
            {
                var acc = _db.Accounts.FirstOrDefault(a => a.Id == (int)employee.AccountId.Value);
                accountName = acc?.AccountName;
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    id = employee.Id,
                    fullName = employee.FullName,
                    phoneNumber = employee.PhoneNumber ?? "",
                    accountId = employee.AccountId,
                    accountName = accountName ?? "",
                    isActive = employee.IsActive
                }
            });
        }

        [HttpGet("Details")]
        public IActionResult Details() => View();
        
        [HttpGet("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            var employee = _db.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            var model = new EmployeeModel
            {
                Id = (int)employee.Id,
                FullName = employee.FullName,
                PhoneNumber = employee.PhoneNumber,
                AccountId = (int)(employee.AccountId ?? 0)
            };

            ViewBag.Accounts = _db.Accounts
                .Select(a => new { Id = a.Id, Name = a.AccountName })
                .ToList();
            
            return View(model);
        }
        
        [HttpPost("Edit")]
        public IActionResult Edit(EmployeeModel model)
        {
            if (!ModelState.IsValid)
            {
                 return Json(new { success = false, message = "بيانات غير صالحة" });
            }

            var employee = _db.Employees.FirstOrDefault(e => e.Id == model.Id);
            if (employee == null)
            {
                return Json(new { success = false, message = "الموظف غير موجود" });
            }

            employee.FullName = model.FullName;
            employee.PhoneNumber = model.PhoneNumber;
            employee.AccountId = model.AccountId;
            
            _db.SaveChanges();

            return Json(new { success = true, message = "تم تحديث بيانات الموظف بنجاح" });
        }

        [HttpGet("List")]
        public IActionResult List(
            int draw, int start = 0, int length = 10,
            string id = null, string name = null, string phone = null, string account = null, string status = null)
        {
            var q = _db.Employees.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(id) && int.TryParse(id, out var empId))
                q = q.Where(x => x.Id == empId);
            if (!string.IsNullOrWhiteSpace(name))
                q = q.Where(x => x.FullName.Contains(name));
            if (!string.IsNullOrWhiteSpace(phone))
                q = q.Where(x => x.PhoneNumber.Contains(phone));
            if (!string.IsNullOrWhiteSpace(account))
                q = q.Where(x => (x.AccountId != null ? x.AccountId.ToString() : "").Contains(account));
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status == "فعال") q = q.Where(x => x.IsActive);
                if (status == "غير فعال") q = q.Where(x => !x.IsActive);
            }
            var recordsTotal = _db.Employees.Count();
            var recordsFiltered = q.Count();
            var data = q
                .OrderByDescending(x => x.Id)
                .Skip(start).Take(length)
                .Select(x => new
                {
                    id = x.Id,
                    fullName = x.FullName,
                    phoneNumber = x.PhoneNumber,
                    accountId = x.AccountId,
                    isActive = x.IsActive
                })
                .ToList();
            return Json(new
            {
                draw,
                recordsTotal,
                recordsFiltered,
                data
            });
        }

        [HttpGet("Add")]
        public IActionResult Add() => View();

        [HttpPost("AddEmployee")]
        [HasPermission("employees.add")]
        public IActionResult AddEmployee(EmployeeDto dto)
        {
            var emp = new Employee
            {
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                AccountId = dto.AccountId,
                IsActive = true
            };
            _db.Employees.Add(emp);
            _db.SaveChanges();
            return Json(new { success = true, id = emp.Id });
        }
        
        [HttpPost("/api/employees")]
        public IActionResult CreateEmployeeApi([FromBody] CreateEmployeeApiRequest req)
        {
            using var tx = _db.Database.BeginTransaction();
            var emp = new Employee
            {
                FullName = req.FullName,
                PhoneNumber = req.Phone,
                AccountId = req.AccountId,
                IsActive = true
            };
            _db.Employees.Add(emp);
            _db.SaveChanges();
            var distinctPerms = (req.Permissions ?? new List<int>()).Distinct().ToList();
            if (distinctPerms.Count > 0)
            {
                var links = distinctPerms.Select(pid => new EmployeePermissionLink
                {
                    EmployeeId = emp.Id,
                    PermissionId = pid
                }).ToList();
                _db.EmployeePermissionLinks.AddRange(links);
                _db.SaveChanges();
            }
            tx.Commit();
            return Json(new { success = true, id = emp.Id });
        }
        
        /// <summary>
        /// الحصول على صلاحيات موظف محدد
        /// </summary>
        [HttpGet("GetEmployeePermissions")]
        public IActionResult GetEmployeePermissions(int employeeId)
        {
            var permissions = _databasePermissionsService.GetEmployeePermissions(employeeId);
            var permissionDetails = permissions.Select(ep => new {
                ep.PermissionId,
                ep.Permission.Key,
                ep.Permission.DisplayName,
                ep.Permission.Page.PageKey,
                ep.Permission.Page.PageTitle,
                ep.IsSelected
            }).ToList();
            
            return Json(new { success = true, permissions = permissionDetails });
        }
        
        /// <summary>
        /// تحديث صلاحيات موظف
        /// </summary>
        [HttpPost("UpdateEmployeePermissions")]
        public IActionResult UpdateEmployeePermissions(int employeeId, List<int> permissionIds)
        {
            try
            {
                _databasePermissionsService.UpdateEmployeePermissions(employeeId, permissionIds);
                return Json(new { success = true, message = "تم تحديث الصلاحيات بنجاح" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ أثناء تحديث الصلاحيات: " + ex.Message });
            }
        }
        
        [HttpPost("EditEmployee")]
        [HasPermission("employees.edit")]
        public IActionResult EditEmployee(EmployeeDto dto)
        {
            var emp = _db.Employees.FirstOrDefault(x => x.Id == dto.Id);
            if (emp == null) return Json(new { success = false });
            emp.FullName = dto.FullName;
            emp.PhoneNumber = dto.PhoneNumber;
            emp.AccountId = dto.AccountId;
            _db.SaveChanges();
            return Json(new { success = true });
        }
        
        [HttpPost("DeleteEmployee")]
        [HasPermission("employees.delete")]
        public IActionResult DeleteEmployee(long id)
        {
            var emp = _db.Employees.FirstOrDefault(x => x.Id == id);
            if (emp == null) return Json(new { success = false });
            emp.IsActive = false;
            _db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpPost("SaveEmployeePermissions")]
        public IActionResult SaveEmployeePermissions([FromBody] SavePermissionsDto dto)
        {
            var existing = _db.EmployeePermissionLinks
                .Where(x => x.EmployeeId == dto.EmployeeId)
                .ToList();

            var selectedPermissionIds = dto.Selected.Select(s => s.PermissionId).ToHashSet();

            var toRemove = existing
                .Where(e => !selectedPermissionIds.Contains(e.PermissionId))
                .ToList();

            if (toRemove.Count > 0)
                _db.EmployeePermissionLinks.RemoveRange(toRemove);

            foreach (var pid in selectedPermissionIds)
            {
                if (!existing.Any(e => e.PermissionId == pid))
                {
                    _db.EmployeePermissionLinks.Add(new EmployeePermissionLink
                    {
                        EmployeeId = dto.EmployeeId,
                        PermissionId = pid
                    });
                }
            }

            _db.SaveChanges();
            return Json(new { success = true });
        }
        
        /// <summary>
        /// التحقق من صلاحية موظف
        /// </summary>
        [HttpGet("CheckPermission")]
        public IActionResult CheckPermission(int employeeId, string permissionKey)
        {
            var hasPermission = _databasePermissionsService.HasPermission(employeeId, permissionKey);
            return Json(new { success = true, hasPermission });
        }
        
        /// <summary>
        /// الحصول على جميع الصلاحيات
        /// </summary>
        [HttpGet("GetAllPermissions")]
        public IActionResult GetAllPermissions()
        {
            try
            {
                var permissionCategories = _permissionsService.GetAllPermissions();
                return Json(new { success = true, permissions = permissionCategories });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ أثناء تحميل الصلاحيات: " + ex.Message });
            }
        }
    }
}
