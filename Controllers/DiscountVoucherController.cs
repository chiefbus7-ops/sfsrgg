using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using Glory77.Services;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Inspinia.Controllers
{
    [Authorize]
    public class DiscountVoucherController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IVoucherSequenceService _voucherSequenceService;
        
        public DiscountVoucherController(ApplicationDbContext context, IVoucherSequenceService voucherSequenceService)
        {
            _context = context;
            _voucherSequenceService = voucherSequenceService;
        }

        // GET: /DiscountVoucher/GetBoxes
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

        // GET: /DiscountVoucher/GetAccounts
        [HttpGet]
        public IActionResult GetAccounts()
        {
            var accounts = _context.Accounts
                .OrderBy(a => a.AccountNumber)
                .Select(a => new { id = a.Id, name = a.AccountNumber + " / " + a.AccountName })
                .ToList();
            return Json(new { success = true, data = accounts });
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
        public IActionResult PrintDebitNotice(int id, string format = "html")
        {
            ViewData["Format"] = format;
            var d = _context.DiscountVouchers.FirstOrDefault(v => v.Id == id);
            if (d == null) return NotFound();
            var parts = (d.Account ?? "").Split('/', StringSplitOptions.TrimEntries);
            var accountNumber = parts.Length > 0 ? parts[0] : "";
            var model = new Glory77.Models.DebitNoticeViewModel
            {
                NoticeNumber = d.VoucherNumber,
                Date = d.VoucherDate,
                CustomerName = "",
                AccountNumber = accountNumber,
                Currency = "",
                Amount = d.Amount,
                ServiceCode = "",
                AmountInWords = "",
                TotalText = d.Amount.ToString("N2"),
                Statement = d.Statement ?? "",
                EmployeeCode = User?.Identity?.Name ?? "",
                PrintTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm")
            };
            return View("~/Views/Print/DebitNotice.cshtml", model);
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
        
        [HttpGet]
        public async Task<IActionResult> GetNextVoucherNumber(string type)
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

        private static bool TryParseNumberAndSequence(string? number, out int voucherNumber, out int sequence)
        {
            voucherNumber = 0;
            sequence = 0;
            if (string.IsNullOrWhiteSpace(number)) return false;
            var parts = number.Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var numPart = parts.Length > 0 ? parts[0] : number;
            var seqPart = parts.Length > 1 ? parts[1] : null;
            var m = Regex.Match(numPart, @"([A-Z]+-\d{4}-)?(\d+)$");
            if (m.Success && int.TryParse(m.Groups[2].Value, out var n2))
            {
                voucherNumber = n2;
                if (!string.IsNullOrWhiteSpace(seqPart) && int.TryParse(seqPart, out var s2))
                {
                    sequence = s2;
                }
                return true;
            }
            if (int.TryParse(numPart, out var n))
            {
                voucherNumber = n;
                if (!string.IsNullOrWhiteSpace(seqPart) && int.TryParse(seqPart, out var s))
                {
                    sequence = s;
                }
                return true;
            }
            return false;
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

        // GET: /DiscountVoucher/Index
        public IActionResult Index()
        {
            ViewData["Title"] = "سندات خصم الارصدة";
            return View("~/Views/DiscountVoucher/Index.cshtml");
        }

        // GET: /DiscountVoucher/List
        [HttpGet]
        public IActionResult List()
        {
            try
            {
                var vouchers = _context.DiscountVouchers
                    .Include(v => v.Details)
                    .OrderByDescending(v => v.Id)
                    .ToList();

                var accountIds = vouchers.SelectMany(v => v.Details).Select(d => d.AccountId).Distinct().ToList();
                var accounts = _context.Accounts.Where(a => accountIds.Contains(a.Id)).ToDictionary(a => a.Id, a => a.AccountName);

                var data = vouchers.Select(v => {
                    string sourceName = "";
                    string targetName = "";

                    if (v.Details != null && v.Details.Any())
                    {
                        var debitEntry = v.Details.OrderByDescending(d => d.Debit).FirstOrDefault();
                        var creditEntry = v.Details.OrderByDescending(d => d.Credit).FirstOrDefault();

                        if (debitEntry != null && accounts.ContainsKey(debitEntry.AccountId))
                            sourceName = accounts[debitEntry.AccountId];
                        
                        if (creditEntry != null && accounts.ContainsKey(creditEntry.AccountId))
                            targetName = accounts[creditEntry.AccountId];
                    }

                    // Fallback for legacy data
                    if (string.IsNullOrEmpty(targetName)) targetName = v.Account;

                    return new
                    {
                        id = v.Id,
                        voucherNumber = v.VoucherNumber,
                        voucherType = v.VoucherType,
                        voucherDate = v.VoucherDate.ToString("yyyy-MM-dd"),
                        status = "فعال",
                        account = sourceName,
                        customerName = targetName,
                        statement = v.Statement,
                        amount = v.Amount,
                        reference = v.Reference
                    };
                }).ToList();

                return Json(new { success = true, data });
            }
            catch
            {
                return Json(new { success = false, data = Array.Empty<object>(), message = "تعذر تحميل البيانات" });
            }
        }

        // GET: /DiscountVoucher/Get/{id}
        [HttpGet]
        public IActionResult Get(int id)
        {
            var d = _context.DiscountVouchers
                .Include(x => x.Details)
                .FirstOrDefault(x => x.Id == id);
                
            if (d == null) return Json(new { success = false, message = "السجل غير موجود" });

            int? customerId = null;
            int? boxAccountId = null;
            string? currency = null;
            string? boxAccountName = null;

            if (d.Details != null && d.Details.Any())
            {
                var debitEntry = d.Details.OrderByDescending(x => x.Debit).FirstOrDefault();
                var creditEntry = d.Details.OrderByDescending(x => x.Credit).FirstOrDefault();

                if (debitEntry != null)
                {
                    boxAccountId = debitEntry.AccountId;
                    currency = debitEntry.Currency;
                    var boxAccount = _context.Accounts.FirstOrDefault(a => a.Id == debitEntry.AccountId);
                    if (boxAccount != null)
                        boxAccountName = boxAccount.AccountNumber + " / " + boxAccount.AccountName;
                }
                if (creditEntry != null)
                {
                    customerId = creditEntry.AccountId;
                    if (currency == null) currency = creditEntry.Currency;
                }
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    id = d.Id,
                    customer = d.Account,
                    account = d.Account,
                    voucherType = d.VoucherType,
                    voucherTypeCode = GetVoucherTypeCode(d.VoucherType),
                    voucherNumber = d.VoucherNumber,
                    sequence = d.Sequence,
                    amount = d.Amount,
                    financialCenter = "",
                    voucherDate = d.VoucherDate.ToString("yyyy-MM-dd"),
                    startDate = d.VoucherDate.ToString("yyyy-MM-dd"),
                    endDate = d.VoucherDate.ToString("yyyy-MM-dd"),
                    status = "فعال",
                    reference = d.Reference,
                    statement = d.Statement,
                    customerId = customerId,
                    boxAccountId = boxAccountId,
                    boxAccountName = boxAccountName,
                    currency = currency
                }
            });
        }

        // POST: /DiscountVoucher/Create (new voucher payload, saved into discount_vouchers)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVoucherDto dto)
        {
            try
            {
                if (dto == null)
                    return Json(new { success = false, message = "بيانات غير صالحة" });
                if (string.IsNullOrWhiteSpace(dto.voucherType))
                    return Json(new { success = false, message = "فضلاً اختر نوع السند" });
                if (dto.entries == null || dto.entries.Count < 2)
                    return Json(new { success = false, message = "السند يجب أن يحتوي على سطرين على الأقل" });

                if (dto.entries.Sum(e => e.debit) != dto.entries.Sum(e => e.credit))
                    return Json(new { success = false, message = "القيد غير متوازن" });

                var normalizedType = GetVoucherTypeCode(dto.voucherType);
                var voucherNumber = dto.voucherNumber;
                var sequence = dto.sequence;
                if (string.IsNullOrEmpty(voucherNumber) || sequence == 0)
                {
                    var (_, seq) = await _voucherSequenceService.GetNextVoucherNumberAsync(normalizedType);
                    sequence = seq;
                }

                var debitLine = dto.entries.OrderByDescending(e => e.debit).FirstOrDefault();
                if (debitLine == null || debitLine.accountId <= 0)
                    return Json(new { success = false, message = "الحساب المدين غير محدد" });
                var creditLine = dto.entries.OrderByDescending(e => e.credit).FirstOrDefault();
                if (creditLine == null || creditLine.accountId <= 0)
                    return Json(new { success = false, message = "الحساب الدائن غير محدد" });

                var accountText = _context.Accounts
                    .Where(a => a.Id == debitLine.accountId)
                    .Select(a => a.AccountNumber + " / " + a.AccountName)
                    .FirstOrDefault();
                var amount = dto.entries.Sum(e => e.debit);

                var vd = dto.voucherDate;
                if (vd == default) vd = DateTime.UtcNow;
                else vd = vd.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(vd, DateTimeKind.Utc) : vd.ToUniversalTime();
                
                var storedVoucherNumber = FormatVoucherNumber(normalizedType, sequence);
                
                var entity = new DiscountVoucher
                {
                    VoucherNumber = storedVoucherNumber,
                    VoucherDate = vd,
                    VoucherType = MapVoucherType(dto.voucherType),
                    Sequence = sequence,
                    Account = accountText ?? "",
                    Amount = amount,
                    Reference = dto.reference,
                    Statement = dto.statement,
                    CreatedBy = User.Identity?.Name ?? "system",
                    CreatedAt = DateTime.UtcNow
                };

                _context.DiscountVouchers.Add(entity);
                await _context.SaveChangesAsync();

                if (dto.entries != null && dto.entries.Any())
                {
                    var details = dto.entries.Select(e => new DiscountVoucherDetail
                    {
                        DiscountVoucherId = entity.Id,
                        AccountId = e.accountId,
                        Debit = e.debit,
                        Credit = e.credit,
                        Currency = e.currency,
                        Statement = e.statement
                    }).ToList();
                    _context.DiscountVoucherDetails.AddRange(details);
                    await _context.SaveChangesAsync();
                }
                
                try
                {
                    await _voucherSequenceService.CommitSequenceAsync(normalizedType, sequence);
                }
                catch { }

                // Get customer name from credit entry (from dto.entries)
                string customerName = "";
                var creditEntry = dto.entries?.OrderByDescending(e => e.credit).FirstOrDefault();
                if (creditEntry != null && creditEntry.accountId > 0)
                {
                    var customerAccount = _context.Accounts.FirstOrDefault(a => a.Id == creditEntry.accountId);
                    if (customerAccount != null)
                        customerName = customerAccount.AccountName;
                }

                var data = new
                {
                    id = entity.Id,
                    voucherNumber = entity.VoucherNumber,
                    voucherType = entity.VoucherType,
                    voucherDate = entity.VoucherDate.ToString("yyyy-MM-dd"),
                    status = "فعال",
                    account = entity.Account,
                    customerName = customerName,
                    statement = entity.Statement,
                    amount = entity.Amount,
                    reference = entity.Reference
                };

                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ExtractErrorMessage(ex) });
            }
        }

        // POST: /DiscountVoucher/Edit
        [HttpPost]
        public IActionResult Edit([FromBody] EditDiscountVoucherDto dto)
        {
            if (dto == null || dto.id <= 0)
                return Json(new { success = false, message = "معرّف غير صالح" });

            var entity = _context.DiscountVouchers.FirstOrDefault(v => v.Id == dto.id);
            if (entity == null)
                return Json(new { success = false, message = "السند غير موجود" });

            entity.VoucherType = dto.voucherType ?? entity.VoucherType;
            var parsed = SafeParseDate(dto.startDate);
            if (parsed.HasValue)
            {
                var d = parsed.Value;
                entity.VoucherDate = d.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(d, DateTimeKind.Utc) : d.ToUniversalTime();
            }
            entity.Amount = SafeParseDecimal(dto.amount) ?? entity.Amount;
            entity.Account = dto.customer ?? entity.Account;
            entity.Statement = dto.statement ?? entity.Statement;
            entity.Reference = dto.reference ?? entity.Reference;

            // Update entries
            var existingDetails = _context.DiscountVoucherDetails.Where(x => x.DiscountVoucherId == entity.Id).ToList();
            if (existingDetails.Any())
            {
                _context.DiscountVoucherDetails.RemoveRange(existingDetails);
            }

            // Create new entries if valid data
            var boxId = SafeParseInt(dto.boxAccount);
            var custId = SafeParseInt(dto.customer);
            var amt = SafeParseDecimal(dto.amount) ?? entity.Amount;
            
            if (boxId.HasValue && custId.HasValue && amt > 0)
            {
                // Debit: Box
                _context.DiscountVoucherDetails.Add(new DiscountVoucherDetail
                {
                    DiscountVoucherId = entity.Id,
                    AccountId = boxId.Value,
                    Debit = amt,
                    Credit = 0,
                    Currency = dto.currency,
                    Statement = dto.statement
                });
                
                // Credit: Customer
                _context.DiscountVoucherDetails.Add(new DiscountVoucherDetail
                {
                    DiscountVoucherId = entity.Id,
                    AccountId = custId.Value,
                    Debit = 0,
                    Credit = amt,
                    Currency = dto.currency,
                    Statement = dto.statement
                });
            }

            _context.SaveChanges();
            return Json(new { success = true });
        }
        
        private static int? SafeParseInt(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (int.TryParse(s, out var d)) return d;
            return null;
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

        // POST: /DiscountVoucher/Delete/{id}
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var entity = _context.DiscountVouchers.FirstOrDefault(v => v.Id == id);
            if (entity == null)
                return Json(new { success = false, message = "السند غير موجود" });

            _context.DiscountVouchers.Remove(entity);
            _context.SaveChanges();
            return Json(new { success = true });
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
            if (decimal.TryParse(s, out var d)) return d;
            return null;
        }
        
        private static string MapVoucherType(string? code)
        {
            return code switch
            {
                "CREDIT_RECHARGE" => "سند تسوية",
                "CASH_RECHARGE" => "تغذية نقد",
                "BANK_DEPOSIT" => "إيداع بنكي",
                "FINANCIAL_TRANSFER" => "حوالة مالية",
                "TRANSFER" => "حوالة مالية",
                _ => code ?? "سند"
            };
        }
        
        private static string FormatVoucherNumber(string code, int number)
        {
            var prefix = code switch
            {
                "CREDIT_RECHARGE" => "CR",
                "CASH_RECHARGE" => "CS",
                "BANK_DEPOSIT" => "BD",
                "FINANCIAL_TRANSFER" => "FT",
                _ => "VC"
            };
            var year = DateTime.Now.Year;
            return $"{prefix}-{year}-{number:D6}";
        }
        
        private static string ExtractErrorMessage(Exception ex)
        {
            var msgs = new System.Collections.Generic.List<string>();
            var cur = ex;
            while (cur != null)
            {
                if (!string.IsNullOrWhiteSpace(cur.Message))
                    msgs.Add(cur.Message);
                cur = cur.InnerException;
            }
            var msg = string.Join(" | ", msgs.Distinct());
            if (msg.Length > 500) msg = msg.Substring(0, 500);
            return string.IsNullOrWhiteSpace(msg) ? "تعذر حفظ سند الخصم" : msg;
        }
    
    // DTOs for the new voucher system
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

    public class VoucherEntryDto
    {
        public string accountType { get; set; }
        public int accountId { get; set; }
        public int? customerId { get; set; }
        public decimal debit { get; set; }
        public decimal credit { get; set; }
        public string currency { get; set; }
        public decimal exchangeRate { get; set; }
        public string costCenter { get; set; }
        public string statement { get; set; }
    }
    
    
    
    public class CreateDiscountVoucherDto
    {
        public string? customer { get; set; }
        public string? voucherType { get; set; }
        public string? amount { get; set; }
        public string? startDate { get; set; }
        public string? endDate { get; set; }
        public string? status { get; set; }
        public string? financialCenter { get; set; }
        public string? reference { get; set; }
        public string? statement { get; set; }
        public string? voucherNumber { get; set; }
        public string? sequence { get; set; }
    }

    public class EditDiscountVoucherDto : CreateDiscountVoucherDto
    {
        public int id { get; set; }
        public string? boxAccount { get; set; }
        public string? currency { get; set; }
    }
}
}
