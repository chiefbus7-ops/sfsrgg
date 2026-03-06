using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Inspinia.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReceiptsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReceiptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ جلب رقم السند التالي
        [HttpGet("next-number")]
        public async Task<IActionResult> GetNextReceiptNumber()
        {
            try
            {
                // جلب الإعدادات أو إنشاء إعدادات افتراضية
                var settings = await _context.ReceiptSettings.FirstOrDefaultAsync();
                
                if (settings == null)
                {
                    // إنشاء إعدادات افتراضية إذا لم توجد
                    settings = new ReceiptSetting
                    {
                        ReceiptPrefix = "IN-",
                        ReceiptNextNumber = 1
                    };
                    _context.ReceiptSettings.Add(settings);
                    await _context.SaveChangesAsync();
                }

                var prefix = settings.ReceiptPrefix ?? "IN-";
                var next = settings.ReceiptNextNumber;
                var formatted = $"{prefix}{next:D4}";

                return Ok(new { receipt_number = formatted });
            }
            catch (System.Exception ex)
            {
                // Log the exception here if needed
                return StatusCode(500, new { error = "خطأ في الخادم: " + ex.Message });
            }
        }

        // ✅ تحديث الرقم التالي بعد إنشاء سند
        [HttpPost("increment-number")]
        public async Task<IActionResult> IncrementReceiptNumber()
        {
            try
            {
                var settings = await _context.ReceiptSettings.FirstOrDefaultAsync();
                
                if (settings == null)
                {
                    // إنشاء إعدادات افتراضية إذا لم توجد
                    settings = new ReceiptSetting
                    {
                        ReceiptPrefix = "IN-",
                        ReceiptNextNumber = 2 // التالي سيكون 2 لأن الأول تم استخدامه
                    };
                    _context.ReceiptSettings.Add(settings);
                }
                else
                {
                    settings.ReceiptNextNumber++;
                }

                await _context.SaveChangesAsync();
                return Ok(new { success = true });
            }
            catch (System.Exception ex)
            {
                // Log the exception here if needed
                return StatusCode(500, new { error = "خطأ في الخادم: " + ex.Message });
            }
        }
    }
}