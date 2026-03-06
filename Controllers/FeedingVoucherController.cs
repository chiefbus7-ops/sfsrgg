using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Glory77.Services;

namespace Inspinia.Controllers
{
    [Authorize]
    public class FeedingVoucherController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IVoucherSequenceService _voucherSequenceService;

        public FeedingVoucherController(ApplicationDbContext context, IVoucherSequenceService voucherSequenceService)
        {
            _context = context;
            _voucherSequenceService = voucherSequenceService;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return RedirectToAction("Index", "NetworkFeeding");
        }

        public IActionResult Details(int id)
        {
            return View();
        }

        // إنشاء سند جديد عبر JSON كما في الصفحة
        public IActionResult Create()
        {
            return View();
        }

        public class FeedingVoucherDto
        {
            public int? id { get; set; }
            public string? voucherType { get; set; }
            public string? date { get; set; } // yyyy-MM-dd
            public string? fromAmount { get; set; }
            public string? toAccount { get; set; }
            public string? financialCenter { get; set; }
        }

        public class CreateFeedingRequest
        {
            public long CustomerId { get; set; }
            public int NetworkId { get; set; }
            public string TransferNo { get; set; } = "";
            public decimal Amount { get; set; }
            public string Currency { get; set; } = "YER";
            public string? SenderName { get; set; }
            public string? ReceiverName { get; set; }
            public string? CashierName { get; set; }
            public decimal? ActualAmount { get; set; }
            public string? ResponseText { get; set; }
        }

