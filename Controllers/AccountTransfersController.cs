using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class AccountTransfersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountTransfersController> _logger;

        public AccountTransfersController(ApplicationDbContext context, ILogger<AccountTransfersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                // Get account transfers from database
                var transfers = _context.AccountTransfers.ToList();

                // Create view model with tree data and transfers
                var vm = new AccountTransfersIndexVm
                {
                    TreeData = new List<object>
                    {
                        new { 
                            id = "1", 
                            parent = "#", 
                            text = "التحويل بين الحسابات", 
                            icon = "ti ti-transfer-in fs-lg text-primary",
                            state = new { opened = true }
                        },
                        new { 
                            id = "2", 
                            parent = "#", 
                            text = "الحسابات", 
                            icon = "ti ti-chart-bar fs-lg text-primary",
                            state = new { opened = true }
                        },
                        new { 
                            id = "3", 
                            parent = "1", 
                            text = "تحويل بنكي #001", 
                            icon = "ti ti-transfer-in fs-lg text-success"
                        },
                        new { 
                            id = "4", 
                            parent = "1", 
                            text = "تحويل بنكي #002", 
                            icon = "ti ti-transfer-in fs-lg text-success"
                        },
                        new { 
                            id = "5", 
                            parent = "2", 
                            text = "حساب أصول", 
                            icon = "ti ti-chart-pie fs-lg text-warning"
                        },
                        new { 
                            id = "6", 
                            parent = "2", 
                            text = "حساب خصوم", 
                            icon = "ti ti-chart-pie fs-lg text-warning"
                        }
                    },
                    Transfers = transfers
                };
                
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading account transfers");
                // Return empty view model if there's an error
                var vm = new AccountTransfersIndexVm
                {
                    TreeData = new List<object>(),
                    Transfers = new List<AccountTransfer>()
                };
                return View(vm);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult List(
            int draw = 1,
            int start = 0,
            int length = 10,
            string? searchValue = null,
            string? orderColumn = null,
            string? orderDir = "desc",
            string? dateFrom = null,
            string? dateTo = null,
            string? fromAccount = null,
            string? toAccount = null,
            long? employeeId = null,
            decimal? minAmount = null,
            decimal? maxAmount = null
        )
        {
            try
            {
                var dtSearch = Request.Query["search[value]"].ToString();
                var search = !string.IsNullOrWhiteSpace(dtSearch) ? dtSearch : (searchValue ?? "");
                search = search.Trim();

                var sortColIndex = Request.Query["order[0][column]"].ToString();
                var sortDir = Request.Query["order[0][dir]"].ToString();
                if (!string.IsNullOrWhiteSpace(sortDir)) orderDir = sortDir;

                var sortColName = Request.Query[$"columns[{sortColIndex}][data]"].ToString();
                if (!string.IsNullOrWhiteSpace(sortColName)) orderColumn = sortColName;

                var q = _context.AccountTransfers.AsNoTracking();
                var recordsTotal = q.Count();

                var fromDt = SafeParseDate(dateFrom);
                var toDt = SafeParseDate(dateTo);

                if (fromDt.HasValue)
                {
                    var f = DateTime.SpecifyKind(fromDt.Value.Date, DateTimeKind.Unspecified);
                    q = q.Where(x => x.TransferDate >= f);
                }
                if (toDt.HasValue)
                {
                    var t = DateTime.SpecifyKind(toDt.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Unspecified);
                    q = q.Where(x => x.TransferDate <= t);
                }

                if (!string.IsNullOrWhiteSpace(fromAccount))
                    q = q.Where(x => x.FromAccount == fromAccount.Trim());

                if (!string.IsNullOrWhiteSpace(toAccount))
                    q = q.Where(x => x.ToAccount == toAccount.Trim());

                if (employeeId.HasValue && employeeId.Value > 0)
                    q = q.Where(x => x.EmployeeId == employeeId.Value);

                if (minAmount.HasValue)
                    q = q.Where(x => x.Amount >= minAmount.Value);

                if (maxAmount.HasValue)
                    q = q.Where(x => x.Amount <= maxAmount.Value);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    q = q.Where(x =>
                        (x.Statement != null && EF.Functions.ILike(x.Statement, $"%{search}%")) ||
                        EF.Functions.ILike(x.FromAccount, $"%{search}%") ||
                        EF.Functions.ILike(x.ToAccount, $"%{search}%") ||
                        (x.EmployeeId != null && x.EmployeeId.ToString()!.Contains(search))
                    );
                }

                var recordsFiltered = q.Count();

                q = (orderColumn ?? "").ToLowerInvariant() switch
                {
                    "fromaccount" => (orderDir == "asc" ? q.OrderBy(x => x.FromAccount) : q.OrderByDescending(x => x.FromAccount)),
                    "toaccount"   => (orderDir == "asc" ? q.OrderBy(x => x.ToAccount) : q.OrderByDescending(x => x.ToAccount)),
                    "amount"      => (orderDir == "asc" ? q.OrderBy(x => x.Amount) : q.OrderByDescending(x => x.Amount)),
                    "date"        => (orderDir == "asc" ? q.OrderBy(x => x.TransferDate) : q.OrderByDescending(x => x.TransferDate)),
                    "createdat"   => (orderDir == "asc" ? q.OrderBy(x => x.CreatedAt) : q.OrderByDescending(x => x.CreatedAt)),
                    "employeeid"  => (orderDir == "asc" ? q.OrderBy(x => x.EmployeeId) : q.OrderByDescending(x => x.EmployeeId)),
                    _             => q.OrderByDescending(x => x.CreatedAt),
                };

                var page = q.Skip(start).Take(length)
                    .Select(t => new
                    {
                        id = t.Id,
                        fromAccount = t.FromAccount,
                        toAccount = t.ToAccount,
                        amount = t.Amount,
                        statement = t.Statement,
                        date = t.TransferDate.ToString("dd/MM/yyyy"),
                        createdAt = t.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                        employeeId = t.EmployeeId
                    })
                    .ToList();

                return Json(new
                {
                    draw = draw == 0 ? int.TryParse(Request.Query["draw"], out var d) ? d : 1 : draw,
                    recordsTotal,
                    recordsFiltered,
                    data = page
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AccountTransfers/List server-side failed");
                return Json(new { draw = 1, recordsTotal = 0, recordsFiltered = 0, data = new object[0], error = "server_error" });
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] AccountTransferDto dto)
        {
            try
            {
                if (dto == null)
                    return Json(new { success = false, message = "البيانات غير صحيحة" });

                var fromAcc = (dto.FromAccount ?? "").Trim();
                var toAcc = (dto.ToAccount ?? "").Trim();
                var amount = dto.Amount;
                var dateParsed = SafeParseDate(dto.TransferDate) ?? DateTime.Now;
                var txDate = DateTime.SpecifyKind(dateParsed, DateTimeKind.Unspecified);

                if (string.IsNullOrEmpty(fromAcc))
                    return Json(new { success = false, message = "يرجى تحديد الحساب المحول منه" });
                if (string.IsNullOrEmpty(toAcc))
                    return Json(new { success = false, message = "يرجى تحديد الحساب المحول إليه" });
                if (fromAcc == toAcc)
                    return Json(new { success = false, message = "لا يمكن التحويل لنفس الحساب" });
                if (amount <= 0)
                    return Json(new { success = false, message = "المبلغ يجب أن يكون أكبر من صفر" });

                var empId = GetCurrentEmployeeId();

                var transfer = new AccountTransfer
                {
                    FromAccount = fromAcc,
                    ToAccount = toAcc,
                    Amount = amount,
                    TransferDate = txDate,
                    Statement = dto.Statement,
                    CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified),
                    EmployeeId = empId
                };

                _context.AccountTransfers.Add(transfer);
                    _context.SaveChanges();
                    
                    return Json(new { success = true, message = "تم حفظ سند التحويل الجديد!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating account transfer");
                var msg = ex.InnerException?.Message ?? ex.Message;
                var isMissingEmployeeCol = msg != null && msg.Contains("column \"employee_id\" of relation \"account_transfers\" does not exist");
                if (isMissingEmployeeCol)
                {
                    try
                    {
                        _context.Database.ExecuteSqlRaw("ALTER TABLE account_transfers ADD COLUMN IF NOT EXISTS employee_id bigint NULL;");
                        _context.Database.ExecuteSqlRaw(@"
DO $$
BEGIN
IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_account_transfers_employee') THEN
    ALTER TABLE account_transfers
    ADD CONSTRAINT fk_account_transfers_employee
    FOREIGN KEY (employee_id) REFERENCES employees(id) ON DELETE RESTRICT;
END IF;
END $$;");
                        _context.SaveChanges();
                        return Json(new { success = true, message = "تم حفظ سند التحويل الجديد!" });
                    }
                    catch (Exception ex2)
                    {
                        _logger.LogError(ex2, "Failed to add missing columns for account_transfers");
                        var message2 = $"حدث خطأ أثناء حفظ السند: {ex2.Message}";
                        if (ex2.InnerException != null)
                            message2 += $" - {ex2.InnerException.Message}";
                        return Json(new { success = false, message = message2 });
                    }
                }
                var message = $"حدث خطأ أثناء حفظ السند: {ex.Message}";
                if (ex.InnerException != null)
                    message += $" - {ex.InnerException.Message}";
                return Json(new { success = false, message });
            }
        }

        [HttpPost]
        public IActionResult Update([FromBody] AccountTransferUpdateDto dto)
        {
            try
            {
                if (dto == null || dto.Id <= 0)
                    return Json(new { success = false, message = "المعرف غير صحيح" });
                var transfer = _context.AccountTransfers.FirstOrDefault(t => t.Id == dto.Id);
                if (transfer == null)
                    return Json(new { success = false, message = "السجل غير موجود" });
                var fromAcc = (dto.FromAccount ?? "").Trim();
                var toAcc = (dto.ToAccount ?? "").Trim();
                var amount = dto.Amount;
                var dateParsed = SafeParseDate(dto.TransferDate) ?? DateTime.Now;
                var txDate = DateTime.SpecifyKind(dateParsed, DateTimeKind.Unspecified);
                if (string.IsNullOrEmpty(fromAcc))
                    return Json(new { success = false, message = "يرجى تحديد الحساب المحول منه" });
                if (string.IsNullOrEmpty(toAcc))
                    return Json(new { success = false, message = "يرجى تحديد الحساب المحول إليه" });
                if (fromAcc == toAcc)
                    return Json(new { success = false, message = "لا يمكن التحويل لنفس الحساب" });
                if (amount <= 0)
                    return Json(new { success = false, message = "المبلغ يجب أن يكون أكبر من صفر" });
                transfer.FromAccount = fromAcc;
                transfer.ToAccount = toAcc;
                transfer.Amount = amount;
                transfer.TransferDate = txDate;
                transfer.Statement = dto.Statement;
                _context.AccountTransfers.Update(transfer);
                _context.SaveChanges();
                return Json(new { success = true, message = "تم تعديل سند التحويل بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account transfer");
                var message = $"حدث خطأ أثناء تعديل السند: {ex.Message}";
                if (ex.InnerException != null)
                    message += $" - {ex.InnerException.Message}";
                return Json(new { success = false, message });
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var transfer = _context.AccountTransfers.Find(id);
                if (transfer == null)
                {
                    return Json(new { success = false, message = "السجل غير موجود" });
                }

                _context.AccountTransfers.Remove(transfer);
                _context.SaveChanges();
                
                return Json(new { success = true, message = "تم حذف سند التحويل بنجاح" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account transfer");
                return Json(new { success = false, message = "حدث خطأ أثناء حذف السند" });
            }
        }

        [HttpGet]
        public IActionResult Get(int id)
        {
            try
            {
                var transfer = _context.AccountTransfers.FirstOrDefault(t => t.Id == id);
                if (transfer == null)
                {
                    return Json(new { success = false, message = "السجل غير موجود" });
                }

                return Json(new 
                { 
                    success = true, 
                    data = new 
                    {
                        id = transfer.Id,
                        fromAccount = transfer.FromAccount,
                        toAccount = transfer.ToAccount,
                        amount = transfer.Amount,
                        date = transfer.TransferDate.ToString("dd/MM/yyyy"),
                        statement = transfer.Statement,
                        createdAt = transfer.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                        employeeId = transfer.EmployeeId,
                        currencyName = "ريال يمني"
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting account transfer");
                return Json(new { success = false, message = "حدث خطأ أثناء جلب البيانات" });
            }
        }

        private static DateTime? SafeParseDate(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (DateTime.TryParse(s, out var d)) return d;
            // Try specific Arabic day/month/year format
            var formats = new[] { "dd/MM/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };
            foreach (var f in formats)
            {
                if (DateTime.TryParseExact(s, f, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var dd))
                    return dd;
            }
            return null;
        }

        private long? GetCurrentEmployeeId()
        {
            try
            {
                var username = User?.Identity?.Name ?? string.Empty;
                if (string.IsNullOrWhiteSpace(username)) return null;
                var empId = _context.Employees
                    .Where(e => e.IsActive && !e.IsDeleted && e.Username == username)
                    .Select(e => e.Id)
                    .FirstOrDefault();
                if (empId > 0) return empId;
                return null;
            }
            catch
            {
                return null;
            }
        }

        public class AccountTransferDto
        {
            public string? FromAccount { get; set; }
            public string? ToAccount { get; set; }
            public decimal Amount { get; set; }
            public string? TransferDate { get; set; }
            public string? Statement { get; set; }
        }
        public class AccountTransferUpdateDto
        {
            public int Id { get; set; }
            public string? FromAccount { get; set; }
            public string? ToAccount { get; set; }
            public decimal Amount { get; set; }
            public string? TransferDate { get; set; }
            public string? Statement { get; set; }
        }
    }
}
