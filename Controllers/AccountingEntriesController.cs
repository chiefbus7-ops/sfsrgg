using Microsoft.AspNetCore.Mvc;
using Glory77.Data;
using Glory77.Models;
using System.Linq;
using System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    public class AccountingEntriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountingEntriesController(ApplicationDbContext context)
        {
            _context = context;
            EnsureTable();
        }
        public IActionResult Index()
        {
            ViewData["Title"] = "القيود المحاسبية";
            return View();
        }
        public IActionResult Print(string? date = null, string? fromAccount = null, string? toAccount = null, decimal? minAmount = null, decimal? maxAmount = null)
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateEntryDto model)
        {
            if (ModelState.IsValid)
            {
                var dateText = model.date ?? model.transferDate;
                var amountText = model.fromAmount ?? model.amount;

                var nextNumber = (( _context.AccountingEntries.OrderByDescending(v => v.Id).FirstOrDefault()?.Id ?? 0 ) + 1).ToString();

                var entity = new AccountingEntry
                {
                    Number = nextNumber,
                    Date = SafeParseDate(dateText) ?? DateTime.UtcNow,
                    Type = model.voucherType ?? "قيد",
                    Status = "فعال",
                    Account = model.toAccount,
                    CostCenter = model.fromAccount,
                    Amount = SafeParseDecimal(amountText) ?? 0m,
                    FromCurrency = model.fromCurrency,
                    ToCurrency = model.toCurrency,
                    FxRate = SafeParseDecimal(model.exchangeRate),
                    FxEquivalent = SafeParseDecimal(model.equivalentAmount),
                    AmountInWords = model.amountInWords,
                    Reference = model.reference,
                    Statement = model.statement,
                    CreatedAt = DateTime.UtcNow
                };

                _context.AccountingEntries.Add(entity);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Edit(int id, object model)
        {
            if (ModelState.IsValid)
            {
                // تنفيذ عملية تحديث القيد المحاسبي
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            // تنفيذ عملية حذف القيد المحاسبي
            return RedirectToAction("Index");
        }

        public IActionResult JournalEntry()
        {
            ViewData["Title"] = "قيد يومية";
            return View();
        }

        public IActionResult TrialBalance()
        {
            ViewData["Title"] = "ميزان المراجعة";
            return View();
        }

        [HttpGet]
        public IActionResult List(string? date = null, string? fromAccount = null, string? toAccount = null, decimal? minAmount = null, decimal? maxAmount = null)
        {
            try
            {
                EnsureTable();
                var query = _context.AccountingEntries.AsQueryable();
                if (!string.IsNullOrWhiteSpace(date))
                {
                    var d = SafeParseDate(date);
                    if (d.HasValue)
                    {
                        var day = d.Value.Date;
                        query = query.Where(e => e.Date.Date == day);
                    }
                }
                if (!string.IsNullOrWhiteSpace(fromAccount))
                {
                    query = query.Where(e => (e.CostCenter ?? string.Empty) == fromAccount);
                }
                if (!string.IsNullOrWhiteSpace(toAccount))
                {
                    query = query.Where(e => (e.Account ?? string.Empty) == toAccount);
                }
                if (minAmount.HasValue)
                {
                    query = query.Where(e => e.Amount >= minAmount.Value);
                }
                if (maxAmount.HasValue)
                {
                    query = query.Where(e => e.Amount <= maxAmount.Value);
                }
                var dataRaw = query
                    .OrderByDescending(e => e.Id)
                    .Take(200)
                    .Select(e => new {
                        id = e.Id,
                        amount = e.Amount,
                        currency = e.ToCurrency ?? e.FromCurrency ?? "YER",
                        fromCurrency = e.FromCurrency ?? "YER",
                        toCurrency = e.ToCurrency ?? "YER",
                        exchangeRate = e.FxRate,
                        equivalentAmount = e.FxEquivalent,
                        amountInWords = e.AmountInWords ?? string.Empty,
                        fromAccount = e.CostCenter ?? string.Empty,
                        toAccount = e.Account ?? string.Empty,
                        statement = e.Statement ?? string.Empty,
                        date = e.Date.ToString("dd/MM/yyyy"),
                        createdAt = e.CreatedAt.ToString("dd/MM/yyyy"),
                        employeeNumber = e.CreatedAt.ToString("HH:mm")
                    }).ToList();
                var data = dataRaw.Select(d => new {
                        id = d.id,
                        amount = d.amount,
                        currency = d.currency,
                        fromCurrency = d.fromCurrency,
                        toCurrency = d.toCurrency,
                        exchangeRate = d.exchangeRate,
                        equivalentAmount = d.equivalentAmount,
                        amountInWords = d.amountInWords,
                        fromAccount = ResolveAccountDisplay(d.fromAccount),
                        toAccount = ResolveAccountDisplay(d.toAccount),
                        statement = d.statement,
                        date = d.date,
                        createdAt = d.createdAt,
                        employeeNumber = d.employeeNumber
                    }).ToList();
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = (ex.InnerException?.Message ?? ex.Message), error = ex.ToString() });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] CreateEntryDto dto)
        {
            try
            {
                EnsureTable();
                if (dto == null)
                    return Json(new { success = false, message = "بيانات غير صالحة" });

                var dateText = dto.date ?? dto.transferDate;
                var amountText = dto.fromAmount ?? dto.amount;
                var parsedDate = SafeParseDate(dateText);
                var parsedAmount = SafeParseDecimal(amountText);
                var parsedRate = SafeParseDecimal(dto.exchangeRate);

                if (!parsedDate.HasValue)
                    return Json(new { success = false, message = "التاريخ غير صالح" });
                if (!parsedAmount.HasValue || parsedAmount.Value <= 0m)
                    return Json(new { success = false, message = "المبلغ غير صالح" });

                var fromId = SafeParseInt(dto.fromAccount);
                var toId = SafeParseInt(dto.toAccount);
                if (!fromId.HasValue || !toId.HasValue || fromId.Value <= 0 || toId.Value <= 0)
                    return Json(new { success = false, message = "اختر الحسابات من الشجرة" });
                if (fromId.Value == toId.Value)
                    return Json(new { success = false, message = "لا يمكن أن يكون الحسابان متطابقين" });

                var fromAcc = await _context.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == fromId.Value);
                var toAcc = await _context.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == toId.Value);
                if (fromAcc == null || toAcc == null)
                    return Json(new { success = false, message = "الحساب غير موجود" });
                var fromHasChildren = await _context.Accounts.AsNoTracking().AnyAsync(a => a.ParentId == fromId.Value);
                var toHasChildren = await _context.Accounts.AsNoTracking().AnyAsync(a => a.ParentId == toId.Value);
                if (fromHasChildren || toHasChildren)
                    return Json(new { success = false, message = "يجب اختيار حساب فرعي (آخر مستوى)" });

                var fromCur = (dto.fromCurrency ?? string.Empty).Trim();
                var toCur = (dto.toCurrency ?? string.Empty).Trim();
                var isFx = !string.IsNullOrEmpty(fromCur) && !string.IsNullOrEmpty(toCur) && !string.Equals(fromCur, toCur, StringComparison.OrdinalIgnoreCase);
                if (isFx && (!parsedRate.HasValue || parsedRate.Value <= 0m))
                    return Json(new { success = false, message = "سعر التحويلة مطلوب" });

                var equivalent = isFx ? (parsedAmount!.Value * parsedRate!.Value) : parsedAmount!.Value;
                var baseCurrency = _context.BasicSettings.AsNoTracking().OrderByDescending(b => b.Id).FirstOrDefault()?.DefaultCurrency;
                if (string.IsNullOrWhiteSpace(baseCurrency))
                    baseCurrency = isFx ? toCur : (fromCur ?? toCur);

                var nextNumber = ((_context.AccountingEntries.OrderByDescending(v => v.Id).FirstOrDefault()?.Id ?? 0) + 1).ToString();

                await using var tx = await _context.Database.BeginTransactionAsync();
                try
                {
                    var entity = new AccountingEntry
                    {
                        Number = nextNumber,
                        Date = parsedDate!.Value,
                        Type = dto.voucherType ?? "قيد",
                        Status = "فعال",
                        Account = Trunc(dto.toAccount, 150),
                        CostCenter = Trunc(dto.fromAccount, 150),
                        Amount = parsedAmount!.Value,
                        FromCurrency = Trunc(dto.fromCurrency, 50),
                        ToCurrency = Trunc(dto.toCurrency, 50),
                        FxRate = isFx ? parsedRate : null,
                        FxEquivalent = isFx ? equivalent : null,
                        AmountInWords = Trunc(dto.amountInWords, 1000),
                        Reference = Trunc(dto.reference, 150),
                        Statement = Trunc(dto.statement, 500),
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.AccountingEntries.Add(entity);
                    await _context.SaveChangesAsync();

                    var header = new JournalEntry
                    {
                        EntryDate = entity.Date,
                        Description = entity.Statement ?? string.Empty,
                        CreatedBy = User?.Identity?.Name ?? "web"
                    };
                    _context.JournalEntries.Add(header);
                    await _context.SaveChangesAsync();

                    var debitLine = new JournalEntryDetail
                    {
                        JournalEntryId = header.Id,
                        AccountId = toId.Value,
                        Debit = equivalent,
                        Credit = 0m,
                        Currency = baseCurrency,
                        ExchangeRate = isFx ? entity.FxRate : null,
                        LineDescription = entity.Statement
                    };
                    var creditLine = new JournalEntryDetail
                    {
                        JournalEntryId = header.Id,
                        AccountId = fromId.Value,
                        Debit = 0m,
                        Credit = equivalent,
                        Currency = baseCurrency,
                        ExchangeRate = isFx ? entity.FxRate : null,
                        LineDescription = entity.Statement
                    };
                    _context.JournalEntryDetails.AddRange(debitLine, creditLine);
                    await _context.SaveChangesAsync();

                    var debits = debitLine.Debit;
                    var credits = creditLine.Credit;
                    if (debits != credits)
                    {
                        await tx.RollbackAsync();
                        return Json(new { success = false, message = "القيد غير متوازن" });
                    }

                    await tx.CommitAsync();
                    return Json(new { success = true, id = entity.Id });
                }
                catch (Exception inner)
                {
                    await tx.RollbackAsync();
                    var msg = inner.GetBaseException()?.Message ?? inner.Message;
                    return Json(new { success = false, message = msg });
                }
            }
            catch (Exception ex)
            {
                var msg = ex.GetBaseException()?.Message ?? ex.Message;
                return Json(new { success = false, message = msg });
            }
        }



        [HttpPost]
        public IActionResult EditAjax([FromBody] EditEntryDto dto)
        {
            EnsureTable();
            if (dto == null || dto.id <= 0)
                return Json(new { success = false, message = "معرّف غير صالح" });

            var entity = _context.AccountingEntries.FirstOrDefault(e => e.Id == dto.id);
            if (entity == null)
                return Json(new { success = false, message = "السند غير موجود" });

            entity.Type = dto.voucherType ?? entity.Type;
            var parsedEditDate = SafeParseDate(dto.date);
            if (parsedEditDate.HasValue) entity.Date = parsedEditDate.Value;
            var newAmount = SafeParseDecimal(dto.fromAmount) ?? SafeParseDecimal(dto.amount);
            if (newAmount.HasValue)
                entity.Amount = newAmount.Value;
            entity.Account = dto.toAccount ?? entity.Account;
            entity.CostCenter = dto.fromAccount ?? entity.CostCenter;
            entity.FromCurrency = dto.fromCurrency ?? entity.FromCurrency;
            entity.ToCurrency = dto.toCurrency ?? entity.ToCurrency;
            var newRate = SafeParseDecimal(dto.exchangeRate);
            if (newRate.HasValue)
                entity.FxRate = newRate.Value;
            if (entity.FxRate.HasValue && entity.Amount > 0m)
                entity.FxEquivalent = entity.Amount * entity.FxRate.Value;
            entity.AmountInWords = dto.amountInWords ?? entity.AmountInWords;
            entity.Statement = dto.statement ?? entity.Statement;
            entity.Reference = dto.reference ?? entity.Reference;

            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult GetEntry(int id)
        {
            EnsureTable();
            var entity = _context.AccountingEntries.AsNoTracking().FirstOrDefault(e => e.Id == id);
            if (entity == null)
                return Json(new { success = false, message = "السند غير موجود" });

            var data = new
            {
                id = entity.Id,
                number = entity.Number,
                date = entity.Date.ToString("yyyy-MM-dd"),
                amount = entity.Amount,
                fromAccount = ResolveAccountDisplay(entity.CostCenter),
                toAccount = ResolveAccountDisplay(entity.Account),
                rawFromAccount = entity.CostCenter,
                rawToAccount = entity.Account,
                currency = entity.ToCurrency ?? entity.FromCurrency ?? "YER",
                createdAt = entity.CreatedAt.ToString("dd/MM/yyyy"),
                employeeNumber = entity.CreatedAt.ToString("HH:mm"),
                fromCurrency = entity.FromCurrency ?? string.Empty,
                toCurrency = entity.ToCurrency ?? string.Empty,
                exchangeRate = entity.FxRate,
                equivalentAmount = entity.FxEquivalent,
                amountInWords = entity.AmountInWords ?? string.Empty,
                statement = entity.Statement ?? string.Empty,
                reference = entity.Reference ?? string.Empty,
                voucherType = entity.Type ?? string.Empty
            };

            return Json(new { success = true, data });
        }

        [HttpPost]
        public IActionResult DeleteAjax(int id)
        {
            EnsureTable();
            var entity = _context.AccountingEntries.FirstOrDefault(e => e.Id == id);
            if (entity == null)
                return Json(new { success = false, message = "السند غير موجود" });

            _context.AccountingEntries.Remove(entity);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult GetCustomers()
        {
            var customers = _context.Customers
                .AsNoTracking()
                .Where(c => c.Status == "فعال" || c.Status == "ÙØ¹Ø§Ù„")
                .OrderBy(c => c.Name)
                .Select(c => new
                {
                    id = c.Id,
                    number = c.Number,
                    name = c.Name
                })
                .ToList();

            return Json(new { success = true, data = customers });
        }

        private static DateTime? SafeParseDate(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) 
                return null;
            s = NormalizeDigits(s).Trim();
            if (DateTime.TryParse(s, out var d)) return ToUtc(d);
            try
            {
                var formats = new[] { "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "MM/dd/yyyy" };
                if (DateTime.TryParseExact(s, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dx))
                    return ToUtc(dx);
            }
            catch {}
            return null;
        }

        private static decimal? SafeParseDecimal(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) 
                return null;
            s = NormalizeDigits(s);
            var cleaned = new string(s.Select(ch => (char.IsDigit(ch) || ch == '.' || ch == ',' || ch == '-') ? (ch == ',' ? '.' : ch) : '\0').Where(c => c != '\0').ToArray());
            if (decimal.TryParse(cleaned, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var d)) return d;
            return null;
        }
        private static int? SafeParseInt(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            s = NormalizeDigits(s).Trim();
            if (int.TryParse(s, out var n)) return n;
            return null;
        }

        private static DateTime ToUtc(DateTime d)
        {
            if (d.Kind == DateTimeKind.Utc) return d;
            if (d.Kind == DateTimeKind.Unspecified) return DateTime.SpecifyKind(d, DateTimeKind.Utc);
            return d.ToUniversalTime();
        }

        private static string NormalizeDigits(string input)
        {
            if (string.IsNullOrEmpty(input)) return input ?? string.Empty;
            var arabicIndic = "٠١٢٣٤٥٦٧٨٩";
            var easternArabic = "۰۱۲۳۴۵۶۷۸۹";
            var sb = new System.Text.StringBuilder(input.Length);
            foreach (var ch in input)
            {
                var idx = arabicIndic.IndexOf(ch);
                if (idx >= 0) { sb.Append((char)('0' + idx)); continue; }
                idx = easternArabic.IndexOf(ch);
                if (idx >= 0) { sb.Append((char)('0' + idx)); continue; }
                sb.Append(ch);
            }
            return sb.ToString();
        }

        private static string? Trunc(string? s, int max)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.Length > max ? s.Substring(0, max) : s;
        }
        private string ResolveAccountDisplay(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            var v = value.Trim();
            if (int.TryParse(v, out var id))
            {
                var acc = _context.Accounts.AsNoTracking().FirstOrDefault(a => a.Id == id);
                if (acc != null) return $"{acc.AccountNumber} - {acc.AccountName}";
            }
            var byNumber = _context.Accounts.AsNoTracking().FirstOrDefault(a => a.AccountNumber == v);
            if (byNumber != null) return $"{byNumber.AccountNumber} - {byNumber.AccountName}";
            return v;
        }
        private void EnsureTable()
        {
            try
            {
                _context.Database.ExecuteSqlRaw(@"
                    CREATE TABLE IF NOT EXISTS accounting_entries (
                        id SERIAL PRIMARY KEY,
                        number TEXT NOT NULL,
                        date TIMESTAMP WITHOUT TIME ZONE NOT NULL,
                        type TEXT,
                        status TEXT,
                        account TEXT,
                        cost_center TEXT,
                        amount NUMERIC(18,2) DEFAULT 0,
                        reference TEXT,
                        statement TEXT,
                        created_at TIMESTAMP WITHOUT TIME ZONE NOT NULL
                    );
                ");
                _context.Database.ExecuteSqlRaw(@"
                    DO $$
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM information_schema.columns 
                            WHERE table_name = 'accounting_entries' AND column_name = 'from_currency'
                        ) THEN
                            ALTER TABLE accounting_entries ADD COLUMN from_currency TEXT;
                        END IF;
                        IF NOT EXISTS (
                            SELECT 1 FROM information_schema.columns 
                            WHERE table_name = 'accounting_entries' AND column_name = 'to_currency'
                        ) THEN
                            ALTER TABLE accounting_entries ADD COLUMN to_currency TEXT;
                        END IF;
                        IF NOT EXISTS (
                            SELECT 1 FROM information_schema.columns 
                            WHERE table_name = 'accounting_entries' AND column_name = 'fx_rate'
                        ) THEN
                            ALTER TABLE accounting_entries ADD COLUMN fx_rate NUMERIC(18,4);
                        END IF;
                        IF NOT EXISTS (
                            SELECT 1 FROM information_schema.columns 
                            WHERE table_name = 'accounting_entries' AND column_name = 'fx_equivalent'
                        ) THEN
                            ALTER TABLE accounting_entries ADD COLUMN fx_equivalent NUMERIC(18,2);
                        END IF;
                        IF NOT EXISTS (
                            SELECT 1 FROM information_schema.columns 
                            WHERE table_name = 'accounting_entries' AND column_name = 'amount_in_words'
                        ) THEN
                            ALTER TABLE accounting_entries ADD COLUMN amount_in_words TEXT;
                        END IF;
                    END $$;
                ");
            }
            catch { }
        }

        public class CreateEntryDto
        {
            public string? voucherType { get; set; }
            public string? date { get; set; }
            public string? fromAmount { get; set; }
            public string? amount { get; set; }
            public string? toAccount { get; set; }
            public string? financialCenter { get; set; }
            public string? reference { get; set; }
            public string? statement { get; set; }
            public string? fromCurrency { get; set; }
            public string? toCurrency { get; set; }
            public string? fromAccount { get; set; }
            public string? transferDate { get; set; }
            public string? exchangeRate { get; set; }
            public string? equivalentAmount { get; set; }
            public string? amountInWords { get; set; }
        }

        public class EditEntryDto : CreateEntryDto
        {
            public int id { get; set; }
        }

        public class CreateAccountingEntryDto
        {
            public string? fromAccount { get; set; }
            public string? toAccount { get; set; }
            public decimal? amount { get; set; }
            public string? fromCurrency { get; set; }
            public string? toCurrency { get; set; }
            public string? transferDate { get; set; }
            public string? statement { get; set; }
        }
    }
}
