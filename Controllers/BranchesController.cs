using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP.Net_Core_MVC.Full.Models;
using System.Globalization;
using Npgsql;
using Glory77.Data;
using Glory77.Models;
using System.Data;

namespace Inspinia.Controllers
{
    [Authorize]
    [Route("Branches")]
    public class BranchesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BranchesController(ApplicationDbContext context)
        {
            _db = context;
        }

        [HttpGet("GetAddModal")]
        public IActionResult GetAddModal(int? id)
        {
            var model = new BranchCreateVm();
            
            if (id.HasValue && id.Value > 0)
            {
                var entity = _db.Branches.Find(id.Value);
                if (entity != null)
                {
                    model.Name = entity.Name;
                    model.PhoneNumber = entity.PhoneNumber;
                    model.Address = entity.Address;
                    model.Description = entity.Description;
                    model.ManagerName = entity.ManagerName;
                    model.BankDetails = entity.BankDetails;
                    model.Terms = entity.Terms;
                    model.Instructions = entity.Instructions;
                    model.HeaderRight = entity.HeaderRight;
                    model.HeaderLeft = entity.HeaderLeft;
                }
            }

            return PartialView("_BranchAddModal", model);
        }

        [HttpGet("GetViewModal")]
        public IActionResult GetViewModal(int id)
        {
            var model = _db.Branches
                .Where(b => b.Id == id)
                .Select(b => new BranchDetailsVm
                {
                    Id = b.Id,
                    Name = b.Name,
                    PhoneNumber = b.PhoneNumber,
                    Address = b.Address,
                    Description = b.Description,
                    ManagerName = b.ManagerName,
                    BankDetails = b.BankDetails,
                    Terms = b.Terms,
                    Instructions = b.Instructions,
                    HeaderRight = b.HeaderRight,
                    HeaderLeft = b.HeaderLeft,
                    CreatedAt = b.CreatedAt.ToString("dd/MM/yyyy"),
                    UpdatedAt = b.UpdatedAt.HasValue ? b.UpdatedAt.Value.ToString("dd/MM/yyyy") : "-"
                })
                .FirstOrDefault();

            if (model == null) return NotFound();

            return PartialView("_BranchViewModal", model);
        }

