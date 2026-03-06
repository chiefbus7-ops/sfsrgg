using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CustomerJournalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerJournalController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "يوميات العملاء";
            var username = User?.Identity?.Name ?? string.Empty;
            var currentEmployeeName = !string.IsNullOrWhiteSpace(username)
                ? _context.Employees
                    .Where(e => e.IsActive && !e.IsDeleted && e.Username == username)
                    .Select(e => e.FullName)
                    .FirstOrDefault()
                : null;
            ViewBag.CurrentEmployeeName = string.IsNullOrWhiteSpace(currentEmployeeName) ? username : currentEmployeeName;
            var journals = await _context.CustomerJournals
                .Include(j => j.Customer)
                .Include(j => j.Currency)
                .Include(j => j.Source)
                .OrderByDescending(j => j.Date)
                .ToListAsync();
            return View(journals);
        }

        [HttpGet]
        public IActionResult List()
        {
            var data = _context.CustomerJournals
                .Include(j => j.Customer)
                .OrderByDescending(j => j.Date)
                .Take(200)
                .Select(j => new {
                    id = j.Id,
                    date = j.Date.ToString("dd/MM/yyyy"),
                    amount = j.Debit > 0 ? j.Debit : j.Credit,
                    flow = j.Debit > 0 ? "مدين" : "دائن",
                    note = j.Note,
                    customer = j.Customer != null ? j.Customer.Name : null,
                    currencyId = j.CurrencyId,
                    sourceId = j.SourceId
                })
                .ToList();

            return Json(new { success = true, data });
        }

        public async Task<IActionResult> Details(int id)
        {
            var journal = await _context.CustomerJournals
                .Include(j => j.Customer)
                .FirstOrDefaultAsync(j => j.Id == id);
            
            if (journal == null)
            {
                return NotFound();
            }
            
            return View(journal);
        }

        public async Task<IActionResult> Print(int id)
        {
            var journal = await _context.CustomerJournals
                .Include(j => j.Customer)
                .Include(j => j.Currency)
                .Include(j => j.Source)
                .FirstOrDefaultAsync(j => j.Id == id);
            
            if (journal == null)
            {
                return NotFound();
            }
            
            return View(journal);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerJournal model)
        {
            if (ModelState.IsValid)
            {
                if (model.Date.Kind == DateTimeKind.Local)
                {
                    model.Date = model.Date.ToUniversalTime();
                }
                else if (model.Date.Kind == DateTimeKind.Unspecified)
                {
                    model.Date = DateTime.SpecifyKind(model.Date, DateTimeKind.Utc);
                }
                var userName = HttpContext.User?.Identity?.Name;
                model.CreatedBy = userName;
                model.CreatedAt = DateTime.UtcNow;
                _context.CustomerJournals.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult CreateAjax([FromBody] CustomerJournalAjaxDto dto)
        {
            if (dto == null) return Json(new { success = false, message = "بيانات غير صالحة" });

            if (dto.CustomerId <= 0) return Json(new { success = false, message = "يرجى اختيار العميل" });
            var dateParsed = SafeParseDate(dto.Date) ?? DateTime.UtcNow;
            DateTime date;
            if (dateParsed.Kind == DateTimeKind.Local)
                date = dateParsed.ToUniversalTime();
            else if (dateParsed.Kind == DateTimeKind.Unspecified)
                date = DateTime.SpecifyKind(dateParsed, DateTimeKind.Utc);
            else
                date = dateParsed;
            var credit = SafeParseDecimal(dto.Credit) ?? 0m;
            var debit = SafeParseDecimal(dto.Debit) ?? 0m;
            if (credit < 0 || debit < 0) return Json(new { success = false, message = "القيم المالية يجب أن تكون غير سالبة" });
            if (credit == 0m && debit == 0m) return Json(new { success = false, message = "يجب أن يكون أحد المبلغين أكبر من صفر" });
            if (dto.SourceId <= 0) return Json(new { success = false, message = "يرجى اختيار المصدر" });
            
            if (!_context.Customers.Any(c => c.Id == dto.CustomerId))
                return Json(new { success = false, message = "العميل المحدد غير موجود" });
            if (!_context.Accounts.Any(a => a.Id == dto.SourceId))
                return Json(new { success = false, message = "المصدر المحدد غير موجود" });

            var currencyId = dto.CurrencyId > 0 ? dto.CurrencyId : GetDefaultCurrencyId();
            if (currencyId <= 0)
                return Json(new { success = false, message = "لا توجد عملة افتراضية مفعّلة" });

            var entity = new CustomerJournal
            {
                CustomerId = dto.CustomerId,
                Date = date,
                Credit = credit,
                Debit = debit,
                CurrencyId = currencyId,
                SourceId = dto.SourceId,
                Note = dto.Note ?? string.Empty,
                CreatedAt = DateTime.UtcNow
            };
            var userName = HttpContext.User?.Identity?.Name;
            entity.CreatedBy = userName;

            try
            {
                _context.CustomerJournals.Add(entity);
                _context.SaveChanges();
                return Json(new { success = true, id = entity.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = TranslateDbError(ex) });
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var journal = await _context.CustomerJournals.FindAsync(id);
            if (journal == null)
            {
                return NotFound();
            }
            return View(journal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerJournal model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerJournalExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult EditAjax([FromBody] CustomerJournalAjaxEditDto dto)
        {
            if (dto == null || dto.Id <= 0)
                return Json(new { success = false, message = "معرّف غير صالح" });

            var entity = _context.CustomerJournals.FirstOrDefault(x => x.Id == dto.Id);
            if (entity == null)
                return Json(new { success = false, message = "السجل غير موجود" });

            var dateParsed = SafeParseDate(dto.Date) ?? entity.Date;
            DateTime date;
            if (dateParsed.Kind == DateTimeKind.Local)
                date = dateParsed.ToUniversalTime();
            else if (dateParsed.Kind == DateTimeKind.Unspecified)
                date = DateTime.SpecifyKind(dateParsed, DateTimeKind.Utc);
            else
                date = dateParsed;
            var credit = SafeParseDecimal(dto.Credit) ?? entity.Credit;
            var debit = SafeParseDecimal(dto.Debit) ?? entity.Debit;
            var customerId = dto.CustomerId != 0 ? dto.CustomerId : entity.CustomerId;
            var currencyId = dto.CurrencyId != 0 ? dto.CurrencyId : entity.CurrencyId;
            var sourceId = dto.SourceId != 0 ? dto.SourceId : entity.SourceId;
            if (credit < 0 || debit < 0) return Json(new { success = false, message = "القيم المالية يجب أن تكون غير سالبة" });
            if (credit == 0m && debit == 0m) return Json(new { success = false, message = "يجب أن يكون أحد المبلغين أكبر من صفر" });
            if (customerId <= 0) return Json(new { success = false, message = "يرجى اختيار العميل" });
            if (sourceId <= 0) return Json(new { success = false, message = "يرجى اختيار المصدر" });

            entity.CustomerId = customerId;
            entity.Date = date;
            entity.Credit = credit;
            entity.Debit = debit;
            entity.CurrencyId = currencyId;
            entity.SourceId = sourceId;
            entity.Note = dto.Note ?? entity.Note;

            try
            {
                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = TranslateDbError(ex) });
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var journal = await _context.CustomerJournals.FindAsync(id);
            if (journal == null)
            {
                return NotFound();
            }
            return View(journal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var journal = await _context.CustomerJournals.FindAsync(id);
            if (journal != null)
            {
                _context.CustomerJournals.Remove(journal);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteAjax(int id)
        {
            var journal = _context.CustomerJournals.FirstOrDefault(x => x.Id == id);
            if (journal == null) return Json(new { success = false, message = "غير موجود" });
            _context.CustomerJournals.Remove(journal);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Get(int id)
        {
            var journal = _context.CustomerJournals
                .Include(j => j.Customer)
                .FirstOrDefault(j => j.Id == id);
            
            if (journal == null)
                return Json(new { success = false, message = "السجل غير موجود" });

            return Json(new
            {
                success = true,
                data = new
                {
                    id = journal.Id,
                    customerId = journal.CustomerId,
                    customerName = journal.Customer != null ? journal.Customer.Name : null,
                    date = journal.Date.ToString("yyyy-MM-dd"),
                    credit = journal.Credit,
                    debit = journal.Debit,
                    currencyId = journal.CurrencyId,
                    sourceId = journal.SourceId,
                    note = journal.Note,
                    createdAt = journal.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    createdBy = journal.CreatedBy
                }
            });
        }

        [HttpGet]
        public IActionResult GetCustomers()
        {
            var data = _context.Customers
                .Where(c => c.Status == "فعال")
                .GroupBy(x => x.Name)
                .Select(g => new { id = g.Min(x => x.Id), name = g.Key })
                .OrderBy(x => x.name)
                .ToList();
            return Json(new { success = true, data });
        }

        [HttpGet]
        public IActionResult GetCurrencies()
        {
            var data = _context.Currencies
                .Where(c => c.IsActive)
                .GroupBy(c => c.Code)
                .Select(g => new {
                    id = g.Min(c => c.Id),
                    code = g.Key,
                    name = g.OrderBy(c => c.Id).Select(c => c.NameAr).FirstOrDefault()
                })
                .OrderBy(x => x.id)
                .ToList();

            return Json(new { success = true, data });
        }

        [HttpGet]
        public IActionResult GetSources()
        {
            // Get all accounts to build a full tree structure on client side
            // Or at least a flattened list with parent pointers
            
            var accounts = _context.Accounts
                .OrderBy(a => a.AccountNumber)
                .Select(a => new {
                    id = a.Id,
                    name = a.AccountName,
                    number = a.AccountNumber,
                    parentId = a.ParentId
                })
                .ToList();

            return Json(new { success = true, data = accounts });
        }

        public async Task<IActionResult> ProcessVoucher(int id)
        {
            var journal = await _context.CustomerJournals.FindAsync(id);
            if (journal != null)
            {
                // تنفيذ عملية معالجة السند
                // يمكن إضافة منطق إضافي هنا
            }
            return RedirectToAction("Index");
        }

        private bool CustomerJournalExists(int id)
        {
            return _context.CustomerJournals.Any(e => e.Id == id);
        }

        private static DateTime? SafeParseDate(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (DateTime.TryParse(s, out var d)) return d;
            return null;
        }

        private static decimal? SafeParseDecimal(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (decimal.TryParse(s, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var d)) return d;
            if (decimal.TryParse(s, out d)) return d;
            return null;
        }
        
        private static string TranslateDbError(Exception ex)
        {
            var baseEx = GetInnermostException(ex);
            var msg = baseEx.Message;
            if (baseEx is Npgsql.PostgresException pe)
            {
                switch (pe.SqlState)
                {
                    case "23503": // foreign_key_violation
                        if ((pe.ConstraintName ?? "").Contains("customer"))
                            return "فشل الحفظ: العميل المحدد غير موجود أو محذوف";
                        if ((pe.ConstraintName ?? "").Contains("currency"))
                            return "فشل الحفظ: العملة المحددة غير موجودة أو محذوفة";
                        if ((pe.ConstraintName ?? "").Contains("source"))
                            return "فشل الحفظ: المصدر المحدد غير موجود أو محذوف";
                        return "فشل الحفظ: مفتاح أجنبي غير صالح";
                    case "23502": // not_null_violation
                        return "فشل الحفظ: حقول مطلوبة فارغة (العميل/التاريخ/العملة/المصدر)";
                    case "23505": // unique_violation
                        return "فشل الحفظ: تعارض في قيمة فريدة";
                    case "23514": // check_violation
                        if ((pe.ConstraintName ?? "").Contains("chk_not_both_zero"))
                            return "فشل الحفظ: يجب أن يكون أحد المبلغين (دائن/مدين) أكبر من صفر";
                        if ((pe.ConstraintName ?? "").Contains("chk_credit_debit"))
                            return "فشل الحفظ: القيم المالية يجب أن تكون غير سالبة";
                        return "فشل الحفظ: كسر شرط منطقي (CHECK)";
                    case "22P02": // invalid_text_representation
                        return "فشل الحفظ: تنسيق غير صالح لأحد الحقول الرقمية/التاريخية";
                }
                return "فشل الحفظ: " + (pe.Detail ?? msg);
            }
            return "فشل الحفظ: " + msg;
        }
        
        private static Exception GetInnermostException(Exception ex)
        {
            while (ex.InnerException != null) ex = ex.InnerException;
            return ex;
        }

        private int GetDefaultCurrencyId()
        {
            var id = _context.Currencies
                .Where(c => c.IsActive)
                .OrderBy(c => c.Id)
                .Select(c => c.Id)
                .FirstOrDefault();
            if (id > 0) return id;
            id = _context.Currencies
                .OrderBy(c => c.Id)
                .Select(c => c.Id)
                .FirstOrDefault();
            return id;
        }

        public class CustomerJournalAjaxDto
        {
            public int CustomerId { get; set; }
            public string? Date { get; set; }
            public string? Credit { get; set; }
            public string? Debit { get; set; }
            public int CurrencyId { get; set; }
            public int SourceId { get; set; }
            public string? Note { get; set; }
        }

        public class CustomerJournalAjaxEditDto : CustomerJournalAjaxDto
        {
            public int Id { get; set; }
        }
    }
}
