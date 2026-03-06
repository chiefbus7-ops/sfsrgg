using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Inspinia.Models;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class SmsMessagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SmsMessagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SmsMessages
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(string number, string sender, string message, string deviceId, string network, string sendDate, int page = 1, int pageSize = 30)
        {
            try
            {
                var query = _context.SmsMessages.AsQueryable();

                if (!string.IsNullOrEmpty(number))
                {
                    if (int.TryParse(number, out int id))
                        query = query.Where(x => x.Id == id);
                }

                if (!string.IsNullOrEmpty(sender))
                    query = query.Where(x => x.Sender.Contains(sender));

                if (!string.IsNullOrEmpty(message))
                    query = query.Where(x => x.Message.Contains(message));

                if (!string.IsNullOrEmpty(deviceId))
                    query = query.Where(x => x.DeviceId.Contains(deviceId));

                if (!string.IsNullOrEmpty(network))
                    query = query.Where(x => x.Network.Contains(network));

                if (!string.IsNullOrEmpty(sendDate))
                {
                    if (DateTime.TryParse(sendDate, out var dt))
                    {
                        var start = dt.Date;
                        var end = start.AddDays(1);
                        query = query.Where(x => x.CreatedAt >= start && x.CreatedAt < end);
                    }
                }

                var totalCount = await query.CountAsync();
                var data = await query.OrderByDescending(x => x.CreatedAt)
                                     .Skip((page - 1) * pageSize)
                                     .Take(pageSize)
                                     .ToListAsync();

                var mapped = data.Select(d => new
                {
                    id = d.Id,
                    phone = d.Sender,
                    message = d.Message,
                    sendDate = d.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    network = d.Network,
                    deviceId = d.DeviceId,
                    status = d.Status,
                    description = d.Description
                });

                return Json(new { success = true, data = mapped, totalCount });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Server error: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string phone, string message, string status, string description, string sendAt)
        {
            try
            {
                var sms = new SmsMessage
                {
                    Sender = phone,
                    Message = message,
                    Status = status,
                    Description = description,
                    Time = DateTime.Now.ToString("HH:mm:ss"),
                    CreatedAt = DateTime.Now,
                    // Note: deviceId and network might be set from system logic later
                    DeviceId = "WEB-UI",
                    Network = "General"
                };
                
                _context.SmsMessages.Add(sms);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "تم حفظ الرسالة بنجاح" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var msg = await _context.SmsMessages.FindAsync(id);
                if (msg == null) return Json(new { success = false, message = "الرسالة غير موجودة" });

                _context.SmsMessages.Remove(msg);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "تم الحذف بنجاح" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, string phone, string message, string status, string description)
        {
            try
            {
                var msg = await _context.SmsMessages.FindAsync(id);
                if (msg == null) return Json(new { success = false, message = "الرسالة غير موجودة" });
                
                msg.Sender = phone ?? msg.Sender;
                msg.Message = message ?? msg.Message;
                if (!string.IsNullOrWhiteSpace(status)) msg.Status = status;
                if (description != null) msg.Description = description;
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "تم التعديل بنجاح" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> GetMessage(int id)
        {
            var msg = await _context.SmsMessages.FindAsync(id);
            if (msg == null) return Json(new { success = false, message = "الرسالة غير موجودة" });
            return Json(new { success = true, data = msg });
        }
    }
}
