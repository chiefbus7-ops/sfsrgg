using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers
{
    [Authorize]
    public class DistributorCommissionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DistributorCommissionsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // For now, just return the view without any specific model data
            // The Distributor Commissions page is primarily client-side rendered
            return View();
        }

        [HttpGet]
        public IActionResult GetData(int? year, int? month, decimal? amount, int? distributorId)
        {
            try
            {
                var query = _context.Vouchers
                    .Where(v => v.VoucherType == "DistributorCommission");

                // تطبيق الفلاتر
                if (year.HasValue)
                {
                    query = query.Where(v => v.VoucherDate.Year == year.Value);
                }

                if (month.HasValue)
                {
                    query = query.Where(v => v.VoucherDate.Month == month.Value);
                }

                if (distributorId.HasValue)
                {
                    query = query.Where(v => v.Entries.Any(e => e.AccountType == "Distributor" && e.AccountId == distributorId.Value));
                }

                // ملاحظة: فلترة المبلغ تتم بعد التجميع أو يمكن محاولة تطبيقها هنا إذا كانت القيمة دقيقة
                
                var vouchersList = query
                    .OrderByDescending(v => v.VoucherDate)
                    .Select(v => new
                    {
                        id = v.Id,
                        number = v.VoucherNumber,
                        date = v.VoucherDate,
                        amount = v.Entries.Sum(e => e.Debit),
                        distributor = v.Entries.FirstOrDefault(e => e.AccountType == "Distributor") != null 
                                      ? "موزع " + v.Entries.FirstOrDefault(e => e.AccountType == "Distributor").AccountId 
                                      : "غير محدد",
                        customer = "عميل عام",
                        year = v.VoucherDate.Year,
                        month = v.VoucherDate.Month,
                        time = v.VoucherDate.ToString("HH:mm")
                    })
                    .ToList(); // تنفيذ الاستعلام

                // تطبيق فلترة المبلغ في الذاكرة (للحقول المحسوبة)
                if (amount.HasValue)
                {
                    vouchersList = vouchersList.Where(v => v.amount == amount.Value).ToList();
                }

                return Json(new { data = vouchersList });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var voucher = _context.Vouchers.Find(id);
            if (voucher != null)
            {
                _context.Vouchers.Remove(voucher);
                _context.SaveChanges();
                return Json(new { success = true, message = "تم حذف السند بنجاح" });
            }
            return Json(new { success = false, message = "السند غير موجود" });
        }
    }
}