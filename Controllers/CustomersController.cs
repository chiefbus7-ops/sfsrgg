using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ASP.Net_Core_MVC.Full.Models;
using System.Data;
using System.Text.RegularExpressions;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(ApplicationDbContext context, ILogger<CustomersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                var ua = Request.Headers["User-Agent"].ToString();
                var deviceType = DetectDeviceType(ua);

                var allRows = _context.Customers
                    .AsNoTracking()
                    .Where(x => x.Status == "فعال")
                    .OrderByDescending(x => x.Id)
                    .Select(x => new TrustedCustomerRowVm
                    {
                        Id = x.Id,
                        Name = x.Name,
                        StoreName = x.StoreName,
                        Phone = x.Phone,
                        Address = x.Address,
                        CreatedAt = x.CreatedAt,
                        Status = x.Status,
                        AgentName = x.Agent != null ? x.Agent.Name : "",
                        Connected = x.Connected,
                        Currency = x.Currency,
                        CurrencyName = _context.Currencies
                            .Where(cu => cu.Code.ToUpper() == ((x.Currency ?? "").Trim().ToUpper()))
                            .Select(cu => cu.NameAr)
                            .FirstOrDefault(),
                        Balance = x.Balance,
                        LoanAmount = x.LoanAmount,
                        InsuranceAmount = x.InsuranceAmount,
                        DeviceType = deviceType,
                        PriceGroupName = x.PriceGroupId != null ? "مجموعة #" + x.PriceGroupId.ToString() : null,
                        CommissionGroupName = x.CommissionGroupId != null ? "مجموعة #" + x.CommissionGroupId.ToString() : null,
                        AppVersion = null
                    }).ToList();

                var deduped = allRows
                    .GroupBy(r =>
                    {
                        var p = Regex.Replace(r.Phone ?? "", "\\D", "");
                        var n = (r.Name ?? "").Trim().ToLowerInvariant();
                        return !string.IsNullOrWhiteSpace(p) ? "p:" + p : "n:" + n;
                    })
                    .Select(g => g.OrderByDescending(r => r.Id).First())
                    .ToList();

                var vm = new TrustedCustomersIndexVm
                {
                    Customers = deduped
                };
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading customers");
                return View(new TrustedCustomersIndexVm { Customers = new List<TrustedCustomerRowVm>() });
            }
        }

        [HttpGet]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PrintPreview(int id)
        {
            var x = _context.Customers.Include(c => c.Agent).FirstOrDefault(c => c.Id == id);
            if (x == null) return NotFound();

            var vm = new CustomerPrintVm
            {
                Id = x.Id,
                Number = x.Id.ToString(),
                Name = x.Name,
                StoreName = x.StoreName,
                Phone = x.Phone,
                Address = x.Address,
                CreatedAt = x.CreatedAt,
                Status = x.Status,
                Username = string.Empty,
                InsuranceLinked = x.InsuranceAmount > 0,
                DeviceType = x.DeviceType == DeviceType.Mobile ? "Mobile" : (x.DeviceType == DeviceType.Desktop ? "Desktop" : "Unknown"),
                DeviceIds = string.Empty,
                IsBranch = false,
                AgentNumber = x.AgentId ?? 0,
                GroupName = string.Empty,
                GroupNumber = x.PriceGroupId ?? 0,
                TraderPermission = string.Empty,
                AgentName = x.Agent?.Name ?? "",
                Connected = x.Connected,
                LastConnectedAt = null,
                Currency = x.Currency,
                SecretCode = string.Empty,
                DeleteLoan = false,
                AppVersion = string.Empty,
                CardImageUrl = string.Empty,
                Distributors = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>(),
                PriceGroups = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>(),
                Agents = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>()
            };

            return PartialView("_CustomerPrintPreviewModal", vm);
        }
        
        private static DeviceType DetectDeviceType(string ua)
        {
            if (string.IsNullOrWhiteSpace(ua)) return DeviceType.Unknown;
            ua = ua.ToLowerInvariant();
            if (ua.Contains("android") || ua.Contains("iphone") || ua.Contains("ipad") || ua.Contains("mobile")) return DeviceType.Mobile;
            if (ua.Contains("windows") || ua.Contains("macintosh") || ua.Contains("linux")) return DeviceType.Desktop;
            return DeviceType.Unknown;
        }

        [HttpGet]
        public IActionResult Agents()
        {
            try
            {
                var rawAgents = _context.Customers
                    .AsNoTracking()
                    .Where(c => c.IsAgent)
                    .Select(c => new { c.Id, c.Name, c.Phone })
                    .ToList();
                var agents = rawAgents
                    .GroupBy(a =>
                    {
                        var p = Regex.Replace(a.Phone ?? "", "\\D", "");
                        var n = (a.Name ?? "").Trim().ToLowerInvariant();
                        return !string.IsNullOrWhiteSpace(p) ? "p:" + p : "n:" + n;
                    })
                    .Select(g => g.OrderByDescending(a => a.Id).First())
                    .OrderBy(a => a.Name)
                    .Select(a => new { id = a.Id, name = a.Name })
                    .ToList();
                return Json(new { success = true, data = agents });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading agents");
                return Json(new { success = true, data = new object[0], message = "حدث خطأ أثناء تحميل قائمة الوكلاء" });
            }
        }
        
        [HttpGet("GetCurrencies")]
        public async Task<IActionResult> GetCurrencies()
        {
            try
            {
                var data = await _context.Currencies
                    .AsNoTracking()
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Id)
                    .Select(x => new { id = x.Id, code = x.Code, name = x.NameAr })
                    .ToListAsync();
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading currencies");
                return Json(new { success = false, data = new object[0], message = "حدث خطأ أثناء تحميل قائمة العملات" });
            }
        }

        [HttpGet("GetCustomer")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var c = await _context.Customers
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    storeName = x.StoreName,
                    phone = x.Phone,
                    address = x.Address,
                    accountCurrency = x.Currency,
                    currencyName = _context.Currencies
                        .Where(cu => cu.Code.ToUpper() == ((x.Currency ?? "").Trim().ToUpper()))
                        .Select(cu => cu.NameAr)
                        .FirstOrDefault(),
                    username = _context.CustomerUsers
                        .Where(u => u.CustomerId == x.Id)
                        .Select(u => u.Username)
                        .FirstOrDefault(),
                    agentId = x.AgentId
                })
                .FirstOrDefaultAsync();
            if (c == null) return Json(new { success = false, message = "العميل غير موجود" });
            return Json(new { success = true, data = c });
        }

        [HttpGet("List")]
        public async Task<IActionResult> List(string date, int? number, string name, string store, string phone, string address, string status, int page = 1, int limit = 20)
        {
            var q = _context.Customers.AsNoTracking();
            if (number.HasValue && number.Value > 0) q = q.Where(x => x.Id == number.Value);
            if (!string.IsNullOrWhiteSpace(name)) q = q.Where(x => x.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(store)) q = q.Where(x => x.StoreName != null && x.StoreName.Contains(store));
            if (!string.IsNullOrWhiteSpace(phone)) q = q.Where(x => x.Phone != null && x.Phone.Contains(phone));
            if (!string.IsNullOrWhiteSpace(address)) q = q.Where(x => x.Address != null && x.Address.Contains(address));
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
            if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                q = q.Where(x => x.CreatedAt.Date == d.Date);
            var total = await q.CountAsync();
            var data = await q.OrderByDescending(x => x.Id)
                .Skip((page - 1) * limit)
                .Take(limit)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    storeName = x.StoreName,
                    phone = x.Phone,
                    address = x.Address,
                    status = x.Status,
                    balance = x.Balance,
                    loanAmount = x.LoanAmount,
                    insuranceAmount = x.InsuranceAmount,
                    currency = x.Currency,
                    currencyCode = x.Currency,
                    currencyName = _context.Currencies
                        .Where(c => c.Code.ToUpper() == ((x.Currency ?? "").Trim().ToUpper()))
                        .Select(c => c.NameAr)
                        .FirstOrDefault(),
                    agentId = x.AgentId,
                    connected = x.Connected,
                    deviceType = x.DeviceType,
                    createdAt = x.CreatedAt,
                    agentName = x.Agent != null ? x.Agent.Name : "",
                    priceGroupName = x.PriceGroupId != null ? "مجموعة #" + x.PriceGroupId.ToString() : null,
                    commissionGroupName = x.CommissionGroupId != null ? "مجموعة #" + x.CommissionGroupId.ToString() : null,
                    appVersion = (string)null
                })
                .ToListAsync();
            return Json(new { success = true, total, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromBody] AddCustomerDto dto)
        {
            await EnsureCustomerUsersTableAsync();
            if (dto == null) return Json(new { success = false, message = "بيانات غير صالحة" });
            if (string.IsNullOrWhiteSpace(dto.CustomerName)) return Json(new { success = false, message = "اسم العميل مطلوب" });
            if (string.IsNullOrWhiteSpace(dto.Username)) return Json(new { success = false, message = "اسم الدخول مطلوب" });
            if (string.IsNullOrWhiteSpace(dto.Password)) return Json(new { success = false, message = "كلمة السر مطلوبة" });
            var cur = (dto.AccountCurrency ?? "YER").ToUpperInvariant();
            var usernameTaken = await _context.CustomerUsers.AnyAsync(x => x.Username == dto.Username);
            if (usernameTaken) return Json(new { success = false, message = "اسم الدخول مستخدم مسبقاً" });
            var customer = new Customer
            {
                Name = dto.CustomerName.Trim(),
                StoreName = dto.StoreName?.Trim(),
                Phone = dto.PhoneNumber?.Trim(),
                Address = dto.Address?.Trim(),
                Currency = cur,
                Status = "فعال",
                Balance = 0,
                LoanAmount = 0,
                InsuranceAmount = 0,
                CreatedAt = DateTime.UtcNow
            };
            var mainParentAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == "10001");
            if (mainParentAccount == null)
            {
                mainParentAccount = new Account
                {
                    AccountNumber = "10001",
                    AccountName = "ذمم العملاء",
                    ParentId = null,
                    IsPrimary = true,
                    AccountType = "رئيسي",
                    Currency = "YER",
                    CreatedAt = DateTime.UtcNow
                };
                _context.Accounts.Add(mainParentAccount);
                await _context.SaveChangesAsync();
            }
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
                if (dto.ParentAccountId != null)
                {
                    var parent = await _context.Accounts.FindAsync(dto.ParentAccountId.Value);
                    if (parent == null)
                    {
                        parent = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == dto.ParentAccountId.Value.ToString());
                    }
                    if (parent == null)
                    {
                        await tx.RollbackAsync();
                        return Json(new { success = false, message = "الحساب المحدد غير موجود" });
                    }
                    var accId = await CreateCustomerAccountAsync("عميل: " + customer.Name + " (" + cur + ")", cur, parent.Id, customer.Id, false);
                    customer.AccountId = accId;
                    customer.ParentAccountId = parent.Id;
                }
                else
                {
                    var primaryYerAccountId = await CreateCustomerAccountAsync("عميل: " + customer.Name, "YER", mainParentAccount.Id, customer.Id, true);
                    if (cur == "YER")
                    {
                        var yerSubId = await CreateCustomerAccountAsync("عميل: " + customer.Name + " (YER)", "YER", primaryYerAccountId, customer.Id, false);
                        customer.AccountId = yerSubId;
                        customer.ParentAccountId = primaryYerAccountId;
                    }
                    else
                    {
                        var foreignId = await CreateCustomerAccountAsync("عميل: " + customer.Name + " (" + cur + ")", cur, primaryYerAccountId, customer.Id, false);
                        customer.AccountId = foreignId;
                        customer.ParentAccountId = primaryYerAccountId;
                    }
                }
                await _context.SaveChangesAsync();
                try
                {
                    _context.CustomerUsers.Add(new CustomerUser
                    {
                        CustomerId = customer.Id,
                        Username = dto.Username.Trim(),
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
                    });
                    await _context.SaveChangesAsync();
                }
                catch { }
                await tx.CommitAsync();
                return Json(new { success = true, id = customer.Id });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                _logger.LogError(ex, "Error adding customer");
                return StatusCode(500, new { success = false, message = GetDeepMessage(ex) });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromBody] EditCustomerDto dto)
        {
            await EnsureCustomerUsersTableAsync();
            if (dto == null || dto.Id <= 0) return Json(new { success = false, message = "معرّف غير صالح" });
            var customer = await _context.Customers.Include(x => x.User).FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (customer == null) return Json(new { success = false, message = "العميل غير موجود" });
            customer.Name = dto.Name.Trim();
            customer.StoreName = dto.StoreName?.Trim();
            customer.Phone = dto.PhoneNumber?.Trim();
            customer.Address = dto.Address?.Trim();
            if (dto.AgentId != null)
            {
                var agentOk = await _context.Customers.AnyAsync(x => x.Id == dto.AgentId.Value);
                if (!agentOk) return Json(new { success = false, message = "الوكيل غير موجود" });
                customer.AgentId = dto.AgentId;
            }
            if (dto.ParentAccountId != null)
            {
                var parentAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == dto.ParentAccountId.Value.ToString());
                if (parentAccount != null) customer.ParentAccountId = parentAccount.Id;
            }
            if (!string.IsNullOrWhiteSpace(dto.Username))
            {
                var taken = await _context.CustomerUsers.AnyAsync(x => x.Username == dto.Username && x.CustomerId != dto.Id);
                if (taken) return Json(new { success = false, message = "اسم الدخول مستخدم مسبقاً" });
                customer.User ??= new CustomerUser { CustomerId = customer.Id };
                customer.User.Username = dto.Username.Trim();
            }
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                customer.User ??= new CustomerUser { CustomerId = customer.Id, Username = "temp" };
                customer.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        /// <summary>
        /// تعيين وكيل للعميل: يخزن رقم الوكيل في عمود AgentId بجدول العملاء فقط.
        /// </summary>
        [HttpPost("AssignAgent")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignAgent(int id, int? agentId)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return Json(new { success = false, message = "العميل غير موجود" });
            if (agentId.HasValue && agentId.Value > 0)
            {
                var agent = await _context.Customers.FindAsync(agentId.Value);
                if (agent == null) return Json(new { success = false, message = "رقم الوكيل غير موجود" });
                customer.AgentId = agentId.Value;
            }
            else
            {
                customer.AgentId = null;
            }
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = customer.AgentId.HasValue ? "تم تعيين الوكيل" : "تم إلغاء الوكيل" });
        }

        [HttpPost("ClearAgent")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearAgent(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return Json(new { success = false, message = "العميل غير موجود" });
            customer.AgentId = null;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost("AddLoan")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddLoan([FromBody] AddLoanDto dto)
        {
            if (dto == null) return Json(new { success = false, message = "بيانات غير صالحة" });
            var c = await _context.Customers.FindAsync(dto.CustomerId);
            if (c == null) return Json(new { success = false, message = "العميل غير موجود" });
            if (dto.Amount <= 0) return Json(new { success = false, message = "مبلغ غير صالح" });
            c.LoanAmount = dto.Amount;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpGet("PrintReport")]
        public IActionResult PrintReport([FromQuery] TrustedCustomersFilterDto filters)
        {
            var query = _context.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(filters?.Status)) query = query.Where(x => x.Status == filters.Status);
            if (!string.IsNullOrWhiteSpace(filters?.Number) && int.TryParse(filters.Number, out var num)) query = query.Where(x => x.Id == num);
            if (!string.IsNullOrWhiteSpace(filters?.Name)) query = query.Where(x => x.Name != null && x.Name.Contains(filters.Name));
            if (!string.IsNullOrWhiteSpace(filters?.Store)) query = query.Where(x => x.StoreName != null && x.StoreName.Contains(filters.Store));
            if (!string.IsNullOrWhiteSpace(filters?.Phone)) query = query.Where(x => x.Phone != null && x.Phone.Contains(filters.Phone));
            if (!string.IsNullOrWhiteSpace(filters?.Address)) query = query.Where(x => x.Address != null && x.Address.Contains(filters.Address));
            if (!string.IsNullOrWhiteSpace(filters?.Date) && DateTime.TryParseExact(filters.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                query = query.Where(x => x.CreatedAt.Date == d.Date);
            var rowsQuery = query.OrderByDescending(x => x.Id)
                .Select(x => new TrustedCustomerRowVm
                {
                    Id = x.Id,
                    Name = x.Name,
                    StoreName = x.StoreName,
                    Phone = x.Phone,
                    Address = x.Address,
                    CreatedAt = x.CreatedAt,
                    Status = x.Status,
                    AgentName = x.Agent != null ? x.Agent.Name : "",
                    Connected = x.Connected,
                    Currency = x.Currency,
                    Balance = x.Balance
                });
            var limit = filters?.Limit ?? 0;
            var rows = (limit > 0 ? rowsQuery.Take(limit) : rowsQuery).ToList();
            var vm = new TrustedCustomersPrintReportVm
            {
                PrintedAt = DateTime.Now,
                Filters = filters ?? new TrustedCustomersFilterDto(),
                Rows = rows
            };
            return View("~/Views/TrustedCustomers/PrintReport.cshtml", vm);
        }

        private static string GetDeepMessage(Exception ex)
        {
            var e = ex;
            while (e.InnerException != null) e = e.InnerException;
            return e.Message;
        }

        private async Task EnsureCustomerUsersTableAsync()
        {
            try
            {
                var conn = _context.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open) await conn.OpenAsync();
                using (var checkCmd = conn.CreateCommand())
                {
                    checkCmd.CommandText = "SELECT to_regclass('public.\"CustomerUsers\"') IS NOT NULL;";
                    var existsObj = await checkCmd.ExecuteScalarAsync();
                    var exists = existsObj is bool b && b;
                    if (exists) return;
                }
                using (var createCmd = conn.CreateCommand())
                {
                    createCmd.CommandText =
                        "CREATE TABLE public.\"CustomerUsers\" (" +
                        "    \"Id\" SERIAL PRIMARY KEY," +
                        "    \"CustomerId\" integer NOT NULL REFERENCES public.\"Customers\"(\"Id\") ON DELETE CASCADE," +
                        "    \"Username\" varchar(100) NOT NULL UNIQUE," +
                        "    \"PasswordHash\" varchar(200) NOT NULL," +
                        "    \"CreatedAt\" timestamp with time zone DEFAULT NOW() NOT NULL);";
                    await createCmd.ExecuteNonQueryAsync();
                }
            }
            catch { }
        }

        private async Task<int> CreateCustomerAccountAsync(string name, string currency, int parentId, int customerId, bool isPrimary = false)
        {
            var parent = await _context.Accounts.FindAsync(parentId);
            if (parent == null) throw new Exception("Parent account not found");
            var lastChild = await _context.Accounts
                .Where(a => a.ParentId == parentId)
                .OrderByDescending(a => a.AccountNumber)
                .FirstOrDefaultAsync();
            string newAccountNum = "";
            if (lastChild != null && long.TryParse(lastChild.AccountNumber, out long lastNum))
                newAccountNum = (lastNum + 1).ToString();
            else if (long.TryParse(parent.AccountNumber, out long parentNum))
                newAccountNum = (parentNum * 1000 + 1).ToString();
            else
                newAccountNum = parent.AccountNumber + "001";
            while (await _context.Accounts.AnyAsync(a => a.AccountNumber == newAccountNum))
            {
                if (long.TryParse(newAccountNum, out long n)) newAccountNum = (n + 1).ToString();
                else newAccountNum += "1";
            }
            var newAcc = new Account
            {
                AccountName = name,
                AccountNumber = newAccountNum,
                ParentId = parentId,
                CustomerId = customerId,
                Currency = currency,
                IsPrimary = isPrimary,
                AccountType = isPrimary ? "رئيسي" : "فرعي",
                CreatedAt = DateTime.UtcNow
            };
            _context.Accounts.Add(newAcc);
            await _context.SaveChangesAsync();
            return newAcc.Id;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async System.Threading.Tasks.Task<IActionResult> AddAccount([FromBody] AddCustomerAccountDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.AccountCurrency))
                    return Json(new { success = false, message = "يرجى اختيار عملة الحساب" });

                var currency = dto.AccountCurrency.Trim();
                var isPrimary = string.Equals(currency, "YER", StringComparison.OrdinalIgnoreCase);

                if (isPrimary && dto.ParentAccountId != null)
                    return Json(new { success = false, message = "الحساب الرئيسي لا يملك حساباً رئيسياً" });

                if (!isPrimary && dto.ParentAccountId == null)
                    return Json(new { success = false, message = "يجب اختيار الحساب الرئيسي للحساب الفرعي" });

                var exists = _context.Accounts.Any(a => a.ParentId == dto.ParentAccountId && a.Currency == currency);
                if (exists)
                    return Json(new { success = false, message = "يوجد حساب فرعي بنفس العملة" });

                // Find existing customer by phone or name, or create new
                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Phone == dto.PhoneNumber || c.Name == dto.CustomerName);

                if (customer == null)
                {
                    customer = new Customer
                    {
                        Name = dto.CustomerName,
                        StoreName = dto.StoreName,
                        Phone = dto.PhoneNumber,
                        Address = dto.Address,
                        Status = "فعال",
                        IsAgent = false,
                        Currency = currency,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }

                if (isPrimary && !string.Equals(currency, "YER", StringComparison.OrdinalIgnoreCase))
                    return Json(new { success = false, message = "عملة الحساب الرئيسي يجب أن تكون الريال اليمني" });

                var account = new Account
                {
                    AccountNumber = $"ACC-{DateTime.UtcNow.Ticks}",
                    AccountName = customer.Name,
                    ParentId = dto.ParentAccountId,
                    AccountType = isPrimary ? "رئيسي" : "فرعي",
                    Balance = 0m,
                    CustomerId = customer.Id,
                    Currency = currency,
                    IsPrimary = isPrimary,
                    Username = dto.Username ?? string.Empty,
                    PasswordHash = string.IsNullOrWhiteSpace(dto.Password) ? string.Empty : BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    CreatedAt = DateTime.UtcNow
                };

                _context.Accounts.Add(account);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (DbUpdateException ex)
            {
                // Likely unique constraint violation (CustomerId, ParentId, Currency)
                _logger.LogError(ex, "Error adding account");
                return Json(new { success = false, message = "لا يمكن إضافة أكثر من حساب فرعي بنفس العملة لنفس الحساب الرئيسي" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding account");
                return Json(new { success = false, message = "حدث خطأ أثناء إضافة الحساب" });
            }
        }
        
        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null) return Json(new { success = false, message = "العميل غير موجود" });
            entity.Status = "غير فعال";
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "تم إلغاء تفعيل العميل" });
        }
    }
}
