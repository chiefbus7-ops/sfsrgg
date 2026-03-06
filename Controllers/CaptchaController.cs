using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Drawing.Imaging;
using Glory77.Models;
using System.IO;
using System.Text;

namespace Inspinia.Controllers
{
    public class CaptchaController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CaptchaController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult GenerateCaptcha()
        {
            // توليد نص عشوائي
            string captchaText = GenerateRandomText(5);
            
            // حفظ النص في الجلسة
            HttpContext.Session.SetString("CaptchaText", captchaText);
            
            // إنشاء الصورة
            var image = GenerateCaptchaImage(captchaText);
            
#pragma warning disable CA1416 // Validate platform compatibility
            using (var stream = new MemoryStream())
            {
                image.Save(stream, ImageFormat.Png);
                return File(stream.ToArray(), "image/png");
            }
#pragma warning restore CA1416 // Validate platform compatibility
        }

        [HttpPost]
        public IActionResult VerifyCaptcha([FromBody] CaptchaVerificationModel model)
        {
            var sessionCaptcha = HttpContext.Session.GetString("CaptchaText");
            
            if (string.IsNullOrEmpty(sessionCaptcha) || string.IsNullOrEmpty(model.CaptchaInput))
            {
                return Json(new { success = false, message = "رمز التحقق غير صحيح" });
            }
            
            var normalizedInput = NormalizeCaptchaInput(model.CaptchaInput);
            var normalizedSession = NormalizeCaptchaInput(sessionCaptcha);

            if (normalizedSession.Equals(normalizedInput, StringComparison.Ordinal))
            {
                // إزالة captcha من الجلسة بعد التحقق الناجح
                HttpContext.Session.Remove("CaptchaText");
                return Json(new { success = true, message = "تم التحقق بنجاح" });
            }
            
            return Json(new { success = false, message = "رمز التحقق غير صحيح" });
        }

        private string GenerateRandomText(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var result = new StringBuilder();
            
            for (int i = 0; i < length; i++)
            {
                result.Append(chars[random.Next(chars.Length)]);
            }
            
            return result.ToString();
        }

        private Bitmap GenerateCaptchaImage(string text)
        {
            int width = 150;
            int height = 50;
            
#pragma warning disable CA1416 // Validate platform compatibility
            var bitmap = new Bitmap(width, height);
            var graphics = Graphics.FromImage(bitmap);
            var random = new Random();

            // خلفية ملونة
            var colors = new Color[] { Color.LightBlue, Color.LightGreen, Color.LightYellow, Color.LightPink };
            graphics.Clear(colors[random.Next(colors.Length)]);

            // رسم خطوط تشويش
            for (int i = 0; i < 10; i++)
            {
                var pen = new Pen(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
                graphics.DrawLine(pen, random.Next(width), random.Next(height), 
                                random.Next(width), random.Next(height));
            }

            // رسم النص
            var font = new Font("Arial", 18, FontStyle.Bold);
            var brush = new SolidBrush(Color.Black);
            
            for (int i = 0; i < text.Length; i++)
            {
                var charBrush = new SolidBrush(Color.FromArgb(random.Next(100), random.Next(100), random.Next(100)));
                float x = 10 + (i * 25) + random.Next(-5, 5);
                float y = 10 + random.Next(-5, 5);
                
                graphics.DrawString(text[i].ToString(), font, charBrush, x, y);
            }

            // إضافة نقاط تشويش
            for (int i = 0; i < 100; i++)
            {
                var pointBrush = new SolidBrush(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
                graphics.FillEllipse(pointBrush, random.Next(width), random.Next(height), 2, 2);
            }

            graphics.Dispose();
#pragma warning restore CA1416 // Validate platform compatibility
            return bitmap;
        }

        private static string NormalizeCaptchaInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            input = input.Trim();
            var sb = new StringBuilder(input.Length);
            foreach (var ch in input)
            {
                // Arabic-Indic digits ٠١٢٣٤٥٦٧٨٩
                if (ch >= '\u0660' && ch <= '\u0669')
                {
                    sb.Append((char)('0' + (ch - '\u0660')));
                }
                // Extended Arabic-Indic digits ۰۱۲۳۴۵۶۷۸۹
                else if (ch >= '\u06F0' && ch <= '\u06F9')
                {
                    sb.Append((char)('0' + (ch - '\u06F0')));
                }
                else if (!char.IsWhiteSpace(ch))
                {
                    sb.Append(char.ToUpperInvariant(ch));
                }
            }
            return sb.ToString();
        }
    }

    public class CaptchaVerificationModel
    {
        public string CaptchaInput { get; set; }
    }
}