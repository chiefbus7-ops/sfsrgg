using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using Glory77.Services;
using Microsoft.Extensions.Configuration;

namespace Inspinia.Controllers
{
    [Authorize]
    public class OpeningBalancesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IVoucherSequenceService _seq;
        private readonly IConfiguration _cfg;
        private const string VoucherType = "OPENING_BALANCE";

        public OpeningBalancesController(ApplicationDbContext db, IVoucherSequenceService seq, IConfiguration cfg)
        {
            _db = db;
            _seq = seq;
            _cfg = cfg;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> List(int? voucherId = null)
        {
            IQueryable<VoucherEntry> query = _db.VoucherEntries
                .AsNoTracking()
                .Include(e => e.Voucher)
                .Where(e => e.Voucher.VoucherType == VoucherType)
                .Where(e => (e.AccountType ?? "").Trim() != "AUTO_BALANCE");
            
            // إذا تم تمرير voucherId، فلتر حسبه
            if (voucherId.HasValue && voucherId.Value > 0)
            {
                query = query.Where(e => e.VoucherId == voucherId.Value);
            }
            
            var grouped = await query
                .GroupBy(e => new { e.VoucherId, e.AccountId, e.Currency })
                .Select(g => new
                {
                    voucherId = g.Key.VoucherId,
                    id = g.Min(x => x.Id),
                    accountId = g.Key.AccountId,
                    currency = g.Key.Currency,
                    debit = g.Sum(x => x.Debit),
                    credit = g.Sum(x => x.Credit)
                })
                .OrderByDescending(x => x.voucherId)
                .ThenBy(x => x.id)
                .ToListAsync();

            var accounts = await _db.Accounts.AsNoTracking()
                .Select(a => new { a.Id, a.AccountName })
                .ToDictionaryAsync(a => a.Id, a => a.AccountName);

            var vouchers = await _db.Vouchers
                .AsNoTracking()
                .Where(v => v.VoucherType == VoucherType)
                .Select(v => new { v.Id, v.VoucherNumber, v.VoucherDate })
                .ToDictionaryAsync(v => v.Id, v => new { v.VoucherNumber, v.VoucherDate });

            var data = grouped.Select(e => new
            {
                id = e.id,
                voucherId = e.voucherId,
                voucherNumber = vouchers.ContainsKey(e.voucherId) ? vouchers[e.voucherId].VoucherNumber : "",
                voucherDate = vouchers.ContainsKey(e.voucherId) ? vouchers[e.voucherId].VoucherDate.ToString("dd/MM/yyyy") : "",
                account = accounts.ContainsKey(e.accountId) ? accounts[e.accountId] : $"حساب #{e.accountId}",
                debit = e.debit,
                credit = e.credit,
                currency = e.currency
            }).ToList();

            return Json(new { success = true, data });
        }
        
        [HttpGet]
        public async Task<IActionResult> ByAccount(int accountId)
        {
            if (accountId <= 0)
                return Json(new { success = false, message = "accountId غير صالح" });
            
            var currencies = await _db.Currencies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .Select(c => new CurrencyDto
                {
                    code = (c.Code ?? "").Trim().ToUpper(),
                    name = (c.NameAr ?? c.NameEn ?? c.Code)
                })
                .OrderBy(x => x.code)
                .ToListAsync();
            
            return Json(new { success = true, data = currencies });
        }
        
        [HttpGet]
        public async Task<IActionResult> GetCurrencies()
        {
            var currencies = await _db.Currencies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .Select(c => new CurrencyDto
                {
                    code = (c.Code ?? "").Trim().ToUpper(),
                    name = (c.NameAr ?? c.NameEn ?? c.Code)
                })
                .OrderBy(x => x.code)
                .ToListAsync();
            
            return Json(new { success = true, data = currencies });
        }
        
        [HttpGet]
        public async Task<IActionResult> GetVoucher(int voucherId)
        {
            try
            {
                if (voucherId <= 0)
                    return Json(new { success = false, message = "معرّف السند غير صالح" });
                
                var voucher = await _db.Vouchers
                    .AsNoTracking()
                    .Where(v => v.Id == voucherId && v.VoucherType == VoucherType)
                    .Select(v => new
                    {
                        id = v.Id,
                        voucherNumber = v.VoucherNumber,
                        voucherDate = v.VoucherDate,
                        statement = v.Statement,
                        createdBy = v.CreatedBy,
                        createdAt = v.CreatedAt
                    })
                    .FirstOrDefaultAsync();
                
                if (voucher == null)
                    return Json(new { success = false, message = "السند غير موجود" });
                
                // جلب القيود
                var entries = await _db.VoucherEntries
                    .AsNoTracking()
                    .Where(e => e.VoucherId == voucherId && (e.AccountType == null || e.AccountType != "AUTO_BALANCE"))
                    .Select(e => new
                    {
                        id = e.Id,
                        accountId = e.AccountId,
                        currency = e.Currency,
                        debit = e.Debit,
                        credit = e.Credit,
                        memo = e.Statement
                    })
                    .ToListAsync();
                
                var accounts = await _db.Accounts
                    .AsNoTracking()
                    .Where(a => entries.Select(e => e.accountId).Contains(a.Id))
                    .Select(a => new { a.Id, a.AccountName })
                    .ToDictionaryAsync(a => a.Id, a => a.AccountName);
                
                var data = new
                {
                    voucher = new
                    {
                        id = voucher.id,
                        voucherNumber = voucher.voucherNumber,
                        voucherDate = voucher.voucherDate.ToString("dd/MM/yyyy"),
                        statement = voucher.statement,
                        createdBy = voucher.createdBy,
                        createdAt = voucher.createdAt
                    },
                    entries = entries.Select(e => new
                    {
                        id = e.id,
                        accountId = e.accountId,
                        account = accounts.ContainsKey(e.accountId) ? accounts[e.accountId] : $"حساب #{e.accountId}",
                        currency = e.currency,
                        debit = e.debit,
                        credit = e.credit,
                        memo = e.memo
                    }).ToList()
                };
                
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> EnsureCashBoxesTable()
        {
            try
            {
                // التحقق من وجود الجدول وإنشاؤه إذا لم يكن موجوداً
                var sql = @"
                    DO $$
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM information_schema.tables 
                            WHERE table_name = 'cash_boxes'
                        ) THEN
                            CREATE TABLE cash_boxes (
                                ""Id"" SERIAL PRIMARY KEY,
                                ""Name"" VARCHAR(200) NOT NULL,
                                ""Code"" VARCHAR(50),
                                ""Description"" VARCHAR(500),
                                ""AccountId"" INTEGER NULL
                            );
                            
                            CREATE INDEX idx_cash_boxes_code ON cash_boxes (""Code"");
                            CREATE INDEX IX_cash_boxes_AccountId ON cash_boxes (""AccountId"");
                            
                            IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Accounts') THEN
                                ALTER TABLE cash_boxes
                                ADD CONSTRAINT FK_cash_boxes_Accounts_AccountId
                                FOREIGN KEY (""AccountId"")
                                REFERENCES ""Accounts"" (""Id"")
                                ON DELETE RESTRICT;
                            END IF;
                        ELSE
                            IF NOT EXISTS (
                                SELECT 1 FROM information_schema.columns 
                                WHERE table_name = 'cash_boxes' AND column_name = 'AccountId'
                            ) THEN
                                ALTER TABLE cash_boxes ADD COLUMN ""AccountId"" INTEGER NULL;
                                CREATE INDEX IF NOT EXISTS IX_cash_boxes_AccountId ON cash_boxes (""AccountId"");
                                
                                IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Accounts') THEN
                                    IF NOT EXISTS (
                                        SELECT 1 FROM information_schema.table_constraints
                                        WHERE constraint_type = 'FOREIGN KEY'
                                          AND lower(constraint_name) = 'fk_cash_boxes_accounts_accountid'
                                    ) THEN
                                        ALTER TABLE cash_boxes
                                        ADD CONSTRAINT FK_cash_boxes_Accounts_AccountId
                                        FOREIGN KEY (""AccountId"")
                                        REFERENCES ""Accounts"" (""Id"")
                                        ON DELETE RESTRICT;
                                    END IF;
                                END IF;
                            END IF;
                        END IF;
                    END $$;";
                
                await _db.Database.ExecuteSqlRawAsync(sql);
                
                // محاولة التحقق من الجدول عن طريق محاولة الوصول إليه
                try
                {
                    var testQuery = await _db.CashBoxes.CountAsync();
                    return Json(new { 
                        success = true, 
                        message = "تم إنشاء/تحديث جدول cash_boxes بنجاح",
                        verified = true
                    });
                }
                catch
                {
                    return Json(new { 
                        success = true, 
                        message = "تم تنفيذ السكريبت، لكن التحقق من الجدول فشل. يرجى التحقق يدوياً.",
                        verified = false
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> VerifyCashBoxesTable()
        {
            try
            {
                // محاولة الوصول إلى الجدول
                var count = await _db.CashBoxes.CountAsync();
                return Json(new { 
                    success = true, 
                    tableExists = true,
                    recordCount = count,
                    message = "الجدول موجود ويعمل بشكل صحيح"
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    tableExists = false,
                    message = ex.Message 
                });

            }
        }
        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOpeningBalanceDto model)
        {
            try
            {
                if (model == null || model.entries == null)
                    return BadRequest(new { success = false, message = "بيانات غير صالحة" });

                var accountIds = model.entries.Where(x => x.accountId > 0).Select(x => x.accountId).Distinct().ToList();
                var accMap = await _db.Accounts.AsNoTracking()
                    .Where(a => accountIds.Contains(a.Id))
                    .Select(a => new { a.Id, a.Currency })
                    .ToDictionaryAsync(x => x.Id, x => (x.Currency ?? "").Trim().ToUpperInvariant());

                var lines = model.entries
                    .Where(x => x.accountId > 0 && (((x.debit ?? 0) > 0) || ((x.credit ?? 0) > 0)))
                    .Select(x => new
                    {
                        accountId = x.accountId,
                        currency = !string.IsNullOrWhiteSpace(x.currency)
                            ? (x.currency ?? "").Trim().ToUpperInvariant()
                            : (accMap.TryGetValue(x.accountId, out var cur) ? cur : ""),
                        debit = (decimal)(x.debit ?? 0),
                        credit = (decimal)(x.credit ?? 0),
                        memo = x.memo
                    })
                    .Where(x => !string.IsNullOrWhiteSpace(x.currency))
                    .ToList();

            // منع التكرار ودمج الحسابات المتشابهة
                lines = lines
                    .GroupBy(x => new { x.accountId, x.currency, memo = (x.memo ?? "").Trim() })
                    .Select(g => new
                    {
                        accountId = g.Key.accountId,
                        currency = g.Key.currency,
                        debit = g.Sum(z => z.debit),
                        credit = g.Sum(z => z.credit),
                        memo = g.Key.memo
                    })
                    .Where(x => ((x.debit > 0) || (x.credit > 0)))
                    .ToList();

            // التحقق من أن السطر ما زال إما مدين أو دائن
            if (!lines.Any())
                return Json(new { success = false, message = "لا توجد قيود صالحة بعد دمج التكرارات" });

            DateTime voucherDate = DateTime.UtcNow;
            var dateStr = model.header?.date?.Trim();
            if (!string.IsNullOrWhiteSpace(dateStr))
            {
                DateTime parsed;
                var formats = new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };
                if (DateTime.TryParseExact(dateStr, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                {
                    // تحويل إلى UTC إذا كان Kind = Unspecified
                    if (parsed.Kind == DateTimeKind.Unspecified)
                        voucherDate = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
                    else if (parsed.Kind == DateTimeKind.Local)
                        voucherDate = parsed.ToUniversalTime();
                    else
                        voucherDate = parsed;
                }
                else if (DateTime.TryParse(dateStr, CultureInfo.GetCultureInfo("ar-EG"), DateTimeStyles.None, out parsed))
                {
                    // تحويل إلى UTC إذا كان Kind = Unspecified
                    if (parsed.Kind == DateTimeKind.Unspecified)
                        voucherDate = DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
                    else if (parsed.Kind == DateTimeKind.Local)
                        voucherDate = parsed.ToUniversalTime();
                    else
                        voucherDate = parsed;
                }
            }
            
            // التأكد النهائي من أن voucherDate هو UTC
            if (voucherDate.Kind == DateTimeKind.Unspecified)
                voucherDate = DateTime.SpecifyKind(voucherDate, DateTimeKind.Utc);
            else if (voucherDate.Kind == DateTimeKind.Local)
                voucherDate = voucherDate.ToUniversalTime();

            var next = await _seq.GetNextVoucherNumberAsync(VoucherType);
            var number = next.number.ToString("D6");

            var voucher = new Voucher
            {
                VoucherNumber = number,
                Sequence = next.sequence,
                VoucherType = VoucherType,
                VoucherDate = voucherDate, // الآن مؤكد أنه UTC
                Statement = model.header?.memo,
                CreatedBy = User?.Identity?.Name ?? "system",
                CreatedAt = DateTime.UtcNow // بالفعل UTC
            };

            foreach (var line in lines)
            {
                voucher.Entries.Add(new VoucherEntry
                {
                    AccountId = line.accountId,
                    Debit = line.debit,
                    Credit = line.credit,
                    Currency = line.currency,
                    Statement = line.memo,
                    AccountType = "USER",
                    ExchangeRate = 1m,
                    CostCenter = null,
                    CustomerId = null
                });
            }

            const decimal eps = 0.0001m;
            // Resolve Opening Balance Equity account from config:
            // Prefer ID via Accounting:OpeningBalanceEquityAccountId, or fallback to number via Accounting:OpeningBalanceEquityAccountNumber
            int equityAccId = _cfg.GetValue<int?>("Accounting:OpeningBalanceEquityAccountId") ?? 0;
            if (equityAccId <= 0)
            {
                var equityAccNumber = _cfg.GetValue<string>("Accounting:OpeningBalanceEquityAccountNumber");
                if (!string.IsNullOrWhiteSpace(equityAccNumber))
                {
                    var foundByNumber = await _db.Accounts.AsNoTracking()
                        .FirstOrDefaultAsync(a => (a.AccountNumber ?? "").Trim() == equityAccNumber.Trim());
                    if (foundByNumber != null)
                    {
                        equityAccId = foundByNumber.Id;
                    }
                    else
                    {
                        try
                        {
                            var box = await _db.CashBoxes.AsNoTracking()
                                .FirstOrDefaultAsync(cb => (cb.Code ?? "").Trim() == equityAccNumber.Trim() && cb.AccountId != null);
                            if (box != null) equityAccId = box.AccountId.Value;
                        }
                        catch (Exception)
                        {
                            // جدول cash_boxes غير موجود - تجاهل البحث في الصندوق
                        }
                    }
                }
            }
            else
            {
                // If an ID is provided but doesn't exist, try interpreting it as account number
                var existsById = await _db.Accounts.AsNoTracking().AnyAsync(a => a.Id == equityAccId);
                if (!existsById)
                {
                    var tryAsNumber = await _db.Accounts.AsNoTracking().FirstOrDefaultAsync(a => (a.AccountNumber ?? "").Trim() == equityAccId.ToString());
                    if (tryAsNumber != null) equityAccId = tryAsNumber.Id;
                }
            }
            if (equityAccId <= 0)
            {
                var rule = await _db.ReservedAccountRules.AsNoTracking()
                    .Where(r => r.IsActive)
                    .FirstOrDefaultAsync(r => (r.AccountName ?? "").Contains("الأرصدة الافتتاحية")
                                              || (r.AccountName ?? "").ToLower().Contains("opening balance"));
                if (rule != null && !string.IsNullOrWhiteSpace(rule.ForcedAccountNumber))
                {
                    var byRule = await _db.Accounts.AsNoTracking()
                        .FirstOrDefaultAsync(a => (a.AccountNumber ?? "").Trim() == rule.ForcedAccountNumber.Trim());
                    if (byRule != null)
                    {
                        equityAccId = byRule.Id;
                    }
                    else
                    {
                        try
                        {
                            var boxByRule = await _db.CashBoxes.AsNoTracking()
                                .FirstOrDefaultAsync(cb => (cb.Code ?? "").Trim() == rule.ForcedAccountNumber.Trim() && cb.AccountId != null);
                            if (boxByRule != null) equityAccId = boxByRule.AccountId.Value;
                        }
                        catch (Exception)
                        {
                            // جدول cash_boxes غير موجود - تجاهل البحث في الصندوق
                        }
                    }
                }
            }
            if (equityAccId <= 0)
            {
                var byArabicName = await _db.Accounts.AsNoTracking()
                    .FirstOrDefaultAsync(a => (a.AccountName ?? "").Contains("الأرصدة الافتتاحية"));
                if (byArabicName != null) equityAccId = byArabicName.Id;
            }
            if (equityAccId <= 0)
            {
                var byArabicKeyword = await _db.Accounts.AsNoTracking()
                    .FirstOrDefaultAsync(a => (a.AccountName ?? "").Contains("افتتاح"));
                if (byArabicKeyword != null) equityAccId = byArabicKeyword.Id;
            }
            if (equityAccId <= 0)
            {
                var byEnglishName = await _db.Accounts.AsNoTracking()
                    .FirstOrDefaultAsync(a => (a.AccountName ?? "").ToLower().Contains("opening balance"));
                if (byEnglishName != null) equityAccId = byEnglishName.Id;
            }

            var currencies = lines.GroupBy(x => x.currency).ToList();
            foreach (var g in currencies)
            {
                var td = g.Sum(x => x.debit);
                var tc = g.Sum(x => x.credit);
                var diff = td - tc;
                if (Math.Abs(diff) > eps)
                {
                    if (equityAccId <= 0 || !await _db.Accounts.AnyAsync(a => a.Id == equityAccId))
                    {
                        return Json(new { success = false, message = "لم يتم ضبط حساب تسوية الافتتاحية. فضلاً عيّن أحد المفاتيح التالية: Accounting:OpeningBalanceEquityAccountId (معرّف الحساب) أو Accounting:OpeningBalanceEquityAccountNumber (رقم الحساب)." });
                    }
                    var targetAccountId = equityAccId;
                    var childByCurrency = await _db.Accounts.AsNoTracking()
                        .FirstOrDefaultAsync(a => a.ParentId == equityAccId && (a.Currency ?? "") == g.Key);
                    if (childByCurrency != null)
                    {
                        targetAccountId = childByCurrency.Id;
                    }
                    else
                    {
                        var anyChild = await _db.Accounts.AsNoTracking()
                            .Where(a => a.ParentId == equityAccId)
                            .OrderBy(a => a.Id)
                            .FirstOrDefaultAsync();
                        if (anyChild != null)
                        {
                            targetAccountId = anyChild.Id;
                        }
                        else
                        {
                            return Json(new { success = false, message = $"لا يوجد حساب فرعي للأرصدة الافتتاحية للعملة {g.Key}. فضلاً أنشئ حساباً فرعياً تحت الحساب الرئيسي أو عيّن رقم الحساب الفرعي في الإعدادات." });
                        }
                    }
                    voucher.Entries.Add(new VoucherEntry
                    {
                        AccountId = targetAccountId,
                        Currency = g.Key,
                        Debit = diff < 0 ? Math.Abs(diff) : 0,
                        Credit = diff > 0 ? diff : 0,
                        Statement = "تسوية الأرصدة الافتتاحية",
                        AccountType = "AUTO_BALANCE"
                    });
                }
            }

                try
                {
                    // التأكد من أن جدول cash_boxes موجود قبل الحفظ
                    try
                    {
                        await _db.CashBoxes.CountAsync();
                    }
                    catch
                    {
                        // إذا كان الجدول غير موجود، أنشئه
                        var sql = @"
                            DO $$
                            BEGIN
                                IF NOT EXISTS (
                                    SELECT 1 FROM information_schema.tables 
                                    WHERE table_name = 'cash_boxes'
                                ) THEN
                                    CREATE TABLE cash_boxes (
                                        ""Id"" SERIAL PRIMARY KEY,
                                        ""Name"" VARCHAR(200) NOT NULL,
                                        ""Code"" VARCHAR(50),
                                        ""Description"" VARCHAR(500),
                                        ""AccountId"" INTEGER NULL
                                    );
                                    
                                    CREATE INDEX idx_cash_boxes_code ON cash_boxes (""Code"");
                                    CREATE INDEX IX_cash_boxes_AccountId ON cash_boxes (""AccountId"");
                                    
                                    IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Accounts') THEN
                                        ALTER TABLE cash_boxes
                                        ADD CONSTRAINT FK_cash_boxes_Accounts_AccountId
                                        FOREIGN KEY (""AccountId"")
                                        REFERENCES ""Accounts"" (""Id"")
                                        ON DELETE RESTRICT;
                                    END IF;
                                ELSE
                                    IF NOT EXISTS (
                                        SELECT 1 FROM information_schema.columns 
                                        WHERE table_name = 'cash_boxes' AND column_name = 'AccountId'
                                    ) THEN
                                        ALTER TABLE cash_boxes ADD COLUMN ""AccountId"" INTEGER NULL;
                                        CREATE INDEX IF NOT EXISTS IX_cash_boxes_AccountId ON cash_boxes (""AccountId"");
                                        
                                        IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Accounts') THEN
                                            IF NOT EXISTS (
                                                SELECT 1 FROM information_schema.table_constraints
                                                WHERE constraint_type = 'FOREIGN KEY'
                                                  AND lower(constraint_name) = 'fk_cash_boxes_accounts_accountid'
                                            ) THEN
                                                ALTER TABLE cash_boxes
                                                ADD CONSTRAINT FK_cash_boxes_Accounts_AccountId
                                                FOREIGN KEY (""AccountId"")
                                                REFERENCES ""Accounts"" (""Id"")
                                                ON DELETE RESTRICT;
                                            END IF;
                                        END IF;
                                    END IF;
                                END IF;
                            END $$;";
                        await _db.Database.ExecuteSqlRawAsync(sql);
                    }
                    
                    _db.Vouchers.Add(voucher);
                    await _db.SaveChangesAsync();
                    await _seq.CommitSequenceAsync(VoucherType, next.sequence);
                    return Json(new { success = true, id = voucher.Id });
                }
                catch (Exception ex)
                {
                    // معالجة أفضل للأخطاء لعرض الخطأ الدقيق
                    var errorMessage = ex.Message;
                    var innerEx = ex.InnerException;
                    var fullError = new System.Text.StringBuilder();
                    fullError.AppendLine(errorMessage);
                    
                    while (innerEx != null)
                    {
                        fullError.AppendLine($"Inner: {innerEx.Message}");
                        if (innerEx is Npgsql.PostgresException pgEx)
                        {
                            fullError.AppendLine($"PostgreSQL Error: {pgEx.SqlState} - {pgEx.Message}");
                            fullError.AppendLine($"Position: {pgEx.Position}");
                        }
                        innerEx = innerEx.InnerException;
                    }
                    
                    // إذا كان الخطأ متعلق بجدول cash_boxes، حاول إنشاؤه
                    if (errorMessage.Contains("cash_boxes") || errorMessage.Contains("42P01") || 
                        (innerEx != null && innerEx.Message.Contains("cash_boxes")))
                    {
                        try
                        {
                            var sql = @"
                                DO $$
                                BEGIN
                                    IF NOT EXISTS (
                                        SELECT 1 FROM information_schema.tables 
                                        WHERE table_name = 'cash_boxes'
                                    ) THEN
                                        CREATE TABLE cash_boxes (
                                            ""Id"" SERIAL PRIMARY KEY,
                                            ""Name"" VARCHAR(200) NOT NULL,
                                            ""Code"" VARCHAR(50),
                                            ""Description"" VARCHAR(500),
                                            ""AccountId"" INTEGER NULL
                                        );
                                        
                                        CREATE INDEX idx_cash_boxes_code ON cash_boxes (""Code"");
                                        CREATE INDEX IX_cash_boxes_AccountId ON cash_boxes (""AccountId"");
                                        
                                        IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'Accounts') THEN
                                            ALTER TABLE cash_boxes
                                            ADD CONSTRAINT FK_cash_boxes_Accounts_AccountId
                                            FOREIGN KEY (""AccountId"")
                                            REFERENCES ""Accounts"" (""Id"")
                                            ON DELETE RESTRICT;
                                        END IF;
                                    END IF;
                                END $$;";
                            await _db.Database.ExecuteSqlRawAsync(sql);
                            
                            // إعادة المحاولة
                            _db.Vouchers.Add(voucher);
                            await _db.SaveChangesAsync();
                            await _seq.CommitSequenceAsync(VoucherType, next.sequence);
                            return Json(new { success = true, id = voucher.Id, message = "تم الحفظ بعد إنشاء الجدول" });
                        }
                        catch (Exception retryEx)
                        {
                            var retryError = retryEx.Message;
                            var retryInner = retryEx.InnerException;
                            while (retryInner != null)
                            {
                                retryError += " | " + retryInner.Message;
                                retryInner = retryInner.InnerException;
                            }
                            return Json(new { success = false, message = $"خطأ بعد إعادة المحاولة: {retryError}", originalError = fullError.ToString() });
                        }
                    }
                    
                    return Json(new { success = false, message = fullError.ToString() });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var entry = await _db.VoucherEntries.Include(e => e.Voucher).FirstOrDefaultAsync(x => x.Id == id);
            if (entry == null) return Json(new { success = false, message = "السجل غير موجود" });

            var voucherId = entry.VoucherId;
            var currency = entry.Currency;

            // 1. حذف كل القيود المرتبطة بنفس التجميع (نفس السند، الحساب، العملة)
            var userEntriesToDelete = await _db.VoucherEntries
                .Where(x => x.VoucherId == voucherId && x.AccountId == entry.AccountId && x.Currency == currency)
                .ToListAsync();

            _db.VoucherEntries.RemoveRange(userEntriesToDelete);
            await _db.SaveChangesAsync(); // حفظ الحذف أولاً لضمان دقة الحسابات التالية

            // 2. إعادة حساب التوازن للعملة في هذا السند
            // جلب القيود المتبقية (غير المحذوفة) التي ليست تسوية
            var remainingUserEntries = await _db.VoucherEntries
                .Where(x => x.VoucherId == voucherId && x.Currency == currency && (x.AccountType == null || x.AccountType != "AUTO_BALANCE"))
                .ToListAsync();

            var td = remainingUserEntries.Sum(x => x.Debit);
            var tc = remainingUserEntries.Sum(x => x.Credit);
            var diff = td - tc;

            // 3. تحديث أو حذف قيد التسوية (AUTO_BALANCE)
            var autoBalanceEntry = await _db.VoucherEntries
                .FirstOrDefaultAsync(x => x.VoucherId == voucherId && x.Currency == currency && x.AccountType == "AUTO_BALANCE");

            if (autoBalanceEntry != null)
            {
                if (Math.Abs(diff) > 0.0001m)
                {
                    // تحديث المبلغ
                    autoBalanceEntry.Debit = diff < 0 ? Math.Abs(diff) : 0;
                    autoBalanceEntry.Credit = diff > 0 ? diff : 0;
                    _db.VoucherEntries.Update(autoBalanceEntry);
                }
                else
                {
                    // الحذف إذا أصبح الفرق صفراً
                    _db.VoucherEntries.Remove(autoBalanceEntry);
                }
                await _db.SaveChangesAsync();
            }

            // 4. التحقق مما إذا كان السند قد أصبح فارغاً تماماً
            var entriesCount = await _db.VoucherEntries.CountAsync(x => x.VoucherId == voucherId);
            if (entriesCount == 0)
            {
                var voucher = await _db.Vouchers.FindAsync(voucherId);
                if (voucher != null)
                {
                    _db.Vouchers.Remove(voucher);
                    await _db.SaveChangesAsync();
                }
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromBody] EditOpeningBalanceDto model)
        {
            try
            {
                if (model == null || model.voucherId <= 0)
                    return Json(new { success = false, message = "معرّف السند غير صالح" });

                if (model.entries == null || !model.entries.Any())
                    return Json(new { success = false, message = "لا توجد قيود للتعديل" });

                // جلب السند الموجود
                var voucher = await _db.Vouchers
                    .Include(v => v.Entries)
                    .FirstOrDefaultAsync(v => v.Id == model.voucherId && v.VoucherType == VoucherType);

                if (voucher == null)
                    return Json(new { success = false, message = "السند غير موجود" });

                // تحديث بيانات السند
                if (!string.IsNullOrWhiteSpace(model.header?.date))
                {
                    if (DateTime.TryParseExact(model.header.date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                    {
                        voucher.VoucherDate = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc).ToUniversalTime();
                    }
                }

                if (!string.IsNullOrWhiteSpace(model.header?.memo))
                {
                    voucher.Statement = model.header.memo;
                }

                // حذف القيود القديمة (USER فقط، ليس AUTO_BALANCE)
                var oldUserEntries = voucher.Entries.Where(e => e.AccountType != "AUTO_BALANCE").ToList();
                _db.VoucherEntries.RemoveRange(oldUserEntries);

                // معالجة القيود الجديدة (نفس منطق Create)
                var accountIds = model.entries.Where(x => x.accountId > 0).Select(x => x.accountId).Distinct().ToList();
                var accMap = await _db.Accounts.AsNoTracking()
                    .Where(a => accountIds.Contains(a.Id))
                    .Select(a => new { a.Id, a.Currency })
                    .ToDictionaryAsync(x => x.Id, x => (x.Currency ?? "").Trim().ToUpperInvariant());

                var lines = model.entries
                    .Where(x => x.accountId > 0 && (((x.debit ?? 0) > 0) || ((x.credit ?? 0) > 0)))
                    .Select(x => new
                    {
                        accountId = x.accountId,
                        currency = !string.IsNullOrWhiteSpace(x.currency)
                            ? (x.currency ?? "").Trim().ToUpperInvariant()
                            : (accMap.TryGetValue(x.accountId, out var cur) ? cur : ""),
                        debit = (decimal)(x.debit ?? 0),
                        credit = (decimal)(x.credit ?? 0),
                        memo = x.memo
                    })
                    .Where(x => !string.IsNullOrWhiteSpace(x.currency))
                    .ToList();

                // منع التكرار ودمج الحسابات المتشابهة
                lines = lines
                    .GroupBy(x => new { x.accountId, x.currency, memo = (x.memo ?? "").Trim() })
                    .Select(g => new
                    {
                        accountId = g.Key.accountId,
                        currency = g.Key.currency,
                        debit = g.Sum(z => z.debit),
                        credit = g.Sum(z => z.credit),
                        memo = g.Key.memo
                    })
                    .Where(x => ((x.debit > 0) || (x.credit > 0)))
                    .ToList();

                if (!lines.Any())
                    return Json(new { success = false, message = "لا توجد قيود صالحة بعد دمج التكرارات" });

                // إضافة القيود الجديدة
                foreach (var line in lines)
                {
                    voucher.Entries.Add(new VoucherEntry
                    {
                        AccountId = line.accountId,
                        Debit = line.debit,
                        Credit = line.credit,
                        Currency = line.currency,
                        Statement = line.memo,
                        AccountType = "USER",
                        ExchangeRate = 1m,
                        CostCenter = null,
                        CustomerId = null
                    });
                }

                // إعادة حساب التوازن لكل عملة
                const decimal eps = 0.0001m;
                int equityAccId = _cfg.GetValue<int?>("Accounting:OpeningBalanceEquityAccountId") ?? 0;
                if (equityAccId <= 0)
                {
                    var equityAccNumber = _cfg.GetValue<string>("Accounting:OpeningBalanceEquityAccountNumber");
                    if (!string.IsNullOrWhiteSpace(equityAccNumber))
                    {
                        var equityAcc = await _db.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == equityAccNumber);
                        if (equityAcc != null) equityAccId = equityAcc.Id;
                    }
                }

                var currencies = lines.Select(x => x.currency).Distinct().ToList();
                foreach (var currency in currencies)
                {
                    var userEntries = voucher.Entries
                        .Where(e => e.Currency == currency && e.AccountType != "AUTO_BALANCE")
                        .ToList();

                    var td = userEntries.Sum(x => x.Debit);
                    var tc = userEntries.Sum(x => x.Credit);
                    var diff = td - tc;

                    var autoBalanceEntry = voucher.Entries
                        .FirstOrDefault(e => e.Currency == currency && e.AccountType == "AUTO_BALANCE");

                    if (Math.Abs(diff) > eps)
                    {
                        if (autoBalanceEntry == null)
                        {
                            autoBalanceEntry = new VoucherEntry
                            {
                                VoucherId = voucher.Id,
                                AccountId = equityAccId > 0 ? equityAccId : 1,
                                Currency = currency,
                                AccountType = "AUTO_BALANCE",
                                ExchangeRate = 1m
                            };
                            voucher.Entries.Add(autoBalanceEntry);
                        }

                        autoBalanceEntry.Debit = diff < 0 ? Math.Abs(diff) : 0;
                        autoBalanceEntry.Credit = diff > 0 ? diff : 0;
                    }
                    else if (autoBalanceEntry != null)
                    {
                        voucher.Entries.Remove(autoBalanceEntry);
                    }
                }

                await _db.SaveChangesAsync();

                return Json(new { success = true, id = voucher.Id, message = "تم التعديل بنجاح" });
            }
            catch (Exception ex)
            {
                var fullError = ex.Message;
                var inner = ex.InnerException;
                while (inner != null)
                {
                    fullError += " | " + inner.Message;
                    inner = inner.InnerException;
                }
                return Json(new { success = false, message = fullError });
            }
        }

        public class HeaderDto
        {
            public string date { get; set; }
            public string fiscal { get; set; }
            public string branch { get; set; }
            public string memo { get; set; }
            public int cashBoxId { get; set; }
        }

        public class EntryDto
        {
            public int accountId { get; set; }
            public string currency { get; set; }
            public double? debit { get; set; }
            public double? credit { get; set; }
            public string memo { get; set; }
        }

        public class CreateOpeningBalanceDto
        {
            public HeaderDto header { get; set; }
            public List<EntryDto> entries { get; set; }
        }

        public class EditOpeningBalanceDto
        {
            public int voucherId { get; set; }
            public HeaderDto header { get; set; }
            public List<EntryDto> entries { get; set; }
        }
        
        public class CurrencyDto
        {
            public string code { get; set; }
            public string name { get; set; }
        }
        
        [HttpGet]
        public async Task<IActionResult> ExportExcel(int? voucherId = null, int? accountId = null, string currency = null)
        {
            try
            {
                // استخدام نفس منطق List للحصول على البيانات
                IQueryable<VoucherEntry> query = _db.VoucherEntries
                    .AsNoTracking()
                    .Include(e => e.Voucher)
                    .Where(e => e.Voucher.VoucherType == VoucherType)
                    .Where(e => (e.AccountType ?? "").Trim() != "AUTO_BALANCE");
                
                if (voucherId.HasValue && voucherId.Value > 0)
                {
                    query = query.Where(e => e.VoucherId == voucherId.Value);
                }
                
                if (accountId.HasValue && accountId.Value > 0)
                {
                    query = query.Where(e => e.AccountId == accountId.Value);
                }
                
                if (!string.IsNullOrWhiteSpace(currency))
                {
                    query = query.Where(e => e.Currency == currency.Trim().ToUpperInvariant());
                }
                
                var grouped = await query
                    .GroupBy(e => new { e.VoucherId, e.AccountId, e.Currency })
                    .Select(g => new
                    {
                        voucherId = g.Key.VoucherId,
                        id = g.Min(x => x.Id),
                        accountId = g.Key.AccountId,
                        currency = g.Key.Currency,
                        debit = g.Sum(x => x.Debit),
                        credit = g.Sum(x => x.Credit)
                    })
                    .OrderByDescending(x => x.voucherId)
                    .ThenBy(x => x.id)
                    .ToListAsync();

                var accounts = await _db.Accounts.AsNoTracking()
                    .Select(a => new { a.Id, a.AccountName })
                    .ToDictionaryAsync(a => a.Id, a => a.AccountName);

                var vouchers = await _db.Vouchers
                    .AsNoTracking()
                    .Where(v => v.VoucherType == VoucherType)
                    .Select(v => new { v.Id, v.VoucherNumber, v.VoucherDate })
                    .ToDictionaryAsync(v => v.Id, v => new { v.VoucherNumber, v.VoucherDate });

                // بناء CSV
                var csv = new StringBuilder();
                csv.AppendLine("\uFEFFالرقم,الحساب,مدين,دائن,العملة"); // BOM for UTF-8 Excel support
                
                decimal totalDebit = 0;
                decimal totalCredit = 0;
                int? lastVoucherId = null;
                
                foreach (var e in grouped)
                {
                    var voucherNumber = vouchers.ContainsKey(e.voucherId) ? vouchers[e.voucherId].VoucherNumber : "";
                    var account = accounts.ContainsKey(e.accountId) ? accounts[e.accountId] : $"حساب #{e.accountId}";
                    
                    // عرض رقم القيد فقط في الصف الأول من كل قيد
                    var displayVoucherNumber = (lastVoucherId != e.voucherId) ? voucherNumber : "";
                    lastVoucherId = e.voucherId;
                    
                    totalDebit += e.debit;
                    totalCredit += e.credit;
                    
                    // تنظيف البيانات للـ CSV
                    var cleanValue = (string val) => {
                        if (string.IsNullOrEmpty(val)) return "";
                        val = val.Replace("\"", "\"\""); // Escape quotes
                        if (val.Contains(",") || val.Contains("\n") || val.Contains("\""))
                            val = "\"" + val + "\"";
                        return val;
                    };
                    
                    csv.AppendLine($"{cleanValue(displayVoucherNumber)},{cleanValue(account)},{e.debit:F2},{e.credit:F2},{cleanValue(e.currency ?? "")}");
                }
                
                // إضافة صف الإجمالي
                csv.AppendLine($"الإجمالي,,{totalDebit:F2},{totalCredit:F2},—");
                
                var bytes = Encoding.UTF8.GetBytes(csv.ToString());
                var fileName = $"الأرصدة_الافتتاحية_{DateTime.Now:yyyy-MM-dd_HH-mm}.csv";
                
                return File(bytes, "text/csv; charset=utf-8", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
