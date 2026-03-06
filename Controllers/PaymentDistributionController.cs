using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Glory77.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;
using Inspinia.Models;
using Microsoft.AspNetCore.Authorization;

namespace Glory77.Controllers
{
    [Authorize]
    public class PaymentDistributionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentDistributionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.PaymentDistributions
                .AsNoTracking()
                .OrderByDescending(p => p.UpdateDate)
                .ThenByDescending(p => p.Id)
                .ToListAsync();
            
            var viewModel = new PaymentDistributionIndexVm
            {
                PaymentDistributions = items
            };
            return View(viewModel);
        }

        // Settings page action
        public IActionResult Settings()
        {
            var vm = new object(); // Placeholder, replace with appropriate view model

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var paymentDistributions = await _context.PaymentDistributions
                    .AsNoTracking()
                    .OrderByDescending(p => p.UpdateDate)
                    .ThenByDescending(p => p.Id)
                    .ToListAsync();

                return Json(new { success = true, data = paymentDistributions });
            }
            catch (Exception)
            {
                return Json(new { success = false, data = new List<PaymentDistribution>() });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var paymentDistribution = await _context.PaymentDistributions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id);
                if (paymentDistribution == null)
                {
                    return Json(new { success = false, message = "السجل غير موجود" });
                }
                return Json(new { success = true, data = paymentDistribution });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "حدث خطأ أثناء جلب مبدأ التوزيع" });
            }
        }
    }
}
