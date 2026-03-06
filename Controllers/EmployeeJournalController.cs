using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASP.Net_Core_MVC.Full.Models;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers
{
    [Authorize]
    public class EmployeeJournalController : Controller
    {
        private readonly ApplicationDbContext _context;
        private sealed class EmployeeOption
        {
            public long Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        public EmployeeJournalController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string NormalizeArabicText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var normalized = text;

            // 1. Remove Control Characters (including ZWJ, ZWNJ, LRM, RLM)
            normalized = new string(normalized.Where(c => !char.IsControl(c)).ToArray());

            // 2. Remove specific hidden characters and Diacritics
            // \u064B-\u065F (Tashkeel), \u0670 (Superscript Alef)
            // \u200B-\u200F (Zero width chars), \u202A-\u202E (Directional formatting)
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"[\u064B-\u065F\u0670\u200B-\u200F\u202A-\u202E]", "");

            // 3. Normalize Alef (أ إ آ -> ا)
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"[\u0622\u0623\u0625\u0671]", "\u0627");

            // 4. Normalize Yeh (ى ي ی -> ي)
            // \u0649 (Alef Maqsura), \u064A (Yeh), \u06CC (Farsi Yeh)
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"[\u0649\u064A\u06CC]", "\u064A");

            // 5. Normalize Kaf (ك ک -> ك)
            // \u0643 (Arabic Kaf), \u06A9 (Farsi Keheh)
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"[\u0643\u06A9]", "\u0643");

            // 6. Normalize Teh Marbuta (ة -> ه)
            normalized = normalized.Replace('\u0629', '\u0647');

            // 7. Normalize Spaces (collapse multiple spaces, NBSP, tabs to single space)
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"[\s\u00A0]+", " ");

            return normalized.Trim().ToLowerInvariant();
        }

        public IActionResult Index()
        {
            // قائمة الموظفين تُجلب من صفحة الموظفين فقط (Employees/GetEmployees) — لا تكرار
            ViewBag.EmployeeOptions = new List<SelectListItem>();
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetEmployeeJournals()
        {
            try
            {
                var journals = await _context.EmployeeJournals
                    .Join(_context.Employees,
                        journal => journal.EmployeeId,
                        employee => employee.Id,
                        (journal, employee) => new { journal, employee })
                    .Select(x => new
                    {
                        Id = x.journal.Id,
                        EmployeeId = x.journal.EmployeeId,
                        EmployeeName = x.employee.FullName,
                        Date = x.journal.Date.ToString("dd/MM/yyyy"),
                        RawDate = x.journal.Date,
                        Amount = x.journal.Debit > 0 ? x.journal.Debit : x.journal.Credit,
                        Debit = x.journal.Debit,
                        Credit = x.journal.Credit,
                        Difference = x.journal.Debit - x.journal.Credit,
                        TransactionType = x.journal.Debit > 0 ? "Debit" : "Credit",
                        TypeName = x.journal.Debit > 0 ? "مدين" : "دائن",
                        IsDeposit = x.journal.IsDeposit,
                        DepositAmount = x.journal.DepositAmount,
                        Note = x.journal.Note,
                        Actions = ""
                    })
                    .OrderByDescending(x => x.RawDate)
                    .ToListAsync();

                return Json(new { data = journals });
            }
            catch (Exception ex)
            {
                return Json(new { data = Array.Empty<object>(), error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeJournal model)
        {
            if (ModelState.IsValid)
            {
                if ((model.Credit > 0 && model.Debit > 0) || (model.Credit <= 0 && model.Debit <= 0))
                {
                    return Json(new { success = false, message = "يجب إدخال أحد المبلغين فقط (دائن أو مدين) وبقيمة أكبر من صفر" });
                }
                if (model.IsDeposit && (model.DepositAmount ?? 0) <= 0)
                {
                    return Json(new { success = false, message = "عند وجود مبلغ تأمين يجب أن يكون أكبر من صفر" });
                }
                if (!model.IsDeposit)
                {
                    model.DepositAmount = 0;
                }
                if (model.Date.Kind == DateTimeKind.Local)
                {
                    model.Date = model.Date.ToUniversalTime();
                }
                else if (model.Date.Kind == DateTimeKind.Unspecified)
                {
                    model.Date = DateTime.SpecifyKind(model.Date, DateTimeKind.Utc);
                }

                model.CreatedAt = DateTime.UtcNow;
                model.CreatedBy = User?.Identity?.Name ?? "system";
                _context.EmployeeJournals.Add(model);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "تم حفظ اليومية بنجاح!" });
            }
            return Json(new { success = false, message = "خطأ في البيانات المدخلة" });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [FromBody] EmployeeJournal model)
        {
            if (id != model.Id)
            {
                return Json(new { success = false, message = "معرف غير صحيح" });
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = await _context.EmployeeJournals.FindAsync(id);
                    if (entity == null)
                    {
                        return Json(new { success = false, message = "اليومية غير موجودة" });
                    }
                    if ((model.Credit > 0 && model.Debit > 0) || (model.Credit <= 0 && model.Debit <= 0))
                    {
                        return Json(new { success = false, message = "يجب إدخال أحد المبلغين فقط (دائن أو مدين) وبقيمة أكبر من صفر" });
                    }
                    if (model.IsDeposit && (model.DepositAmount ?? 0) <= 0)
                    {
                        return Json(new { success = false, message = "عند وجود مبلغ تأمين يجب أن يكون أكبر من صفر" });
                    }
                    if (!model.IsDeposit)
                    {
                        model.DepositAmount = 0;
                    }
                    if (model.Date.Kind == DateTimeKind.Local)
                    {
                        model.Date = model.Date.ToUniversalTime();
                    }
                    else if (model.Date.Kind == DateTimeKind.Unspecified)
                    {
                        model.Date = DateTime.SpecifyKind(model.Date, DateTimeKind.Utc);
                    }

                    entity.EmployeeId = model.EmployeeId;
                    entity.Date = model.Date;
                    entity.Credit = model.Credit;
                    entity.Debit = model.Debit;
                    entity.IsDeposit = model.IsDeposit;
                    entity.DepositAmount = model.DepositAmount ?? 0;
                    entity.Note = model.Note;
                    entity.UpdatedAt = DateTime.UtcNow;
                    _context.Update(entity);
                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "تم تحديث اليومية بنجاح!" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeJournalExists(model.Id))
                    {
                        return Json(new { success = false, message = "اليومية غير موجودة" });
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return Json(new { success = false, message = "خطأ في البيانات المدخلة" });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var journal = await _context.EmployeeJournals.FindAsync(id);
            if (journal == null)
            {
                return Json(new { success = false, message = "اليومية غير موجودة" });
            }

            _context.EmployeeJournals.Remove(journal);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "تم حذف اليومية بنجاح!" });
        }

        private bool EmployeeJournalExists(int id)
        {
            return _context.EmployeeJournals.Any(e => e.Id == id);
        }
    }
}
