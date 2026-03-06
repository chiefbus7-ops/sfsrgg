using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using System.Threading.Tasks;

namespace Inspinia.Controllers
{
    public class ImageUploadController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "الرجاء اختيار صورة صحيحة";
                return RedirectToAction(nameof(Index));
            }
            var ext = Path.GetExtension(file.FileName);
            var allowed = new[] { ".png", ".jpg", ".jpeg", ".gif", ".webp" };
            if (Array.IndexOf(allowed, ext?.ToLowerInvariant() ?? "") < 0)
            {
                TempData["Error"] = "صيغة الملف غير مدعومة";
                return RedirectToAction(nameof(Index));
            }
            var root = Directory.GetCurrentDirectory();
            var uploadDir = Path.Combine(root, "wwwroot", "uploads");
            Directory.CreateDirectory(uploadDir);
            var name = DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff") + "_" + Guid.NewGuid().ToString("N") + ext;
            var full = Path.Combine(uploadDir, name);
            using (var stream = new FileStream(full, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await file.CopyToAsync(stream);
            }
            TempData["Message"] = "تم رفع الصورة بنجاح";
            TempData["FileUrl"] = "/uploads/" + name;
            return RedirectToAction(nameof(Index));
        }
    }
}
