using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ASP.Net_Core_MVC.Full.Models;
using System.Collections.Generic;

namespace Inspinia.Controllers
{
    [Authorize]
    public class BalanceDeductionVoucherController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "سندات خصم الارصدة";
            ViewData["Direction"] = "rtl";
            ViewBag.Title = "سندات خصم الارصدة";
            ViewBag.SubTitle = "السندات المالية";
            ViewBag.HTMLAttributes = "";
            ViewBag.HTMLClass = "";

            return RedirectToAction("Index", "DiscountVoucher");
        }

        [HttpPost]
        public IActionResult Create([FromBody] object model)
        {
            return Json(new { success = true, model });
        }

        [HttpPost]
        public IActionResult Edit([FromBody] object model)
        {
            return Json(new { success = true, model });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            return Json(new { success = true, id });
        }

        [HttpGet]
        public IActionResult ListPublic()
        {
            var data = new[]
            {
                new { id = 1, date = "09/18/2025", type = "سند خصم", status = "فعال", account = "حساب 1", costCenter = "مركز مالي 1", amount = 5000.00, reference = "مرجع 1", statement = "بيان 1" },
                new { id = 2, date = "09/19/2025", type = "سند خصم", status = "فعال", account = "حساب 3", costCenter = "مركز مالي 2", amount = 3500.00, reference = "مرجع 2", statement = "بيان 2" }
            };
            return Json(new { success = true, data });
        }
    }
}
