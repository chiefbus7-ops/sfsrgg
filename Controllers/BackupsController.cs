using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.StaticFiles;
using Inspinia.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class BackupsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BackupsController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var list = _db.Backups.AsNoTracking()
                .OrderByDescending(b => b.CreateDate)
                .ToList();
            var viewModel = new BackupsIndexVm { Backups = list };
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Download(int id)
        {
            var backup = _db.Backups.AsNoTracking().FirstOrDefault(b => b.Id == id);
            if (backup == null) return NotFound();
            var content = $"Backup: {backup.BackupName} at {backup.CreateDate:yyyy-MM-dd HH:mm:ss}";
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);
            return File(bytes, "application/octet-stream", $"{backup.BackupName}.bak");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var backup = _db.Backups.FirstOrDefault(b => b.Id == id);
            if (backup == null)
            {
                TempData["Error"] = "السجل غير موجود";
                return RedirectToAction(nameof(Index));
            }
            _db.Backups.Remove(backup);
            _db.SaveChanges();
            TempData["Message"] = "تم حذف النسخة الاحتياطية بنجاح";
            return RedirectToAction(nameof(Index));
        }
        
        [HttpGet]
        public IActionResult Create()
        {
            var name = $"database_backup_{DateTime.UtcNow:yyyyMMdd_HHmmss}";
            var backup = new Backup
            {
                BackupName = name,
                Description = "سجل نسخة احتياطية",
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow,
                Status = 1,
                Notes = ""
            };
            _db.Backups.Add(backup);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
