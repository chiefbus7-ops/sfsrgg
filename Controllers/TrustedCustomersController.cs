using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ASP.Net_Core_MVC.Full.Models;
using Glory77.Data;
using Glory77.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Npgsql;

namespace Inspinia.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("TrustedCustomers")]
    public class TrustedCustomersController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TrustedCustomersController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("GetAddModal")]
        public IActionResult GetAddModal(int? id)
        {
            var customers = _db.Customers
                .Where(x => x.Status == "فعال")
                .OrderBy(x => x.Name)
                .Select(x => new TrustedCustomerRowVm
                {
                    Id = x.Id,
                    Name = x.Name,
                    StoreName = x.StoreName
                })
                .ToList();
            
            ViewBag.Customers = customers;

            var model = new TrustedCustomerCreateVm();
            
            if (id.HasValue && id.Value > 0)
            {
                var entity = _db.TrustedCustomers.Find(id.Value);
                if (entity != null)
                {
                    model.Id = entity.Id;
                    model.CustomerId = entity.CustomerId;
                    model.RegNo = entity.RegNo;
                    model.RegType = entity.RegType;
                    model.RegDate = entity.RegDate?.ToString("dd/MM/yyyy");
                    model.RegPlace = entity.RegPlace;
                    model.BirthDate = entity.BirthDate?.ToString("dd/MM/yyyy");
                }
            }

            return PartialView("_TrustedCustomerAddModal", model);
        }

        [HttpGet("GetViewModal")]
        public IActionResult GetViewModal(int id)
        {
            var model = _db.TrustedCustomers
                .Where(tc => tc.Id == id)
                .Join(_db.Customers, tc => tc.CustomerId, c => c.Id, (tc, c) => new TrustedCustomerDetailsVm
                {
                    Id = tc.Id,
                    CustomerId = c.Id,
                    CustomerName = c.Name,
                    RegNo = tc.RegNo,
                    RegType = tc.RegType,
                    RegDate = tc.RegDate.HasValue ? tc.RegDate.Value.ToString("dd/MM/yyyy") : "-",
                    RegPlace = tc.RegPlace,
                    BirthDate = tc.BirthDate.HasValue ? tc.BirthDate.Value.ToString("dd/MM/yyyy") : "-",
                    PicFront = tc.PicFront,
                    PicBack = tc.PicBack,
                    PicSelfie = tc.PicSelfie
                })
                .FirstOrDefault();

            if (model == null) return NotFound();

            return PartialView("_TrustedCustomerViewModal", model);
        }

        [HttpPost("CreateTrustedCustomer")]
        public async System.Threading.Tasks.Task<IActionResult> CreateTrustedCustomer(TrustedCustomerCreateVm model)
        {
            try
            {
                if (model == null)
                    return Json(new { success = false, message = "نموذج الإرسال فارغ" });
                
                if (!ModelState.IsValid)
                    return Json(new { success = false, message = "بيانات غير صحيحة" });
                
                if (model.CustomerId <= 0 || !_db.Customers.Any(x => x.Id == model.CustomerId))
                    return Json(new { success = false, message = "الرجاء اختيار عميل صالح" });
                
                if (string.IsNullOrWhiteSpace(model.RegNo) || string.IsNullOrWhiteSpace(model.RegType))
                    return Json(new { success = false, message = "رقم ونوع البطاقة مطلوبة" });
                
                DateTime? regDate = null;
                DateTime? birthDate = null;
                if (!string.IsNullOrWhiteSpace(model.RegDate))
                {
                    if (DateTime.TryParseExact(model.RegDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                        regDate = DateTime.SpecifyKind(d, DateTimeKind.Utc);
                    else
                        return Json(new { success = false, message = "تنسيق تاريخ الإصدار غير صحيح" });
                }
                if (!string.IsNullOrWhiteSpace(model.BirthDate))
                {
                    if (DateTime.TryParseExact(model.BirthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var b))
                        birthDate = DateTime.SpecifyKind(b, DateTimeKind.Utc);
                    else
                        return Json(new { success = false, message = "تنسيق تاريخ الميلاد غير صحيح" });
                }
                
                var entity = new TrustedCustomer
                {
                    CustomerId = model.CustomerId,
                    RegNo = model.RegNo,
                    RegType = model.RegType,
                    RegDate = regDate,
                    RegPlace = model.RegPlace,
                    BirthDate = birthDate,
                    CreatedAt = DateTime.UtcNow
                };
                
                _db.TrustedCustomers.Add(entity);
                await _db.SaveChangesAsync();
                
                var customerName = await System.Threading.Tasks.Task.Run(() =>
                    _db.Customers.Where(x => x.Id == model.CustomerId)
                                 .Select(x => x.Name)
                                 .FirstOrDefault());
                
                return Json(new
                {
                    success = true,
                    data = new
                    {
                        id = entity.Id,
                        customerName = customerName,
                        regNo = entity.RegNo,
                        regType = entity.RegType,
                        regDate = entity.RegDate?.ToString("dd/MM/yyyy"),
                        regPlace = entity.RegPlace
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = GetDeepMessage(ex) });
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost("CreateTrustedCustomerWithImages")]
        public async System.Threading.Tasks.Task<IActionResult> CreateTrustedCustomerWithImages(
            [FromForm] TrustedCustomerCreateVm model,
            [FromForm] IFormFile pic_front,
            [FromForm] IFormFile pic_back,
            [FromForm] IFormFile pic_selfie)
        {
            try
            {
                var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/jpg" };
                const long maxFileSize = 2 * 1024 * 1024; // 2MB

                void ValidateFile(IFormFile file, string fieldName)
                {
                    if (file == null || file.Length == 0) return;
                    if (!allowedMimeTypes.Contains(file.ContentType.ToLower()))
                        throw new Exception($"نوع الملف {fieldName} غير مسموح. الأنواع المسموحة: JPEG, PNG.");
                    if (file.Length > maxFileSize)
                        throw new Exception($"حجم الملف {fieldName} كبير جداً. الحد الأقصى 2 ميجابايت.");
                }

                ValidateFile(pic_front, "الصورة الأمامية");
                ValidateFile(pic_back, "الصورة الخلفية");
                ValidateFile(pic_selfie, "صورة السيلفي");

                string Upload(IFormFile file)
                {
                    if (file == null || file.Length == 0) return null;
                    var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "trusted-customers");
                    Directory.CreateDirectory(folder);
                    var allowed = new[] { ".jpg", ".jpeg", ".png" };
                    var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                    if (string.IsNullOrEmpty(ext) || !allowed.Contains(ext)) return null;
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var fullPath = Path.Combine(folder, fileName);
                    using var stream = new FileStream(fullPath, FileMode.Create);
                    file.CopyTo(stream);
                    return $"/uploads/trusted-customers/{fileName}";
                }

                if (model == null)
                    return Json(new { success = false, message = "نموذج الإرسال فارغ" });

                if (model.CustomerId <= 0 || !_db.Customers.Any(x => x.Id == model.CustomerId))
                    return Json(new { success = false, message = "الرجاء اختيار عميل صالح" });

                if (string.IsNullOrWhiteSpace(model.RegNo) || string.IsNullOrWhiteSpace(model.RegType))
                    return Json(new { success = false, message = "رقم ونوع البطاقة مطلوبة" });

                DateTime? regDate = null;
                DateTime? birthDate = null;
                if (!string.IsNullOrWhiteSpace(model.RegDate))
                {
                    if (DateTime.TryParseExact(model.RegDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                        regDate = DateTime.SpecifyKind(d, DateTimeKind.Utc);
                    else
                        return Json(new { success = false, message = "تنسيق تاريخ الإصدار غير صحيح" });
                }
                if (!string.IsNullOrWhiteSpace(model.BirthDate))
                {
                    if (DateTime.TryParseExact(model.BirthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var b))
                        birthDate = DateTime.SpecifyKind(b, DateTimeKind.Utc);
                    else
                        return Json(new { success = false, message = "تنسيق تاريخ الميلاد غير صحيح" });
                }

                if (model.Id > 0)
                {
                    var entity = await _db.TrustedCustomers.FindAsync(model.Id);
                    if (entity == null) return NotFound();
                    
                    entity.CustomerId = model.CustomerId;
                    entity.RegNo = model.RegNo;
                    entity.RegType = model.RegType;
                    entity.RegDate = regDate;
                    entity.RegPlace = model.RegPlace;
                    entity.BirthDate = birthDate;
                    var pf = Upload(pic_front);
                    var pb = Upload(pic_back);
                    var ps = Upload(pic_selfie);
                    entity.PicFront = pf ?? entity.PicFront;
                    entity.PicBack = pb ?? entity.PicBack;
                    entity.PicSelfie = ps ?? entity.PicSelfie;
                    
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, id = entity.Id });
                }
                else
                {
                    var entity = new TrustedCustomer
                    {
                        CustomerId = model.CustomerId,
                        RegNo = model.RegNo,
                        RegType = model.RegType,
                        RegDate = regDate,
                        RegPlace = model.RegPlace,
                        BirthDate = birthDate,
                        PicFront = Upload(pic_front),
                        PicBack = Upload(pic_back),
                        PicSelfie = Upload(pic_selfie),
                        CreatedAt = DateTime.UtcNow
                    };
                    _db.TrustedCustomers.Add(entity);
                    await _db.SaveChangesAsync();
                    return Json(new { success = true, id = entity.Id });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = GetDeepMessage(ex) });
            }
        }

 

        [HttpPost("DeleteTrusted")]
        public async System.Threading.Tasks.Task<IActionResult> DeleteTrusted(int id)
        {
            var entity = await _db.TrustedCustomers.FindAsync(id);
            if (entity == null) return NotFound();
            _db.TrustedCustomers.Remove(entity);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var ua = Request.Headers["User-Agent"].ToString();
            var deviceType = DetectDeviceType(ua);

            var vm = new TrustedCustomersIndexVm
            {
                Customers = _db.TrustedCustomers
                    .OrderByDescending(tc => tc.Id)
                    .Join(_db.Customers,
                          tc => tc.CustomerId,
                          c => c.Id,
                          (tc, c) => new TrustedCustomerRowVm
                          {
                              Id = c.Id,
                              TrustedCustomerId = tc.Id,
                              Name = c.Name,
                              RegNo = tc.RegNo,
                              RegType = tc.RegType,
                              RegDate = tc.RegDate.HasValue ? tc.RegDate.Value.ToString("dd/MM/yyyy") : "-",
                              RegPlace = tc.RegPlace,
                              StoreName = c.StoreName,
                              Phone = c.Phone,
                              Address = c.Address,
                              Status = c.Status,
                              AgentName = c.Agent != null ? c.Agent.Name : "",
                              Balance = c.Balance,
                              LoanAmount = c.LoanAmount,
                              InsuranceAmount = c.InsuranceAmount,
                              Connected = c.Connected,
                              Currency = c.Currency,
                              CurrencyName = _db.Currencies
                                  .Where(cu => cu.Code.ToUpper() == ((c.Currency ?? "").Trim().ToUpper()))
                                  .Select(cu => cu.NameAr)
                                  .FirstOrDefault(),
                              DeviceType = c.DeviceType,
                              CreatedAt = c.CreatedAt,
                              PriceGroupName = null,
                              CommissionGroupName = null,
                              AppVersion = null
                          })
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
                bool existsTrusted = false;
                if (conn.State != ConnectionState.Open) conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'trusted_customers');";
                    var result = cmd.ExecuteScalar();
                    if (result is bool b) existsTrusted = b;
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
                return Json(new { success = true, provider, dataSource, port, database, existsTrustedCustomers = existsTrusted, appliedMigrations = applied });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost("Filter")]
        public IActionResult Filter(int? customerId, string? regNo, string? regType, string? createdDate)
        {
            var query = _db.TrustedCustomers
                .Join(_db.Customers,
                      tc => tc.CustomerId,
                      c => c.Id,
                      (tc, c) => new { tc, c })
                .Where(x => x.c.Status == "فعال");

            if (customerId.HasValue && customerId.Value > 0)
                query = query.Where(x => x.c.Id == customerId.Value);

            if (!string.IsNullOrWhiteSpace(regNo))
                query = query.Where(x => x.tc.RegNo.Contains(regNo));

            if (!string.IsNullOrWhiteSpace(regType))
                query = query.Where(x => x.tc.RegType == regType);

            if (!string.IsNullOrWhiteSpace(createdDate) &&
                DateTime.TryParseExact(createdDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            {
                query = query.Where(x => x.tc.CreatedAt.Date == d.Date);
            }

            var result = query
                .OrderByDescending(x => x.tc.Id)
                .Select(x => new TrustedCustomerRowVm
                {
                    Id = x.c.Id,
                    TrustedCustomerId = x.tc.Id,
                    Name = x.c.Name,
                    RegNo = x.tc.RegNo,
                    RegType = x.tc.RegType,
                    RegDate = x.tc.RegDate.HasValue ? x.tc.RegDate.Value.ToString("dd/MM/yyyy") : "-",
                    RegPlace = x.tc.RegPlace,
                    StoreName = x.c.StoreName,
                    Phone = x.c.Phone,
                    Address = x.c.Address,
                    Status = x.c.Status,
                    AgentName = x.c.Agent != null ? x.c.Agent.Name : "",
                    Balance = x.c.Balance,
                    LoanAmount = x.c.LoanAmount,
                    InsuranceAmount = x.c.InsuranceAmount,
                    Connected = x.c.Connected,
                    Currency = x.c.Currency,
                    CurrencyName = _db.Currencies
                        .Where(cu => cu.Code.ToUpper() == ((x.c.Currency ?? "").Trim().ToUpper()))
                        .Select(cu => cu.NameAr)
                        .FirstOrDefault(),
                    DeviceType = x.c.DeviceType,
                    CreatedAt = x.c.CreatedAt,
                    PriceGroupName = null,
                    CommissionGroupName = null,
                    AppVersion = null
                })
                .ToList();

            return PartialView("_TrustedCustomersTableRows", result);
        }

        private static string GetDeepMessage(Exception ex)
        {
            var e = ex;
            while (e.InnerException != null) e = e.InnerException;
            return e.Message;
        }

        [ValidateAntiForgeryToken]
        [HttpPost("Details")]
        public IActionResult Details(int id)
        {
            var x = _db.TrustedCustomers
                .Join(_db.Customers, tc => tc.CustomerId, c => c.Id, (tc, c) => new { tc, c })
                .Where(p => p.tc.Id == id)
                .Select(p => new
                {
                    id = p.tc.Id,
                    customerId = p.c.Id,
                    customerName = p.c.Name,
                    regNo = p.tc.RegNo,
                    regType = p.tc.RegType,
                    regDate = p.tc.RegDate.HasValue ? p.tc.RegDate.Value.ToString("dd/MM/yyyy") : "-",
                    regPlace = p.tc.RegPlace,
                    birthDate = p.tc.BirthDate.HasValue ? p.tc.BirthDate.Value.ToString("dd/MM/yyyy") : "-",
                    picFront = p.tc.PicFront,
                    picBack = p.tc.PicBack,
                    picSelfie = p.tc.PicSelfie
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

        [HttpPost("AddTrusted")]
        [ValidateAntiForgeryToken]
        public async System.Threading.Tasks.Task<IActionResult> AddTrusted([FromBody] AddTrustedCustomerVm vm)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "بيانات غير صحيحة" });

            int? agentId = null;
            if (!string.IsNullOrWhiteSpace(vm.AgentName))
            {
                var agent = await _db.Customers.FirstOrDefaultAsync(c => c.Name == vm.AgentName && c.IsAgent);
                if (agent != null) agentId = agent.Id;
            }

            var entity = new Customer
            {
                Name = vm.Name,
                StoreName = vm.StoreName,
                Phone = vm.Phone,
                Address = vm.Address,
                IsAgent = vm.IsAgent,
                AgentId = agentId,
                Currency = vm.Currency,
                Status = "فعال",
                CreatedAt = DateTime.UtcNow
            };

            _db.Customers.Add(entity);
            await _db.SaveChangesAsync();

            return Json(new { success = true, id = entity.Id });
        }

    }

    public class TrustedCustomerDetailsVm
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string RegNo { get; set; }
        public string RegType { get; set; }
        public string RegDate { get; set; }
        public string RegPlace { get; set; }
        public string BirthDate { get; set; }
        public string PicFront { get; set; }
        public string PicBack { get; set; }
        public string PicSelfie { get; set; }
    }
}