        [HttpPost("CreateBranch")]
        public async System.Threading.Tasks.Task<IActionResult> CreateBranch([FromForm] BranchCreateVm model)
        {
            try
            {
                if (model == null)
                    return Json(new { success = false, message = "نموذج الإرسال فارغ" });
                
                if (!ModelState.IsValid)
                    return Json(new { success = false, message = "بيانات غير صحيحة" });
                
                var entity = new Branch
                {
                    Name = model.Name,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    Description = model.Description,
                    ManagerName = model.ManagerName,
                    BankDetails = model.BankDetails,
                    Terms = model.Terms,
                    Instructions = model.Instructions,
                    HeaderRight = model.HeaderRight,
                    HeaderLeft = model.HeaderLeft,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                
                _db.Branches.Add(entity);
                await _db.SaveChangesAsync();
                
                return Json(new
                {
                    success = true,
                    data = new
                    {
                        id = entity.Id,
                        name = entity.Name,
                        phoneNumber = entity.PhoneNumber,
                        address = entity.Address,
                        managerName = entity.ManagerName
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = GetDeepMessage(ex) });
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost("CreateBranchWithImages")]
        public async System.Threading.Tasks.Task<IActionResult> CreateBranchWithImages(
            [FromForm] BranchCreateVm model,
            [FromForm] string BankInfo,
            [FromForm] string Notes,
            [FromForm] string HeaderRight,
            [FromForm] string HeaderLeft)
        {
            try
            {
                if (model == null)
                    return Json(new { success = false, message = "نموذج الإرسال فارغ" });

                if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.ManagerName))
                    return Json(new { success = false, message = "اسم الفرع واسم المدير مطلوبين" });

                if (model.Id > 0)
                {
                    var entity = await _db.Branches.FindAsync(model.Id);
                    if (entity == null) return NotFound();
                    
                    entity.Name = model.Name;
                    entity.PhoneNumber = model.PhoneNumber;
                    entity.Address = model.Address;
                    entity.Description = !string.IsNullOrEmpty(Notes) ? Notes : model.Description;
                    entity.ManagerName = model.ManagerName;
                    entity.BankDetails = !string.IsNullOrEmpty(BankInfo) ? BankInfo : model.BankDetails;
                    entity.Terms = model.Terms;
                    entity.Instructions = model.Instructions;
                    entity.HeaderRight = !string.IsNullOrEmpty(HeaderRight) ? HeaderRight : model.HeaderRight;
                    entity.HeaderLeft = !string.IsNullOrEmpty(HeaderLeft) ? HeaderLeft : model.HeaderLeft;
                    entity.UpdatedAt = DateTime.UtcNow;
                    
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, id = entity.Id });
                }
                else
                {
                    var entity = new Branch
                    {
                        Name = model.Name,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        Description = !string.IsNullOrEmpty(Notes) ? Notes : model.Description,
                        ManagerName = model.ManagerName,
                        BankDetails = !string.IsNullOrEmpty(BankInfo) ? BankInfo : model.BankDetails,
                        Terms = model.Terms,
                        Instructions = model.Instructions,
                        HeaderRight = !string.IsNullOrEmpty(HeaderRight) ? HeaderRight : model.HeaderRight,
                        HeaderLeft = !string.IsNullOrEmpty(HeaderLeft) ? HeaderLeft : model.HeaderLeft,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };
                    _db.Branches.Add(entity);
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, id = entity.Id });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = GetDeepMessage(ex) });
            }
        }

        private static string GetDeepMessage(Exception ex)
        {
            Exception? cur = ex;
            Npgsql.PostgresException? pg = null;
            while (cur != null)
            {
                if (cur is Npgsql.PostgresException pe) pg = pe;
                if (cur.InnerException == null) break;
                cur = cur.InnerException;
            }
            if (pg != null)
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(pg.MessageText)) parts.Add(pg.MessageText);
                if (!string.IsNullOrWhiteSpace(pg.Detail)) parts.Add(pg.Detail);
                if (!string.IsNullOrWhiteSpace(pg.ConstraintName)) parts.Add(pg.ConstraintName);
                if (!string.IsNullOrWhiteSpace(pg.SqlState)) parts.Add(pg.SqlState);
                if (parts.Count > 0) return string.Join(" - ", parts);
            }
            return cur?.Message ?? ex.Message;
        }

        [HttpPost("DeleteBranch")]
        public async System.Threading.Tasks.Task<IActionResult> DeleteBranch(int id)
        {
            var entity = await _db.Branches.FindAsync(id);
            if (entity == null) return NotFound();
            _db.Branches.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var ua = Request.Headers["User-Agent"].ToString();
            var deviceType = DetectDeviceType(ua);

            var vm = new BranchesIndexVm
            {
                TreeData = _db.Branches
                    .Where(b => b.IsActive)
                    .OrderByDescending(b => b.Id)
                    .Select(b => new
                    {
                        id = b.Id,
                        name = b.Name,
                        phoneNumber = b.PhoneNumber,
                        address = b.Address,
                        managerName = b.ManagerName,
                        createdAt = b.CreatedAt.ToString("dd/MM/yyyy")
                    })
                    .ToList<object>(),
                Branches = _db.Branches
                    .Where(b => b.IsActive)
                    .OrderByDescending(b => b.Id)
                    .ToList()
            };

            return View(vm);
        }
        
        [HttpGet("DbStatus")]
        public IActionResult DbStatus()
        {
            try
            {
                var provider = _db.Database.ProviderName;
                var applied = _db.Database.GetAppliedMigrations().ToList();
                var conn = _db.Database.GetDbConnection();
                bool existsBranches = false;
                if (conn.State != ConnectionState.Open) conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'branches');";
                    var result = cmd.ExecuteScalar();
                    if (result is bool b) existsBranches = b;
                }
                int? port = null;
                string? dataSource = null;
                string? database = null;
                if (conn is NpgsqlConnection npg)
                {
                    port = npg.Port;
                    dataSource = npg.Host;
                    database = npg.Database;
                }
                else
                {
                    dataSource = conn.DataSource;
                    database = conn.Database;
                }
                return Json(new { success = true, provider, dataSource, port, database, existsBranches = existsBranches, appliedMigrations = applied });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost("Filter")]
        public IActionResult Filter(string? name, string? phoneNumber, string? managerName, string? createdDate)
        {
            var query = _db.Branches
                .Where(b => b.IsActive)
                .Select(b => new
                {
                    id = b.Id,
                    name = b.Name,
                    phoneNumber = b.PhoneNumber,
                    address = b.Address,
                    managerName = b.ManagerName,
                    createdAt = b.CreatedAt
                });

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(x => x.name.Contains(name));

            if (!string.IsNullOrWhiteSpace(phoneNumber))
                query = query.Where(x => x.phoneNumber.Contains(phoneNumber));

            if (!string.IsNullOrWhiteSpace(managerName))
                query = query.Where(x => x.managerName.Contains(managerName));

            if (!string.IsNullOrWhiteSpace(createdDate) &&
                DateTime.TryParseExact(createdDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            {
                query = query.Where(x => x.createdAt.Date == d.Date);
            }

            var result = query
                .OrderByDescending(x => x.id)
                .Select(x => new
                {
                    x.id,
                    x.name,
                    x.phoneNumber,
                    x.address,
                    x.managerName,
                    createdAt = x.createdAt.ToString("dd/MM/yyyy")
                })
                .ToList();

            return PartialView("_BranchesTableRows", result);
        }

        [ValidateAntiForgeryToken]
        [HttpPost("Details")]
        public IActionResult Details(int id)
        {
            var x = _db.Branches
                .Where(b => b.Id == id && b.IsActive)
                .Select(b => new
                {
                    id = b.Id,
                    name = b.Name,
                    phoneNumber = b.PhoneNumber,
                    address = b.Address,
                    description = b.Description,
                    managerName = b.ManagerName,
                    bankDetails = b.BankDetails,
                    terms = b.Terms,
                    instructions = b.Instructions,
                    headerRight = b.HeaderRight,
                    headerLeft = b.HeaderLeft,
                    createdAt = b.CreatedAt.ToString("dd/MM/yyyy"),
                    updatedAt = b.UpdatedAt.HasValue ? b.UpdatedAt.Value.ToString("dd/MM/yyyy") : "-"
                })
                .FirstOrDefault();
            if (x == null) return NotFound();
            return Json(x);
        }

        private static DeviceType DetectDeviceType(string ua)
        {
            if (string.IsNullOrWhiteSpace(ua)) return DeviceType.Unknown;
            ua = ua.ToLowerInvariant();
            if (ua.Contains("android") || ua.Contains("iphone") || ua.Contains("ipad") || ua.Contains("mobile")) return DeviceType.Mobile;
            if (ua.Contains("windows") || ua.Contains("macintosh") || ua.Contains("linux")) return DeviceType.Desktop;
            return DeviceType.Unknown;
        }

        [HttpPost("Add")]
        public async System.Threading.Tasks.Task<IActionResult> Add([FromBody] BranchCreateVm vm)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "بيانات غير صحيحة" });

            var entity = new Branch
            {
                Name = vm.Name,
                PhoneNumber = vm.PhoneNumber,
                Address = vm.Address,
                Description = vm.Description,
                ManagerName = vm.ManagerName,
                BankDetails = vm.BankDetails,
                Terms = vm.Terms,
                Instructions = vm.Instructions,
                HeaderRight = vm.HeaderRight,
                HeaderLeft = vm.HeaderLeft,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _db.Branches.Add(entity);
            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost("Edit")]
        public async System.Threading.Tasks.Task<IActionResult> Edit([FromBody] Branch vm)
        {
            var entity = await _db.Branches.FindAsync(vm.Id);
            if (entity == null)
                return Json(new { success = false, message = "غير موجود" });

            entity.Name = vm.Name;
            entity.PhoneNumber = vm.PhoneNumber;
            entity.Address = vm.Address;
            entity.Description = vm.Description;
            entity.ManagerName = vm.ManagerName;
            entity.BankDetails = vm.BankDetails;
            entity.Terms = vm.Terms;
            entity.Instructions = vm.Instructions;
            entity.HeaderRight = vm.HeaderRight;
            entity.HeaderLeft = vm.HeaderLeft;
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost("Delete")]
        public async System.Threading.Tasks.Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Branches.FindAsync(id);
            if (entity == null)
                return Json(new { success = false });

            entity.IsActive = false;
            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }
        
        [ValidateAntiForgeryToken]
        [HttpPost("PrintPreview")]
        public IActionResult PrintPreview(int id)
        {
            var branch = _db.Branches.Find(id);
            if (branch == null) return NotFound();

            var vm = new BranchDetailsVm
            {
                Id = branch.Id,
                Name = branch.Name,
                PhoneNumber = branch.PhoneNumber,
                Address = branch.Address,
                Description = branch.Description,
                ManagerName = branch.ManagerName,
                BankDetails = branch.BankDetails,
                Terms = branch.Terms,
                Instructions = branch.Instructions,
                HeaderRight = branch.HeaderRight,
                HeaderLeft = branch.HeaderLeft,
                CreatedAt = branch.CreatedAt.ToString("dd/MM/yyyy"),
                UpdatedAt = branch.UpdatedAt?.ToString("dd/MM/yyyy") ?? "-"
            };

            return PartialView("_BranchPrintPreviewModal", vm);
        }
        
    }
}