        [HttpPost]
        public IActionResult Create([FromBody] FeedingVoucherDto dto)
        {
            try
            {
                if (dto == null)
                    return Json(new { success = false, message = "بيانات غير صالحة" });

                var styles = System.Globalization.DateTimeStyles.AssumeLocal | System.Globalization.DateTimeStyles.AdjustToUniversal;
                var voucher = new FeedingVoucher
                {
                    Number = ($"FV-{DateTime.UtcNow:yyyyMMddHHmmss}"),
                    Date = DateTimeOffset.TryParse(dto.date, System.Globalization.CultureInfo.InvariantCulture, styles, out var d) ? d.ToUniversalTime() : DateTimeOffset.UtcNow,
                    Type = dto.voucherType,
                    Status = "جديد",
                    Account = dto.toAccount,
                    CostCenter = dto.financialCenter,
                    Amount = decimal.TryParse(dto.fromAmount, out var amount) ? amount : 0m,
                    Reference = null,
                    Statement = null,
                    CreatedAt = DateTimeOffset.UtcNow
                };

                _context.FeedingVouchers.Add(voucher);
                _context.SaveChanges();

                return Json(new { success = true, id = voucher.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateFromNetwork([FromBody] CreateFeedingRequest dto)
        {
            try
            {
                if (dto == null)
                    return Json(new { success = false, message = "بيانات غير صالحة" });

                if (dto.CustomerId <= 0 || dto.NetworkId <= 0 || dto.Amount <= 0 || string.IsNullOrWhiteSpace(dto.Currency))
                    return Json(new { success = false, message = "الحقول المطلوبة غير مكتملة" });

                var customerIdInt = dto.CustomerId > int.MaxValue ? int.MaxValue : (int)dto.CustomerId;
                var customer = _context.Customers.FirstOrDefault(c => c.Id == customerIdInt);
                var netProvider = _context.NetworkProviders.FirstOrDefault(n => n.Id == dto.NetworkId);
                string networkName = netProvider != null ? (netProvider.DisplayName ?? netProvider.Name) : dto.NetworkId.ToString();
                
                var nextTransferSeq = await _voucherSequenceService.GetNextSequenceAsync("NETWORK_FEEDING_TRANSFER");
                var transferNoAuto = $"TR-{DateTime.UtcNow.Year}-{nextTransferSeq:D6}";
                
                var nextVoucherSeq = await _voucherSequenceService.GetNextSequenceAsync("NETWORK_FEEDING_VOUCHER");
                var voucherNumberAuto = $"NF-{DateTime.UtcNow.Year}-{nextVoucherSeq:D6}";
                
                var voucher = new FeedingVoucher
                {
                    Number = voucherNumberAuto,
                    Date = DateTimeOffset.UtcNow,
                    Type = "NetworkFeeding",
                    Status = "جديد",
                    Account = customer != null ? customer.Name : dto.CustomerId.ToString(),
                    CostCenter = networkName,
                    Amount = dto.ActualAmount ?? dto.Amount,
                    Reference = string.IsNullOrWhiteSpace(dto.TransferNo) ? transferNoAuto : dto.TransferNo,
                    Statement = dto.ResponseText,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = string.IsNullOrWhiteSpace(dto.CashierName) ? (User?.Identity?.Name ?? null) : dto.CashierName
                };

                _context.FeedingVouchers.Add(voucher);
                _context.SaveChanges();
                
                await _voucherSequenceService.ReserveVoucherNumberAsync("NETWORK_FEEDING_TRANSFER", nextTransferSeq, nextTransferSeq);
                await _voucherSequenceService.ReserveVoucherNumberAsync("NETWORK_FEEDING_VOUCHER", nextVoucherSeq, nextVoucherSeq);

                return Json(new { success = true, id = voucher.Id, transferNo = voucher.Reference });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Edit([FromBody] FeedingVoucherDto dto)
        {
            try
            {
                var id = dto.id ?? 0;
                if (id == 0)
                    return Json(new { success = false, message = "معرّف السند غير محدد للتعديل" });

                var voucher = _context.FeedingVouchers.FirstOrDefault(x => x.Id == id);
                if (voucher == null)
                    return Json(new { success = false, message = "السند غير موجود" });

                voucher.Type = dto.voucherType ?? voucher.Type;
                voucher.Date = DateTime.TryParse(dto.date, out var d) ? d : voucher.Date;
                voucher.Amount = decimal.TryParse(dto.fromAmount, out var amount) ? amount : voucher.Amount;
                voucher.Account = dto.toAccount ?? voucher.Account;
                voucher.CostCenter = dto.financialCenter ?? voucher.CostCenter;

                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var voucher = _context.FeedingVouchers.FirstOrDefault(x => x.Id == id);
                if (voucher == null)
                    return Json(new { success = false, message = "السند غير موجود" });

                _context.FeedingVouchers.Remove(voucher);
                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult ProcessVoucher(int id)
        {
            // تنفيذ عملية معالجة السند
            return RedirectToAction("Index");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult List()
        {
            var data = _context.FeedingVouchers
                .Select(v => new
                {
                    id = v.Id,
                    number = v.Number,
                    date = v.Date.ToString("MM/dd/yyyy"),
                    type = v.Type,
                    status = v.Status,
                    account = v.Account,
                    costCenter = v.CostCenter,
                    amount = v.Amount,
                    reference = v.Reference,
                    statement = v.Statement
                })
                .ToList();

            return Json(new { data });
        }
        
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ListPublic()
        {
            var data = _context.FeedingVouchers
                .Select(v => new
                {
                    id = v.Id,
                    number = v.Number,
                    date = v.Date.ToString("MM/dd/yyyy"),
                    type = v.Type,
                    status = v.Status,
                    account = v.Account,
                    costCenter = v.CostCenter,
                    amount = v.Amount,
                    reference = v.Reference,
                    statement = v.Statement
                })
                .ToList();

            return Json(new { data });
        }

        [HttpGet]
        public IActionResult CheckData()
        {
            try
            {
                var count = _context.FeedingVouchers.Count();
                var sampleData = _context.FeedingVouchers.Take(5).ToList();
                
                var result = new { 
                    success = true, 
                    count = count,
                    sample = sampleData.Select(v => new {
                        id = v.Id,
                        number = v.Number,
                        date = v.Date.ToString("yyyy-MM-dd"),
                        type = v.Type,
                        status = v.Status,
                        account = v.Account,
                        costCenter = v.CostCenter,
                        amount = v.Amount
                    }).ToList()
                };
                
                // Log to console for debugging
                Console.WriteLine($"Feeding Vouchers Count: {count}");
                
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        // Public endpoint to check data without authentication
        [HttpGet]
        [AllowAnonymous]
        public IActionResult CheckDataPublic()
        {
            try
            {
                var count = _context.FeedingVouchers.Count();
                var sampleData = _context.FeedingVouchers.Take(5).ToList();
                
                var result = new { 
                    success = true, 
                    count = count,
                    sample = sampleData.Select(v => new {
                        id = v.Id,
                        number = v.Number,
                        date = v.Date.ToString("yyyy-MM-dd"),
                        type = v.Type,
                        status = v.Status,
                        account = v.Account,
                        costCenter = v.CostCenter,
                        amount = v.Amount
                    }).ToList()
                };
                
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        [HttpGet]
        public IActionResult ClearDummyData()
        {
            try
            {
                var dummyRecords = _context.FeedingVouchers
                    .Where(v =>
                        // Explicit test/dummy markers
                        (v.Number != null && (v.Number.Contains("test") || v.Number.Contains("dummy"))) ||
                        (v.Account != null && (v.Account.Contains("test") || v.Account.Contains("dummy"))) ||
                        (v.Status != null && (v.Status.Contains("test") || v.Status.Contains("dummy"))) ||
                        // Clearly incomplete/placeholder entries
                        (string.IsNullOrWhiteSpace(v.Number)) ||
                        (string.IsNullOrWhiteSpace(v.Account) && string.IsNullOrWhiteSpace(v.CostCenter)) ||
                        (v.Amount <= 0 && v.Reference == null && v.Statement == null)
                    )
                    .ToList();
                
                int deletedCount = dummyRecords.Count;
                
                if (deletedCount > 0)
                {
                    _context.FeedingVouchers.RemoveRange(dummyRecords);
                    _context.SaveChanges();
                }
                
                return Json(new { success = true, deletedCount = deletedCount });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
