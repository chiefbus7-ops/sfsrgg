using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Inspinia.Models;

namespace Inspinia.Controllers
{
    [Authorize]
    public class PaymentFailureRescuePrinciplesController : Controller
    {
        public IActionResult Index()
        {
            var viewModel = new PaymentSuspensionRescuePrinciplesIndexVm
            {
                PaymentSuspensionRescuePrinciples = new List<PaymentSuspensionRescuePrinciple>
                {
                    new PaymentSuspensionRescuePrinciple
                    {
                        Id = 1,
                        PrincipleName = "مبدأ الإنقاذ لفشل السداد - أساسي",
                        Description = "قواعد التعامل مع حالات فشل السداد وإعادة المحاولة",
                        Conditions = "فشل السداد لمرة واحدة خلال 24 ساعة",
                        CreateDate = DateTime.Now.AddDays(-10),
                        UpdateDate = DateTime.Now.AddDays(-10),
                        Status = 1,
                        Notes = "محاولة تلقائية لاحقة"
                    },
                    new PaymentSuspensionRescuePrinciple
                    {
                        Id = 2,
                        PrincipleName = "مبدأ الإنقاذ لفشل السداد - متقدم",
                        Description = "إعادة المحاولة مع تغيير وسيلة الدفع أو تقسيط",
                        Conditions = "تكرار الفشل أكثر من مرتين خلال 72 ساعة",
                        CreateDate = DateTime.Now.AddDays(-9),
                        UpdateDate = DateTime.Now.AddDays(-9),
                        Status = 1,
                        Notes = "اقتراح وسيلة بديلة"
                    },
                    new PaymentSuspensionRescuePrinciple
                    {
                        Id = 3,
                        PrincipleName = "مبدأ الإنقاذ لفشل السداد - خاص",
                        Description = "استثناءات ومعالجات يدوية لحالات حرجة",
                        Conditions = "قيود بنكية أو حدود ائتمانية صارمة",
                        CreateDate = DateTime.Now.AddDays(-8),
                        UpdateDate = DateTime.Now.AddDays(-8),
                        Status = 1,
                        Notes = "يتطلب موافقة مسؤول"
                    }
                }
            };

            return View(viewModel);
        }
    }
}
