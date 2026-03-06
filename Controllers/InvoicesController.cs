using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;

namespace Inspinia.Controllers
{
    [Authorize]
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InvoicesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // For now, just return the view without any specific model data
            // The Invoices page is primarily client-side rendered
            return View();
        }
        
        [AllowAnonymous]
        [HttpGet]
        public IActionResult List()
        {
            var data = _context.WarehouseReceipts
                .Select(r => new
                {
                    number = r.ReceiptNumber,
                    customer = r.SupplierName,
                    insuranceAmount = 0m,
                    previousBalance = 0m,
                    totalDaily = r.Total,
                    status = string.Empty,
                    created = r.ReceiptDate.ToString("yyyy-MM-dd")
                })
                .ToList();

            return Json(new { data });
        }
    }
}