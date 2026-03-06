using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;
using System;
using System.Linq;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class InsuranceAmountsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InsuranceAmountsController(ApplicationDbContext context)
        {
            _context = context;
            EnsureInsuranceTable();
            EnsureExchangeTables();
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "مبالغ التأمين";
            
            // Fetch boxes (sub-accounts of "Funds" - 320)
            ViewBag.Boxes = _context.Accounts
                .Include(a => a.Parent)
                .Where(a => a.ParentId != null && a.Parent.AccountNumber != null && a.Parent.AccountNumber.Trim() == "320")
                .OrderBy(a => a.AccountName)
                .Select(a => new { a.Id, a.AccountName })
                .ToList();

            return View();
        }

        [HttpGet]
        public IActionResult List(int page = 1, int pageSize = 30, int? year = null, DateTime? dateFrom = null, DateTime? dateTo = null, int? amountType = null, int? clientId = null, int? currencyId = null, int? sourceAccountId = null, string? statement = null, decimal? amount = null)
        {
            try
            {
                page = page <= 0 ? 1 : page;
                pageSize = pageSize <= 0 ? 30 : pageSize;
                var query = _context.InsuranceAmounts
                    .Include(i => i.BoxAccount)
                    .Include(i => i.Currency)
                    .AsQueryable();
                if (year.HasValue)
                {
                    query = query.Where(i => i.StartDate.Year == year.Value);
                }
                if (dateFrom.HasValue)
                {
                    var df = dateFrom.Value.Date;
                    query = query.Where(i => i.StartDate.Date >= df);
                }
                if (dateTo.HasValue)
                {
                    var dt = dateTo.Value.Date;
                    query = query.Where(i => i.EndDate.Date <= dt);
                }
                if (amountType.HasValue)
                {
                    var typeText = amountType.Value == 1 ? "تأمين" : "رصيد سابق";
                    query = query.Where(i => i.InsuranceType == typeText);
                }
                if (clientId.HasValue && clientId.Value > 0)
                {
                    var custName = _context.Customers.Where(c => c.Id == clientId.Value).Select(c => c.Name).FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(custName))
                        query = query.Where(i => i.Customer == custName);
                }
                if (currencyId.HasValue && currencyId.Value > 0)
                {
                    query = query.Where(i => i.CurrencyId == currencyId.Value);
                }
                if (sourceAccountId.HasValue && sourceAccountId.Value > 0)
                {
                    query = query.Where(i => i.BoxAccountId == sourceAccountId.Value);
                }
                if (!string.IsNullOrWhiteSpace(statement))
                {
                    var s = statement.Trim();
                    query = query.Where(i => (i.Statement ?? string.Empty).Contains(s));
                }
                if (amount.HasValue && amount.Value > 0)
                {
                    query = query.Where(i => i.Amount == amount.Value);
                }
                var totalCount = query.Count();
                var totalAmount = query.Sum(i => (decimal?)i.Amount) ?? 0m;
                var data = query
                    .OrderByDescending(i => i.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .AsEnumerable()
                    .Select(i => new {
                        id = i.Id,
                        customer = i.Customer,
                        insuranceAmount = i.Amount,
                        accountNumber = i.BoxAccount != null ? i.BoxAccount.AccountNumber : string.Empty,
                        type = i.InsuranceType == "رصيد سابق" ? "مبلغ سابق مرحل" : "مبلغ تأمين",
                        additionDate = i.StartDate.ToString("yyyy-MM-dd"),
                        statement = i.Statement ?? string.Empty,
                        employee = i.CreatedBy ?? string.Empty,
                        boxName = i.BoxAccount != null ? i.BoxAccount.AccountName : string.Empty,
                        currencyName = i.Currency != null ? i.Currency.NameAr : string.Empty,
                        reversed = false
                    })
                    .ToList();
                return Json(new { success = true, data, page, pageSize, totalCount, totalAmount });
            }
            catch (Exception ex)
            {
                EnsureInsuranceTable();
                return StatusCode(500, new { success = false, message = ex.Message });
            }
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
        public IActionResult Get(int id)
        {
            var e = _context.InsuranceAmounts
                .Include(x => x.BoxAccount)
                .Include(x => x.Currency)
                .FirstOrDefault(x => x.Id == id);
            if (e == null) return Json(new { success = false, message = "السجل غير موجود" });
            var customerId = _context.Customers.Where(c => c.Name == e.Customer).Select(c => (int?)c.Id).FirstOrDefault();
            return Json(new
            {
                success = true,
                data = new
                {
                    id = e.Id,
                    customer = e.Customer,
                    customerId = customerId ?? 0,
                    insuranceType = (e.InsuranceType == "تأمين" ? 1 : 0),
                    amount = e.Amount,
                    startDate = e.StartDate.ToString("yyyy-MM-dd"),
                    endDate = e.EndDate.ToString("yyyy-MM-dd"),
                    status = e.Status,
                    currencyId = e.CurrencyId,
                    boxAccountId = e.BoxAccountId,
                    boxName = e.BoxAccount != null ? e.BoxAccount.AccountName : string.Empty
                }
            });
        }

        [HttpGet]
        public IActionResult GetBoxesTree()
        {
            var children = _context.Accounts
                .Include(a => a.Parent)
                .Where(a => a.ParentId != null && a.Parent.AccountNumber != null && a.Parent.AccountNumber.Trim() == "320")
                .Select(a => new
                {
                    id = a.Id,
                    accountNumber = a.AccountNumber,
                    name = a.AccountName
                })
                .ToList();

            return Json(new
            {
                parent = new
                {
                    accountNumber = "320",
                    name = "الصناديق"
                },
                children
            });
        }

        [HttpGet]
        public IActionResult GetCustomerSnapshot(int customerId)
        {
            try
            {
                if (customerId <= 0) return Json(new { success = false, message = "معرّف عميل غير صالح" });
                var cust = _context.Customers.AsNoTracking().FirstOrDefault(c => c.Id == customerId);
                if (cust == null) return Json(new { success = false, message = "العميل غير موجود" });
                
                var last = _context.InsuranceAmounts
                    .Where(i => i.Customer == cust.Name && i.InsuranceType == "تأمين")
                    .OrderByDescending(i => i.StartDate)
                    .Select(i => new { amount = i.Amount, date = i.StartDate })
                    .FirstOrDefault();
                
                var custAccountIds = _context.Accounts
                    .Where(a => a.CustomerId == customerId)
                    .Select(a => a.Id)
                    .ToList();
                decimal balance = 0m;
                if (custAccountIds.Count > 0)
                {
                    var totalDebit = _context.JournalEntryDetails
                        .Where(d => custAccountIds.Contains(d.AccountId))
                        .Sum(d => (decimal?)d.Debit) ?? 0m;
                    var totalCredit = _context.JournalEntryDetails
                        .Where(d => custAccountIds.Contains(d.AccountId))
                        .Sum(d => (decimal?)d.Credit) ?? 0m;
                    balance = totalDebit - totalCredit;
                }
                var primaryAcc = _context.Accounts
                    .AsNoTracking()
                    .Where(a => a.CustomerId == customerId && a.IsPrimary)
                    .OrderBy(a => a.Id)
                    .FirstOrDefault();
                var baseCode = (primaryAcc?.Currency ?? cust.Currency ?? "YER").Trim().ToUpperInvariant();
                var curRow = _context.Currencies
                    .AsNoTracking()
                    .FirstOrDefault(c => c.Code.ToUpper() == baseCode);
                var currencyName = curRow?.NameAr ?? (baseCode == "YER" || baseCode == "YER_OLD" ? "ريال يمني" :
                                                     baseCode == "USD" ? "دولار أمريكي" :
                                                     baseCode == "SAR" ? "ريال سعودي" : baseCode);
                var pricingGroupName = cust.PriceGroupId.HasValue ? ("مجموعة #" + cust.PriceGroupId.Value.ToString()) : "بدون مجموعة";
                
                var dateText = last == null ? "—" : last.date.ToString("yyyy-MM-dd");

                decimal loanAmount = 0m;
                var loanRule = _context.ReservedAccountRules
                    .AsNoTracking()
                    .FirstOrDefault(r => r.IsActive && (
                        r.AccountName == "قروض العملاء" ||
                        r.AccountName.Contains("قرض") ||
                        r.AccountName.ToLower().Contains("loan")
                    ));
                if (loanRule != null)
                {
                    var loanRoot = _context.Accounts.AsNoTracking().FirstOrDefault(a => a.AccountNumber == loanRule.ForcedAccountNumber);
                    if (loanRoot != null)
                    {
                        var loanAccounts = _context.Accounts
                            .AsNoTracking()
                            .Where(a => a.ParentId == loanRoot.Id && a.CustomerId == customerId)
                            .Select(a => a.Id)
                            .ToList();
                        if (loanAccounts.Count > 0)
                        {
                            var loanDebit = _context.JournalEntryDetails
                                .Where(d => loanAccounts.Contains(d.AccountId))
                                .Sum(d => (decimal?)d.Debit) ?? 0m;
                            var loanCredit = _context.JournalEntryDetails
                                .Where(d => loanAccounts.Contains(d.AccountId))
                                .Sum(d => (decimal?)d.Credit) ?? 0m;
                            loanAmount = loanDebit - loanCredit;
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        lastInsuranceAmount = last?.amount ?? 0m,
                        lastInsuranceDate = dateText,
                        customerBalance = balance,
                        loanAmount = loanAmount,
                        accountCurrencyName = currencyName,
                        pricingGroupName = pricingGroupName
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromBody] CreateInsuranceAmountDto dto)
        {
            try
            {
                if (dto == null)
                    return Json(new { success = false, message = "بيانات غير صالحة" });

                DateTimeOffset start = SafeParseOffset(dto.startDate) ?? DateTimeOffset.UtcNow;
                DateTimeOffset end = SafeParseOffset(dto.endDate) ?? start;

                int? exchangeId = null;
                decimal amountToStore = SafeParseDecimal(dto.amount) ?? 0m;

                if (dto.exchange != null && dto.exchange.fromCurrencyId > 0 && dto.exchange.foreignAmount > 0)
                {
                    var exchange = new CurrencyExchange
                    {
                        ReferenceType = "InsuranceAmount",
                        ReferenceId = 0,
                        FromCurrencyId = dto.exchange.fromCurrencyId,
                        ToCurrencyId = 1, // Default base (YER Old)
                        ForeignAmount = dto.exchange.foreignAmount,
                        ExchangeRate = dto.exchange.exchangeRate,
                        LocalAmount = dto.exchange.foreignAmount * dto.exchange.exchangeRate,
                        ExchangeAccountId = dto.boxAccountId ?? dto.accountId,
                        ExchangeDate = start.DateTime,
                        CreatedBy = User?.Identity?.Name ?? string.Empty,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.CurrencyExchanges.Add(exchange);
                    _context.SaveChanges();

                    exchangeId = exchange.Id;
                    amountToStore = exchange.LocalAmount;
                }

                // Resolve customer name from id if provided
                string resolvedCustomer = dto.customer ?? string.Empty;
                if (dto.customerId.HasValue && dto.customerId.Value > 0)
                {
                    var cust = _context.Customers.FirstOrDefault(c => c.Id == dto.customerId.Value);
                    if (cust == null) return Json(new { success = false, message = "العميل غير موجود" });
                    resolvedCustomer = cust.Name ?? string.Empty;
                }

                var entity = new InsuranceAmount
                {
                    Customer = resolvedCustomer,
                    InsuranceType = (dto.insuranceType.HasValue ? (dto.insuranceType.Value == 1 ? "تأمين" : "رصيد سابق") : "تأمين"),
                    Amount = amountToStore,
                    StartDate = start,
                    EndDate = end,
                    Status = dto.status ?? "فعال",
                    CurrencyId = dto.currencyId ?? 1,
                    BoxAccountId = dto.accountId ?? dto.boxAccountId,
                    Statement = dto.statement ?? string.Empty,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = User?.Identity?.Name ?? string.Empty,
                    ExchangeId = exchangeId
                };

                // Prevent exact duplicates
                var existing = _context.InsuranceAmounts.FirstOrDefault(i =>
                    i.Customer == entity.Customer &&
                    i.InsuranceType == entity.InsuranceType &&
                    i.Amount == entity.Amount &&
                    i.StartDate == entity.StartDate &&
                    i.EndDate == entity.EndDate &&
                    i.Status == entity.Status);
                if (existing != null)
                {
                    return Json(new { success = true, id = existing.Id, duplicate = true });
                }

                // Prevent overlapping periods for same customer/type
                var overlap = _context.InsuranceAmounts.Any(i =>
                    i.Customer == entity.Customer &&
                    i.InsuranceType == entity.InsuranceType &&
                    entity.StartDate <= i.EndDate &&
                    entity.EndDate >= i.StartDate);
                if (overlap)
                {
                    return Json(new { success = false, message = "يوجد تضارب في فترة التأمين لنفس العميل/النوع" });
                }

                _context.InsuranceAmounts.Add(entity);
                _context.SaveChanges();

                if (exchangeId.HasValue)
                {
                    var ex = _context.CurrencyExchanges.Find(exchangeId.Value);
                    if (ex != null)
                    {
                        ex.ReferenceId = entity.Id;
                        _context.SaveChanges();

                        // Create Accounting Entries (Auto Qayd)
                        try 
                        {
                            var boxAccountId = dto.boxAccountId ?? dto.accountId;
                            var boxAccount = _context.Accounts.Find(boxAccountId);
                            string boxName = boxAccount?.AccountName ?? "صندوق المصارفة";
                            
                            var currency = _context.Currencies.Find(dto.exchange.fromCurrencyId);
                            string currencyCode = currency?.Code ?? "عملة أجنبية";

                            // Generate Number
                            var lastEntry = _context.AccountingEntries.OrderByDescending(e => e.Id).FirstOrDefault();
                            int nextId = (lastEntry?.Id ?? 0) + 1;
                            string number = nextId.ToString();

                            // 1. Debit Entry (Customer)
                            var debitEntry = new AccountingEntry
                            {
                                Number = number,
                                Date = start.DateTime,
                                Type = "سند مصارفة",
                                Status = "فعال",
                                Account = entity.Customer, // Customer Name
                                CostCenter = "مصارفة",
                                Amount = entity.Amount, // Local Amount (Positive)
                                Reference = "InsuranceAmount #" + entity.Id,
                                Statement = $"مقابل تأمين (مصارفة) {dto.exchange.foreignAmount} {currencyCode} بسعر {dto.exchange.exchangeRate}",
                                CreatedAt = DateTime.UtcNow
                            };
                            _context.AccountingEntries.Add(debitEntry);

                            // 2. Credit Entry (Exchange Box)
                            var creditEntry = new AccountingEntry
                            {
                                Number = number,
                                Date = start.DateTime,
                                Type = "سند مصارفة",
                                Status = "فعال",
                                Account = boxName, // Box Account Name
                                CostCenter = "مصارفة",
                                Amount = -entity.Amount, // Local Amount (Negative)
                                Reference = "CurrencyExchange #" + exchangeId,
                                Statement = $"مقابل تأمين (مصارفة) للعميل {entity.Customer}",
                                CreatedAt = DateTime.UtcNow
                            };
                            _context.AccountingEntries.Add(creditEntry);
                            
                            _context.SaveChanges();
                        }
                        catch (Exception exLog)
                        {
                            // Log error but don't fail the request since insurance is saved
                            Console.WriteLine("Error creating accounting entry: " + exLog.Message);
                        }
                    }
                }

                return Json(new { success = true, id = entity.Id });
            }
            catch (Exception)
            {
                EnsureInsuranceTable();
                try
                {
                    DateTimeOffset start = SafeParseOffset(dto.startDate) ?? DateTimeOffset.UtcNow;
                    DateTimeOffset end = SafeParseOffset(dto.endDate) ?? start;

                    int? exchangeId = null;
                    decimal amountToStore = SafeParseDecimal(dto.amount) ?? 0m;

                    if (dto.exchange != null && dto.exchange.fromCurrencyId > 0 && dto.exchange.foreignAmount > 0)
                    {
                        var exchange = new CurrencyExchange
                        {
                            ReferenceType = "InsuranceAmount",
                            ReferenceId = 0,
                            FromCurrencyId = dto.exchange.fromCurrencyId,
                            ToCurrencyId = 1,
                            ForeignAmount = dto.exchange.foreignAmount,
                            ExchangeRate = dto.exchange.exchangeRate,
                            LocalAmount = dto.exchange.foreignAmount * dto.exchange.exchangeRate,
                            ExchangeAccountId = dto.boxAccountId ?? dto.accountId,
                            ExchangeDate = start.DateTime,
                            CreatedBy = User?.Identity?.Name ?? string.Empty,
                            CreatedAt = DateTime.UtcNow
                        };

                        _context.CurrencyExchanges.Add(exchange);
                        _context.SaveChanges();

                        exchangeId = exchange.Id;
                        amountToStore = exchange.LocalAmount;
                    }

                    // Resolve customer name from id if provided (fallback path)
                    string resolvedCustomer = dto.customer ?? string.Empty;
                    if (dto.customerId.HasValue && dto.customerId.Value > 0)
                    {
                        var cust = _context.Customers.FirstOrDefault(c => c.Id == dto.customerId.Value);
                        if (cust == null) return Json(new { success = false, message = "العميل غير موجود" });
                        resolvedCustomer = cust.Name ?? string.Empty;
                    }

                    var entity = new InsuranceAmount
                    {
                        Customer = resolvedCustomer,
                        InsuranceType = (dto.insuranceType.HasValue ? (dto.insuranceType.Value == 1 ? "تأمين" : "رصيد سابق") : "تأمين"),
                        Amount = amountToStore,
                        StartDate = start,
                        EndDate = end,
                        Status = dto.status ?? "فعال",
                        CurrencyId = dto.currencyId ?? 1,
                        BoxAccountId = dto.accountId ?? dto.boxAccountId,
                        Statement = dto.statement ?? string.Empty,
                        CreatedAt = DateTimeOffset.UtcNow,
                        CreatedBy = User?.Identity?.Name ?? string.Empty,
                        ExchangeId = exchangeId
                    };

                    var existing = _context.InsuranceAmounts.FirstOrDefault(i =>
                        i.Customer == entity.Customer &&
                        i.InsuranceType == entity.InsuranceType &&
                        i.Amount == entity.Amount &&
                        i.StartDate == entity.StartDate &&
                        i.EndDate == entity.EndDate &&
                        i.Status == entity.Status);
                    if (existing != null)
                    {
                        return Json(new { success = true, id = existing.Id, duplicate = true });
                    }

                    var overlap = _context.InsuranceAmounts.Any(i =>
                        i.Customer == entity.Customer &&
                        i.InsuranceType == entity.InsuranceType &&
                        entity.StartDate <= i.EndDate &&
                        entity.EndDate >= i.StartDate);
                    if (overlap)
                    {
                        return Json(new { success = false, message = "يوجد تضارب في فترة التأمين لنفس العميل/النوع" });
                    }

                    _context.InsuranceAmounts.Add(entity);
                    _context.SaveChanges();

                    if (exchangeId.HasValue)
                    {
                        var ex = _context.CurrencyExchanges.Find(exchangeId.Value);
                        if (ex != null)
                        {
                            ex.ReferenceId = entity.Id;
                            _context.SaveChanges();

                            // Create Accounting Entries (Auto Qayd)
                            try 
                            {
                                var boxAccountId = dto.boxAccountId ?? dto.accountId;
                                var boxAccount = _context.Accounts.Find(boxAccountId);
                                string boxName = boxAccount?.AccountName ?? "صندوق المصارفة";
                                
                                var currency = _context.Currencies.Find(dto.exchange.fromCurrencyId);
                                string currencyCode = currency?.Code ?? "عملة أجنبية";

                                // Generate Number
                                var lastEntry = _context.AccountingEntries.OrderByDescending(e => e.Id).FirstOrDefault();
                                int nextId = (lastEntry?.Id ?? 0) + 1;
                                string number = nextId.ToString();

                                // 1. Debit Entry (Customer)
                                var debitEntry = new AccountingEntry
                                {
                                    Number = number,
                                    Date = start.DateTime,
                                    Type = "سند مصارفة",
                                    Status = "فعال",
                                    Account = entity.Customer,
                                    CostCenter = "مصارفة",
                                    Amount = entity.Amount,
                                    Reference = "InsuranceAmount #" + entity.Id,
                                    Statement = $"مقابل تأمين (مصارفة) {dto.exchange.foreignAmount} {currencyCode} بسعر {dto.exchange.exchangeRate}",
                                    CreatedAt = DateTime.UtcNow
                                };
                                _context.AccountingEntries.Add(debitEntry);

                                // 2. Credit Entry (Exchange Box)
                                var creditEntry = new AccountingEntry
                                {
                                    Number = number,
                                    Date = start.DateTime,
                                    Type = "سند مصارفة",
                                    Status = "فعال",
                                    Account = boxName,
                                    CostCenter = "مصارفة",
                                    Amount = -entity.Amount,
                                    Reference = "CurrencyExchange #" + exchangeId,
                                    Statement = $"مقابل تأمين (مصارفة) للعميل {entity.Customer}",
                                    CreatedAt = DateTime.UtcNow
                                };
                                _context.AccountingEntries.Add(creditEntry);
                                
                                _context.SaveChanges();
                            }
                            catch (Exception exLog)
                            {
                                Console.WriteLine("Error creating accounting entry: " + exLog.Message);
                            }
                        }
                    }

                    return Json(new { success = true, id = entity.Id });
                }
                catch (Exception ex2)
                {
                    return StatusCode(500, new { success = false, message = ex2.Message, details = GetDeepMessage(ex2) });
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromBody] EditInsuranceAmountDto dto)
        {
            try
            {
                if (dto == null || dto.id <= 0)
                    return Json(new { success = false, message = "معرّف غير صالح" });

                var entity = _context.InsuranceAmounts.FirstOrDefault(i => i.Id == dto.id);
                if (entity == null)
                    return Json(new { success = false, message = "السجل غير موجود" });

                var start = SafeParseOffset(dto.startDate);
                var end = SafeParseOffset(dto.endDate);

                var newCustomer = dto.customer ?? entity.Customer;
                if (dto.customerId.HasValue && dto.customerId.Value > 0)
                {
                    var cust = _context.Customers.FirstOrDefault(c => c.Id == dto.customerId.Value);
                    if (cust == null) return Json(new { success = false, message = "العميل غير موجود" });
                    newCustomer = cust.Name ?? newCustomer;
                }
                var newType = dto.insuranceType.HasValue ? (dto.insuranceType.Value == 1 ? "تأمين" : "رصيد سابق") : entity.InsuranceType;
                var newStart = start ?? entity.StartDate;
                var newEnd = end ?? entity.EndDate;

                // Prevent overlapping with other records for same customer/type
                var overlap = _context.InsuranceAmounts.Any(i =>
                    i.Id != dto.id &&
                    i.Customer == newCustomer &&
                    i.InsuranceType == newType &&
                    newStart <= i.EndDate &&
                    newEnd >= i.StartDate);
                if (overlap)
                {
                    return Json(new { success = false, message = "يوجد تضارب في فترة التأمين لنفس العميل/النوع" });
                }

                entity.Customer = newCustomer;
                entity.InsuranceType = dto.insuranceType.HasValue ? (dto.insuranceType.Value == 1 ? "تأمين" : "رصيد سابق") : entity.InsuranceType;
                if (dto.exchange != null && dto.exchange.fromCurrencyId > 0 && dto.exchange.foreignAmount > 0 && dto.exchange.exchangeRate > 0)
                {
                    // Backend is the single source of truth for FX calculation
                    var localAmount = dto.exchange.foreignAmount * dto.exchange.exchangeRate;
                    entity.Amount = localAmount;
                }
                else
                {
                    var parsedAmount = SafeParseDecimal(dto.amount);
                    if (parsedAmount.HasValue)
                        entity.Amount = parsedAmount.Value;
                }
                entity.StartDate = start ?? entity.StartDate;
                entity.EndDate = end ?? entity.EndDate;
                entity.Status = dto.status ?? entity.Status;
                entity.BoxAccountId = dto.accountId ?? dto.boxAccountId ?? entity.BoxAccountId;
                entity.Statement = dto.statement ?? entity.Statement;
                entity.CurrencyId = dto.currencyId ?? entity.CurrencyId;

                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                EnsureInsuranceTable();
                return StatusCode(500, new { success = false, message = ex.Message, details = GetDeepMessage(ex) });
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var entity = _context.InsuranceAmounts.FirstOrDefault(i => i.Id == id);
            if (entity == null)
                return Json(new { success = false, message = "السجل غير موجود" });

            _context.InsuranceAmounts.Remove(entity);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        private static DateTimeOffset? SafeParseOffset(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            var styles = DateTimeStyles.AssumeLocal | DateTimeStyles.AdjustToUniversal;
            if (DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, styles, out var d)) return d.ToUniversalTime();
            var formats = new[] { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy" };
            if (DateTimeOffset.TryParseExact(s, formats, CultureInfo.InvariantCulture, styles, out var de)) return de.ToUniversalTime();
            return null;
        }

        private static decimal? SafeParseDecimal(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (decimal.TryParse(s, out var d)) return d;
            return null;
        }

        private void EnsureInsuranceTable()
        {
            try
            {
                if (_context.Database.IsNpgsql())
                {
                    _context.Database.ExecuteSqlRaw(@"CREATE TABLE IF NOT EXISTS ""InsuranceAmounts"" (
                        ""Id"" SERIAL PRIMARY KEY,
                        ""Customer"" TEXT NOT NULL,
                        ""InsuranceType"" TEXT NOT NULL,
                        ""Amount"" NUMERIC(18,2) NOT NULL DEFAULT 0,
                        ""StartDate"" TIMESTAMP WITH TIME ZONE NOT NULL,
                        ""EndDate"" TIMESTAMP WITH TIME ZONE NOT NULL,
                        ""Status"" TEXT NOT NULL,
                        ""Currency"" TEXT,
                        ""Statement"" TEXT,
                        ""CreatedAt"" TIMESTAMP WITH TIME ZONE NOT NULL,
                        ""CreatedBy"" TEXT
                    );");
                    
                    _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""BoxAccountId"" INTEGER NULL;");
                    // _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""Currency"" TEXT NULL;");
                    _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""Statement"" TEXT NULL;");
                    _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""CreatedAt"" TIMESTAMP WITH TIME ZONE NULL;");
                    _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""CreatedBy"" TEXT NULL;");
                    _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""ExchangeId"" INTEGER NULL;");
                    _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""CurrencyId"" INTEGER NULL;");
                    
                    _context.Database.ExecuteSqlRaw(@"
DO $$ 
BEGIN
    IF NOT EXISTS (
        SELECT 1 
        FROM information_schema.table_constraints 
        WHERE constraint_name = 'fk_insurance_box_account'
          AND table_name = 'InsuranceAmounts'
    ) THEN
        ALTER TABLE ""InsuranceAmounts""
        ADD CONSTRAINT fk_insurance_box_account
        FOREIGN KEY (""BoxAccountId"") REFERENCES ""Accounts""(""Id"") ON DELETE SET NULL;
    END IF;
END $$;");

                    _context.Database.ExecuteSqlRaw(@"
DO $$ 
BEGIN
    IF NOT EXISTS (
        SELECT 1 
        FROM information_schema.table_constraints 
        WHERE constraint_name = 'fk_insurance_currency'
          AND table_name = 'InsuranceAmounts'
    ) THEN
        ALTER TABLE ""InsuranceAmounts""
        ADD CONSTRAINT fk_insurance_currency
        FOREIGN KEY (""CurrencyId"") REFERENCES ""currencies""(""Id"") ON DELETE SET NULL;
    END IF;
END $$;");
                }
                else
                {
                    _context.Database.EnsureCreated();
                }
            }
            catch { }
        }

        private void EnsureExchangeTables()
        {
            try
            {
                if (_context.Database.IsNpgsql())
                {
                    _context.Database.ExecuteSqlRaw(@"CREATE TABLE IF NOT EXISTS ""exchange_rates"" (
                        ""Id"" SERIAL PRIMARY KEY,
                        ""FromCurrencyId"" INTEGER NOT NULL,
                        ""ToCurrencyId"" INTEGER NOT NULL,
                        ""Rate"" NUMERIC(18,2) NOT NULL,
                        ""RateDate"" TIMESTAMP WITH TIME ZONE NOT NULL,
                        ""Source"" TEXT,
                        ""IsActive"" BOOLEAN DEFAULT TRUE,
                        ""CreatedAt"" TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
                        CONSTRAINT fk_er_from FOREIGN KEY (""FromCurrencyId"") REFERENCES ""currencies""(""Id""),
                        CONSTRAINT fk_er_to FOREIGN KEY (""ToCurrencyId"") REFERENCES ""currencies""(""Id"")
                    );");

                    _context.Database.ExecuteSqlRaw(@"CREATE TABLE IF NOT EXISTS ""currency_exchanges"" (
                        ""Id"" SERIAL PRIMARY KEY,
                        ""ReferenceType"" TEXT,
                        ""ReferenceId"" INTEGER,
                        ""FromCurrencyId"" INTEGER NOT NULL,
                        ""ToCurrencyId"" INTEGER NOT NULL,
                        ""ForeignAmount"" NUMERIC(18,2) NOT NULL,
                        ""ExchangeRate"" NUMERIC(18,2) NOT NULL,
                        ""LocalAmount"" NUMERIC(18,2) NOT NULL,
                        ""ExchangeAccountId"" INTEGER,
                        ""ExchangeDate"" TIMESTAMP WITH TIME ZONE NOT NULL,
                        ""CreatedBy"" TEXT,
                        ""CreatedAt"" TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
                        CONSTRAINT fk_ce_from FOREIGN KEY (""FromCurrencyId"") REFERENCES ""currencies""(""Id""),
                        CONSTRAINT fk_ce_to FOREIGN KEY (""ToCurrencyId"") REFERENCES ""currencies""(""Id""),
                        CONSTRAINT fk_ce_account FOREIGN KEY (""ExchangeAccountId"") REFERENCES ""Accounts""(""Id"")
                    );");

                    _context.Database.ExecuteSqlRaw(@"ALTER TABLE ""InsuranceAmounts"" ADD COLUMN IF NOT EXISTS ""ExchangeId"" INTEGER NULL;");

                    _context.Database.ExecuteSqlRaw(@"
                    DO $$ 
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 
                            FROM information_schema.table_constraints 
                            WHERE constraint_name = 'fk_insurance_exchange'
                              AND table_name = 'InsuranceAmounts'
                        ) THEN
                            ALTER TABLE ""InsuranceAmounts""
                            ADD CONSTRAINT fk_insurance_exchange
                            FOREIGN KEY (""ExchangeId"") REFERENCES ""currency_exchanges""(""Id"") ON DELETE SET NULL;
                        END IF;
                    END $$;");
                }
            }
            catch { }
        }

        [HttpPost]
        public IActionResult Cleanup()
        {
            try
            {
                var groups = _context.InsuranceAmounts
                    .GroupBy(i => new { i.Customer, i.InsuranceType, i.Amount, i.StartDate, i.EndDate, i.Status })
                    .ToList();

                var removed = 0;
                foreach (var g in groups)
                {
                    if (g.Count() > 1)
                    {
                        var keep = g.OrderByDescending(x => x.Id).First();
                        var toDelete = g.Where(x => x.Id != keep.Id).ToList();
                        _context.InsuranceAmounts.RemoveRange(toDelete);
                        removed += toDelete.Count;
                    }
                }

                if (removed > 0)
                    _context.SaveChanges();

                return Json(new { success = true, removed });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, details = GetDeepMessage(ex) });
            }
        }

        private static string GetDeepMessage(Exception ex)
        {
            var cur = ex;
            while (cur.InnerException != null) cur = cur.InnerException;
            return cur.Message;
        }

        public class ExchangeDto
        {
            public decimal foreignAmount { get; set; }
            public decimal exchangeRate { get; set; }
            public int fromCurrencyId { get; set; }
        }

        public class CreateInsuranceAmountDto
        {
            public string? customer { get; set; }
            public int? customerId { get; set; }
            public int? insuranceType { get; set; }
            public string? amount { get; set; }
            public string? startDate { get; set; }
            public string? endDate { get; set; }
            public string? status { get; set; }
            public int? accountId { get; set; }
            public int? boxAccountId { get; set; }
            public string? statement { get; set; }
            public int? currencyId { get; set; }
            public ExchangeDto? exchange { get; set; }
        }

        public class EditInsuranceAmountDto : CreateInsuranceAmountDto
        {
            public int id { get; set; }
        }
    }
}
