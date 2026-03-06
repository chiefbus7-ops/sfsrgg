using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Glory77.Services;
using System;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    [Authorize]
    public class VoucherController : Controller
    {
        private readonly IVoucherSequenceService _voucherSequenceService;

        public VoucherController(IVoucherSequenceService voucherSequenceService)
        {
            _voucherSequenceService = voucherSequenceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetNextVoucherNumber(string type)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(type))
                    return Json(new { success = false, message = "نوع السند غير صالح" });

                var seq = await _voucherSequenceService.GetNextSequenceAsync(type);
                var number = FormatVoucherNumber(type, seq);

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        sequence = seq,
                        number = number
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private static string FormatVoucherNumber(string type, int sequence)
        {
            var code = type switch
            {
                "CREDIT_RECHARGE" => "CR",
                "CASH_RECHARGE" => "CS",
                "BANK_DEPOSIT" => "BD",
                "FINANCIAL_TRANSFER" => "FT",
                _ => "VC"
            };
            return $"{code}-{DateTime.Now.Year}-{sequence:D6}";
        }
    }
}
