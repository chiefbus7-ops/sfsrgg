using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;
using Glory77.Services;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class BalanceRechargeVoucherController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IVoucherSequenceService _voucherSequenceService;
        private readonly IWebHostEnvironment _env;
        
        public BalanceRechargeVoucherController(ApplicationDbContext context, IVoucherSequenceService voucherSequenceService, IWebHostEnvironment env)
        {
            _context = context;
            _voucherSequenceService = voucherSequenceService;
            _env = env;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "سندات تغذية الارصدة";
            return View("~/Views/BalanceRechargeVoucher/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetNextVoucherNumberByType(string type)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(type))
                    return Json(new { success = false, message = "نوع السند غير صالح" });
                var normalizedType = GetVoucherTypeCode(type);
                var nextSequence = await _voucherSequenceService.GetNextSequenceAsync(normalizedType);
                var voucherNumber = FormatVoucherNumber(normalizedType, nextSequence);
                return Json(new { success = true, data = new { sequence = nextSequence, number = voucherNumber } });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ExtractErrorMessage(ex) });
            }
        }

        private static string GetVoucherTypeCode(string name)
        {
            return name switch
            {
                "سند تسوية" => "CREDIT_RECHARGE",
                "تغذية نقد" => "CASH_RECHARGE",
                "إيداع بنكي" => "BANK_DEPOSIT",
                "حوالة مالية" => "FINANCIAL_TRANSFER",
                _ => name
            };
        }

        private string FormatVoucherNumber(string type, int sequence)
        {
            var prefix = type switch
            {
                "CREDIT_RECHARGE" => "CR",
                "CASH_RECHARGE" => "CR",
                "BANK_DEPOSIT" => "BD",
                "FINANCIAL_TRANSFER" => "FT",
                _ => "VR"
            };
            return $"{prefix}-{DateTime.Now.Year}-{sequence:D6}";
        }

        [HttpGet]
        public IActionResult List()
        {
            var data = _context.Vouchers
                .OrderByDescending(v => v.Id)
                .Select(v => new
                {
                    id = v.Id,
                    voucherNumber = v.VoucherNumber,
                    voucherType = MapVoucherType(v.VoucherType),
                    voucherDate = v.VoucherDate,
                    status = "فعال",
                    account = _context.Accounts
                        .Where(a => a.Id == v.Entries.Where(e => e.Debit > 0).Select(e => e.AccountId).FirstOrDefault())
                        .Select(a => a.AccountNumber + " / " + a.AccountName)
                        .FirstOrDefault(),
                    customerName = _context.Customers
                        .Where(c => c.Id == v.Entries.Where(e => e.Credit > 0).Select(e => e.CustomerId).FirstOrDefault())
                        .Select(c => c.Name)
                        .FirstOrDefault(),
                    statement = v.Statement,
                    amount = v.Entries.Where(e => e.Debit > 0).Select(e => e.Debit).FirstOrDefault(),
                    reference = v.Reference
                })
                .ToList();
            return Json(new { data });
        }

        [HttpGet]
        public IActionResult PrintAll(string? voucherNumber, string? customer, string? dateFrom, string? dateTo,
            string? account, string? statement, string? type, decimal? amountMin, decimal? amountMax, string? reference)
        {
            var query = _context.Vouchers
                .Include(v => v.Entries)
                .OrderByDescending(v => v.Id)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(voucherNumber))
                query = query.Where(v => (v.VoucherNumber ?? "").Contains(voucherNumber));
            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(v => (v.VoucherType ?? "").Contains(type) || MapVoucherType(v.VoucherType).Contains(type));
            if (!string.IsNullOrWhiteSpace(reference))
                query = query.Where(v => (v.Reference ?? "").Contains(reference));
            if (!string.IsNullOrWhiteSpace(statement))
                query = query.Where(v => (v.Statement ?? "").Contains(statement));

            if (!string.IsNullOrWhiteSpace(dateFrom) && DateTime.TryParseExact(dateFrom, new[] { "dd/MM/yyyy", "yyyy-MM-dd" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var df))
                query = query.Where(v => v.VoucherDate.Date >= df.Date);
            if (!string.IsNullOrWhiteSpace(dateTo) && DateTime.TryParseExact(dateTo, new[] { "dd/MM/yyyy", "yyyy-MM-dd" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dt))
                query = query.Where(v => v.VoucherDate.Date <= dt.Date);

            var vouchers = query.ToList();
            var accountIds = vouchers.SelectMany(v => v.Entries.Select(e => e.AccountId)).Distinct().ToList();
            var customerIds = vouchers.SelectMany(v => v.Entries.Where(e => e.CustomerId.HasValue).Select(e => e.CustomerId!.Value)).Distinct().ToList();

            var accountsDict = _context.Accounts.Where(a => accountIds.Contains(a.Id))
                .ToDictionary(a => a.Id, a => a.AccountNumber + " / " + a.AccountName);
            var customersDict = _context.Customers.Where(c => customerIds.Contains(c.Id))
                .ToDictionary(c => c.Id, c => c.Name);

            var rows = new List<Glory77.Models.RechargeVoucherPrintRow>();
            foreach (var v in vouchers)
            {
                var debitEntry = v.Entries.FirstOrDefault(e => e.Debit > 0);
                var creditEntry = v.Entries.FirstOrDefault(e => e.Credit > 0);
                var fromAccount = debitEntry != null && accountsDict.TryGetValue(debitEntry.AccountId, out var fa) ? fa : "";
                var toAccount = creditEntry != null && creditEntry.CustomerId.HasValue && customersDict.TryGetValue(creditEntry.CustomerId.Value, out var ta) ? ta : "";
                if (string.IsNullOrEmpty(toAccount) && creditEntry != null && accountsDict.TryGetValue(creditEntry.AccountId, out var ta2))
                    toAccount = ta2;

                if (!string.IsNullOrWhiteSpace(customer) && (toAccount?.Contains(customer, StringComparison.OrdinalIgnoreCase) != true))
                    continue;
                if (!string.IsNullOrWhiteSpace(account) && (fromAccount?.Contains(account, StringComparison.OrdinalIgnoreCase) != true))
                    continue;

                var amount = debitEntry?.Debit ?? creditEntry?.Credit ?? 0m;
                if (amountMin.HasValue && amount < amountMin.Value) continue;
                if (amountMax.HasValue && amount > amountMax.Value) continue;

                rows.Add(new Glory77.Models.RechargeVoucherPrintRow
                {
                    Id = v.Id,
                    VoucherNumber = v.VoucherNumber ?? "",
                    Amount = amount,
                    Currency = debitEntry?.Currency ?? creditEntry?.Currency ?? "",
                    FromAccount = fromAccount,
                    ToAccount = toAccount,
                    Statement = v.Statement ?? "",
                    VoucherDate = v.VoucherDate,
                    CreatedAt = v.CreatedAt,
                    CreatedBy = v.CreatedBy ?? ""
                });
            }

            ViewData["PrintTime"] = DateTime.Now.ToString("dd/MM/yyyy ,HH:mm:ss");
            return View("~/Views/Print/RechargeVouchersReport.cshtml", rows);
        }

        
        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVoucherDto dto)
        {
            if (dto == null || dto.entries == null || !dto.entries.Any())
                return Json(new { success = false, message = "بيانات غير مكتملة" });
            if (dto.entries.Sum(e => e.debit) != dto.entries.Sum(e => e.credit))
                return Json(new { success = false, message = "القيد غير متوازن" });
            if (dto.voucherDate == default)
                return Json(new { success = false, message = "تاريخ السند غير صالح" });
            if (dto.entries.Any(e => e.debit < 0 || e.credit < 0))
                return Json(new { success = false, message = "المبالغ يجب أن تكون موجبة" });
            var debitLine = dto.entries.FirstOrDefault(e => e.debit > 0);
            var creditLine = dto.entries.FirstOrDefault(e => e.credit > 0);
            if (debitLine == null || creditLine == null)
                return Json(new { success = false, message = "يجب وجود سطر مدين وسطر دائن" });
            if (!debitLine.accountId.HasValue || debitLine.accountId.Value <= 0)
                return Json(new { success = false, message = "الحساب المدين غير محدد" });
            if (!creditLine.accountId.HasValue || creditLine.accountId.Value <= 0)
                return Json(new { success = false, message = "الحساب الدائن غير محدد" });
            if (string.IsNullOrWhiteSpace(debitLine.currency) || string.IsNullOrWhiteSpace(creditLine.currency))
                return Json(new { success = false, message = "العملة مطلوبة لكل سطر" });

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var seq = dto.sequence > 0
                    ? dto.sequence
                    : await _voucherSequenceService.GetNextSequenceAsync(dto.voucherType);
                var number = seq;

                var voucher = new Voucher
                {
                    VoucherNumber = number.ToString(),
                    Sequence = seq,
                    VoucherType = dto.voucherType,
                    VoucherDate = (dto.voucherDate.Kind == DateTimeKind.Unspecified)
                        ? DateTime.SpecifyKind(dto.voucherDate, DateTimeKind.Utc)
                        : dto.voucherDate.ToUniversalTime(),
                    Reference = string.IsNullOrWhiteSpace(dto.reference) ? $"{number:D6}" : dto.reference,
                    Statement = dto.statement,
                    CreatedBy = User.Identity?.Name ?? "system",
                    CreatedAt = DateTime.UtcNow,
                    Entries = dto.entries.Select(e =>
                    {
                        var debitAccountType = dto.voucherType switch
                        {
                            "BANK_DEPOSIT" => "BANK",
                            "CREDIT_RECHARGE" => "ACCOUNT",
                            "FINANCIAL_TRANSFER" => "AGENT",
                            _ => "CASHBOX"
                        };
                        var creditAccountType = dto.voucherType switch
                        {
                            "BANK_DEPOSIT" => "BANK",
                            "FINANCIAL_TRANSFER" => "AGENT",
                            _ => "CUSTOMER_WALLET"
                        };
                        var accountType = e.debit > 0 ? debitAccountType : creditAccountType;
                        return new VoucherEntry
                        {
                            AccountType = accountType,
                            AccountId = e.accountId ?? 0,
                            CustomerId = e.customerId,
                            Debit = e.debit,
                            Credit = e.credit,
                            Currency = e.currency,
                            ExchangeRate = e.exchangeRate,
                            CostCenter = "",
                            Statement = ""
                        };
                    }).ToList()
                };

                _context.Vouchers.Add(voucher);
                await _context.SaveChangesAsync();

                await _voucherSequenceService.ReserveVoucherNumberAsync(dto.voucherType, number, seq);

                var seqRowUpdate = _context.VoucherSequences.FirstOrDefault(x => x.VoucherType == dto.voucherType);
                if (seqRowUpdate != null)
                {
                    seqRowUpdate.LastNumber = number;
                    seqRowUpdate.LastSequence = seq;
                    seqRowUpdate.UpdatedAt = DateTime.UtcNow;
                    _context.SaveChanges();
                }
                else
                {
                    _context.VoucherSequences.Add(new VoucherSequence
                    {
                        VoucherType = dto.voucherType,
                        LastNumber = number,
                        LastSequence = seq,
                        UpdatedAt = DateTime.UtcNow
                    });
                    _context.SaveChanges();
                }

                await tx.CommitAsync();
                var debitAccountId = voucher.Entries.Where(e => e.Debit > 0).Select(e => e.AccountId).FirstOrDefault();
                var accountText = _context.Accounts
                    .Where(a => a.Id == debitAccountId)
                    .Select(a => a.AccountNumber + " / " + a.AccountName)
                    .FirstOrDefault();
                var creditCustomerId = voucher.Entries.Where(e => e.Credit > 0).Select(e => e.CustomerId).FirstOrDefault();
                var customerName = _context.Customers
                    .Where(c => c.Id == creditCustomerId)
                    .Select(c => c.Name)
                    .FirstOrDefault();
                var amount = voucher.Entries.Where(e => e.Debit > 0).Select(e => e.Debit).FirstOrDefault();
                var data = new
                {
                    id = voucher.Id,
                    voucherNumber = voucher.VoucherNumber,
                    voucherType = MapVoucherType(voucher.VoucherType),
                    voucherDate = voucher.VoucherDate,
                    status = "فعال",
                    account = accountText,
                    customerName = customerName,
                    statement = voucher.Statement,
                    amount = amount,
                    reference = voucher.Reference
                };
                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Json(new { success = false, message = ExtractErrorMessage(ex) });
            }
        }
        
        public class CreateVoucherDto
        {
            public string voucherNumber { get; set; }
            public int sequence { get; set; }
            public string voucherType { get; set; }
            public DateTime voucherDate { get; set; }
            public string reference { get; set; }
            public string statement { get; set; }

            public List<VoucherEntryDto> entries { get; set; }
        }

        private static string MapVoucherType(string? code)
        {
            return code switch
            {
                "CREDIT_RECHARGE" => "تغذية آجل",
                "CASH_RECHARGE" => "تغذية نقد",
                "BANK_DEPOSIT" => "إيداع بنكي",
                "FINANCIAL_TRANSFER" => "حوالة مالية",
                "TRANSFER" => "حوالة مالية",
                _ => code ?? "تغذية"
            };
        }

        [HttpPost]
        public IActionResult Edit([FromBody] EditRechargeVoucherDto dto)
        {
            if (dto == null || dto.id <= 0)
                return Json(new { success = false, message = "معرّف غير صالح" });

            using var tx = _context.Database.BeginTransaction();
            try
            {
                var voucher = _context.Vouchers
                    .Include(v => v.Entries)
                    .FirstOrDefault(v => v.Id == dto.id);
                if (voucher == null)
                    return Json(new { success = false, message = "السند غير موجود" });

                if (!string.IsNullOrEmpty(dto.voucherType)) voucher.VoucherType = dto.voucherType;
                if (!string.IsNullOrEmpty(dto.startDate) && DateTime.TryParse(dto.startDate, out var d))
                    voucher.VoucherDate = d;
                if (!string.IsNullOrEmpty(dto.statement)) voucher.Statement = dto.statement;

                _context.SaveChanges();

                var debitEntry = voucher.Entries.FirstOrDefault(e => e.Debit > 0);
                var creditEntry = voucher.Entries.FirstOrDefault(e => e.Credit > 0);
                if (debitEntry != null)
                {
                    if (!string.IsNullOrEmpty(dto.boxAccount) && int.TryParse(dto.boxAccount, out var bid))
                        debitEntry.AccountId = bid;
                    if (dto.amount.HasValue) debitEntry.Debit = dto.amount.Value;
                    if (!string.IsNullOrEmpty(dto.currency)) debitEntry.Currency = dto.currency;
                }
                if (creditEntry != null)
                {
                    if (!string.IsNullOrEmpty(dto.customer) && int.TryParse(dto.customer, out var cid))
                        creditEntry.CustomerId = cid;
                    if (dto.amount.HasValue) creditEntry.Credit = dto.amount.Value;
                    if (!string.IsNullOrEmpty(dto.currency)) creditEntry.Currency = dto.currency;
                }
                
                _context.SaveChanges();
                tx.Commit();
                
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                tx.Rollback();
                return Json(new { success = false, message = ExtractErrorMessage(ex) });
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var voucher = _context.Vouchers.Include(v => v.Entries).FirstOrDefault(v => v.Id == id);
            if (voucher == null)
                return Json(new { success = false, message = "السند غير موجود" });

            _context.VoucherEntries.RemoveRange(voucher.Entries);
            _context.Vouchers.Remove(voucher);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Get(int id)
        {
            var voucher = _context.Vouchers
                .Include(v => v.Entries)
                .FirstOrDefault(x => x.Id == id);
            if (voucher == null) return Json(new { success = false, message = "السجل غير موجود" });

            var debitEntry = voucher.Entries.FirstOrDefault(e => e.Debit > 0);
            var creditEntry = voucher.Entries.FirstOrDefault(e => e.Credit > 0);
            var amount = debitEntry?.Debit ?? creditEntry?.Credit ?? 0m;
            var debitAccountIdVal = debitEntry != null ? debitEntry.AccountId : 0;
            var accountText = _context.Accounts
                .Where(a => a.Id == debitAccountIdVal)
                .Select(a => a.AccountNumber + " / " + a.AccountName)
                .FirstOrDefault();
            var currencyFrom = debitEntry?.Currency;
            var currencyTo = creditEntry?.Currency;

            return Json(new
            {
                success = true,
                data = new
                {
                    id = voucher.Id,
                    customer = "",
                    boxAccountId = debitEntry?.AccountId,
                    customerId = creditEntry?.CustomerId,
                    voucherType = MapVoucherType(voucher.VoucherType),
                    voucherTypeCode = voucher.VoucherType,
                    voucherNumber = voucher.VoucherNumber,
                    sequence = voucher.Sequence,
                    reference = voucher.Reference,
                    amount = amount,
                    financialCenter = debitEntry?.CostCenter,
                    startDate = voucher.VoucherDate.ToString("yyyy-MM-dd"),
                    endDate = voucher.VoucherDate.ToString("yyyy-MM-dd"),
                    status = "فعال",
                    statement = voucher.Statement,
                    account = accountText,
                    currency = currencyFrom,
                    toCurrency = currencyTo
                }
            });
        }

        [HttpGet]
        public IActionResult PrintDebitNotice(int id, string format = "pdf")
        {
            var voucher = _context.Vouchers
                .Include(v => v.Entries)
                .FirstOrDefault(v => v.Id == id);
            if (voucher == null) return NotFound();
            var debitEntry = voucher.Entries.FirstOrDefault(e => e.Debit > 0);
            var creditEntry = voucher.Entries.FirstOrDefault(e => e.Credit > 0);
            var amount = debitEntry?.Debit ?? creditEntry?.Credit ?? 0m;
            var debitAccountIdVal = debitEntry != null ? debitEntry.AccountId : 0;
            var accountInfo = _context.Accounts
                .Where(a => a.Id == debitAccountIdVal)
                .Select(a => new { a.AccountNumber, a.AccountName })
                .FirstOrDefault();
            var customerIdVal = creditEntry?.CustomerId ?? 0;
            var customerName = _context.Customers
                .Where(c => c.Id == customerIdVal)
                .Select(c => c.Name)
                .FirstOrDefault() ?? "";
            var currency = debitEntry?.Currency ?? "يمني";
            var amountInWords = ConvertNumberToArabicWords(amount, currency);
            
            var model = new Glory77.Models.DebitNoticeViewModel
            {
                NoticeNumber = voucher.VoucherNumber,
                Date = voucher.VoucherDate.ToLocalTime().Date,
                CustomerName = customerName,
                AccountNumber = accountInfo?.AccountNumber ?? "",
                Currency = currency,
                Amount = amount,
                ServiceCode = "",
                AmountInWords = amountInWords,
                TotalText = amount.ToString("N2"),
                Statement = voucher.Statement ?? "",
                EmployeeCode = User?.Identity?.Name ?? "",
                PrintTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm")
            };
#if NETCOREAPP
            var rotativaFolder = System.IO.Path.Combine(_env.WebRootPath ?? "wwwroot", "Rotativa");
            var hasWkhtml = System.IO.File.Exists(System.IO.Path.Combine(rotativaFolder, "wkhtmltopdf.exe"));
#else
            var hasWkhtml = false;
#endif
            if (string.Equals(format, "pdf", StringComparison.OrdinalIgnoreCase) && hasWkhtml)
            {
                try
                {
                    return new Rotativa.AspNetCore.ViewAsPdf("~/Views/Print/DebitNotice.cshtml", model)
                    {
                        PageSize = Rotativa.AspNetCore.Options.Size.A4,
                        IsGrayScale = false
                    };
                }
                catch
                {
                    return View("~/Views/Print/DebitNotice.cshtml", model);
                }
            }
            return View("~/Views/Print/DebitNotice.cshtml", model);
        }

        [HttpGet]
        public IActionResult GetCustomers()
        {
            var data = _context.Customers
                .Where(x => x.Status == "فعال")
                .GroupBy(x => x.Name)
                .Select(g => new { id = g.Min(x => x.Id), name = g.Key })
                .OrderBy(x => x.name)
                .ToList();
            return Json(new { success = true, data });
        }

        [HttpGet]
        public IActionResult GetCashBoxes()
        {
            var data = _context.Accounts
                .Include(a => a.Parent)
                .Where(a => a.ParentId != null && a.Parent.AccountNumber != null && a.Parent.AccountNumber.Trim() == "320")
                .GroupBy(a => a.AccountName)
                .Select(g => new { id = g.Min(a => a.Id), name = g.Key })
                .OrderBy(x => x.name)
                .ToList();
            return Json(data);
        }

        [HttpGet]
        public IActionResult GetBanks()
        {
            var data = _context.Accounts
                .Where(a => a.AccountName.Contains("بنك") || (a.Parent != null && a.Parent.AccountName.Contains("بنك")))
                .GroupBy(a => a.AccountName)
                .Select(g => new { id = g.Min(a => a.Id), name = g.Key })
                .OrderBy(x => x.name)
                .ToList();
            return Json(data);
        }

        [HttpGet]
        public IActionResult GetExchangeAgents()
        {
            var data = _context.Accounts
                .Where(a => a.AccountName.Contains("صراف") || (a.Parent != null && a.Parent.AccountName.Contains("صراف")))
                .GroupBy(a => a.AccountName)
                .Select(g => new { id = g.Min(a => a.Id), name = g.Key })
                .OrderBy(x => x.name)
                .ToList();
            return Json(data);
        }

        [HttpGet]
        public IActionResult GetBoxes()
        {
            var boxes = _context.Accounts
                .Include(a => a.Parent)
                .Where(a => a.Parent != null && a.Parent.AccountNumber == "320")
                .OrderBy(a => a.AccountNumber)
                .Select(a => new { id = a.Id, name = a.AccountNumber + " / " + a.AccountName })
                .ToList();

            return Json(new { success = true, data = boxes });
        }

        [HttpGet]
        public IActionResult GetFilterAccounts()
        {
            var boxes = _context.Accounts
                .Include(a => a.Parent)
                .Where(a => a.Parent != null && a.Parent.AccountNumber == "320")
                .OrderBy(a => a.AccountNumber)
                .Select(a => new { id = a.Id, name = (a.AccountNumber ?? "") + " / " + (a.AccountName ?? "") })
                .ToList();

            var banks = _context.Accounts
                .Where(a => (a.AccountName != null && a.AccountName.Contains("بنك")) || (a.Parent != null && a.Parent.AccountName != null && a.Parent.AccountName.Contains("بنك")))
                .OrderBy(a => a.AccountNumber)
                .Select(a => new { id = a.Id, name = (a.AccountNumber ?? "") + " / " + (a.AccountName ?? "") })
                .ToList();

            var agents = _context.Accounts
                .Where(a => (a.AccountName != null && a.AccountName.Contains("صراف")) || (a.Parent != null && a.Parent.AccountName != null && a.Parent.AccountName.Contains("صراف")))
                .OrderBy(a => a.AccountNumber)
                .Select(a => new { id = a.Id, name = (a.AccountNumber ?? "") + " / " + (a.AccountName ?? "") })
                .ToList();

            var seen = new HashSet<int>(boxes.Select(x => x.id));
            var all = boxes.ToList();
            foreach (var b in banks.Where(b => seen.Add(b.id))) all.Add(b);
            foreach (var a in agents.Where(a => seen.Add(a.id))) all.Add(a);
            all = all.OrderBy(x => x.name).ToList();

            return Json(new { success = true, data = all });
        }



        private static bool TryParseNumberAndSequence(string? number, out int voucherNumber, out int sequence)
        {
            voucherNumber = 0;
            sequence = 0;
            if (string.IsNullOrWhiteSpace(number)) return false;
            var parts = number.Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 && int.TryParse(parts[0], out var n) && int.TryParse(parts[1], out var s))
            {
                voucherNumber = n;
                sequence = s;
                return true;
            }
            return int.TryParse(number, out voucherNumber);
        }

        private int GetStartNumberByType(string type)
        {
            return type switch
            {
                "CASH_RECHARGE" => 101,
                "BANK_DEPOSIT" => 55,
                "FINANCIAL_TRANSFER" => 77,
                "CREDIT_RECHARGE" => 201,
                _ => 1
            };
        }

        [HttpGet]
        public IActionResult GetNextVoucherNumber()
        {
            var lastId = _context.Vouchers.OrderByDescending(v => v.Id).Select(v => v.Id).FirstOrDefault();
            return Json(new { success = true, number = lastId + 1 });
        }

        private static DateTimeOffset? SafeParseOffset(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            var styles = System.Globalization.DateTimeStyles.AssumeLocal | System.Globalization.DateTimeStyles.AdjustToUniversal;
            if (DateTimeOffset.TryParse(s, System.Globalization.CultureInfo.InvariantCulture, styles, out var d)) return d.ToUniversalTime();
            return null;
        }

        private static decimal? SafeParseDecimal(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (decimal.TryParse(s, out var d)) return d;
            return null;
        }

        public class CreateRechargeVoucherDto
        {
            public string? voucherType { get; set; }
            public string? date { get; set; }
            public string? fromAmount { get; set; }
            public string? toAccount { get; set; }
            public string? financialCenter { get; set; }
            public string? reference { get; set; }
            public string? statement { get; set; }
        }

        public class EditRechargeVoucherDto
        {
            public int id { get; set; }
            public string? voucherType { get; set; }
            public string? startDate { get; set; }
            public decimal? amount { get; set; }
            public string? customer { get; set; }
            public string? boxAccount { get; set; }
            public string? statement { get; set; }
            public string? currency { get; set; }
            
            // Legacy/Optional
            public string? date { get; set; } 
            public string? fromAmount { get; set; }
            public string? toAccount { get; set; }
            public string? financialCenter { get; set; }
            public string? reference { get; set; }
        }
        
        public class VoucherCreateDto
        {
            public VoucherDto? voucher { get; set; }
            public List<VoucherEntryDto> entries { get; set; } = new List<VoucherEntryDto>();
        }
        public class VoucherDto
        {
            public string? type { get; set; }
            public string? date { get; set; }
            public string? reference { get; set; }
            public string? description { get; set; }
        }
        public class VoucherEntryDto
        {
            public int? accountId { get; set; }
            public int? customerId { get; set; }
            public decimal debit { get; set; }
            public decimal credit { get; set; }
            public string? currency { get; set; }
            public decimal exchangeRate { get; set; }
        }

        private static string ExtractErrorMessage(Exception ex)
        {
            var msgs = new List<string>();
            var cur = ex;
            while (cur != null)
            {
                if (!string.IsNullOrWhiteSpace(cur.Message))
                    msgs.Add(cur.Message);
                cur = cur.InnerException;
            }
            var msg = string.Join(" | ", msgs.Distinct());
            if (msg.Length > 500) msg = msg.Substring(0, 500);
            return msg;
        }

        private static string ConvertNumberToArabicWords(decimal number, string currency = "يمني")
        {
            if (number == 0) return "صفر " + currency + " لا غير";

            var integerPart = (long)Math.Floor(number);
            var decimalPart = (int)Math.Round((number - integerPart) * 100);

            var result = ConvertIntegerToArabicWords(integerPart);
            
            if (decimalPart > 0)
            {
                result += " و " + ConvertIntegerToArabicWords(decimalPart) + " فلس";
            }
            
            result += " " + currency + " لا غير";
            return result;
        }

        private static string ConvertIntegerToArabicWords(long number)
        {
            if (number == 0) return "صفر";

            var ones = new[] { "", "واحد", "اثنان", "ثلاثة", "أربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة" };
            var tens = new[] { "", "", "عشرون", "ثلاثون", "أربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون" };
            var hundreds = new[] { "", "مائة", "مائتان", "ثلاثمائة", "أربعمائة", "خمسمائة", "ستمائة", "سبعمائة", "ثمانمائة", "تسعمائة" };
            var teens = new[] { "عشرة", "أحد عشر", "اثنا عشر", "ثلاثة عشر", "أربعة عشر", "خمسة عشر", "ستة عشر", "سبعة عشر", "ثمانية عشر", "تسعة عشر" };

            if (number < 0) return "سالب " + ConvertIntegerToArabicWords(-number);
            
            if (number < 10) return ones[number];
            
            if (number < 20) return teens[number - 10];
            
            if (number < 100)
            {
                var ten = number / 10;
                var one = number % 10;
                return ones[one] + (one > 0 ? " و " : "") + tens[ten];
            }
            
            if (number < 1000)
            {
                var hundred = number / 100;
                var remainder = number % 100;
                return hundreds[hundred] + (remainder > 0 ? " و " + ConvertIntegerToArabicWords(remainder) : "");
            }
            
            if (number < 1000000)
            {
                var thousand = number / 1000;
                var remainder = number % 1000;
                var thousandWord = thousand == 1 ? "ألف" : 
                                  thousand == 2 ? "ألفان" :
                                  thousand < 11 ? ConvertIntegerToArabicWords(thousand) + " آلاف" :
                                  ConvertIntegerToArabicWords(thousand) + " ألف";
                return thousandWord + (remainder > 0 ? " و " + ConvertIntegerToArabicWords(remainder) : "");
            }
            
            if (number < 1000000000)
            {
                var million = number / 1000000;
                var remainder = number % 1000000;
                var millionWord = million == 1 ? "مليون" :
                                  million == 2 ? "مليونان" :
                                  million < 11 ? ConvertIntegerToArabicWords(million) + " ملايين" :
                                  ConvertIntegerToArabicWords(million) + " مليون";
                return millionWord + (remainder > 0 ? " و " + ConvertIntegerToArabicWords(remainder) : "");
            }
            
            var billion = number / 1000000000;
            var billionRemainder = number % 1000000000;
            var billionWord = billion == 1 ? "مليار" :
                              billion == 2 ? "ملياران" :
                              billion < 11 ? ConvertIntegerToArabicWords(billion) + " مليارات" :
                              ConvertIntegerToArabicWords(billion) + " مليار";
            return billionWord + (billionRemainder > 0 ? " و " + ConvertIntegerToArabicWords(billionRemainder) : "");
        }
    }
}
