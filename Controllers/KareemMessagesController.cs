using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Inspinia.Models;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    [Authorize]
    public class KareemMessagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KareemMessagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: KareemMessages
        public IActionResult Index()
        {
            var viewModel = new object();

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(string number, string phone, string message, string sendDate, int page = 1, int pageSize = 30)
        {
            try
            {
                var q = _context.SmsMessages.AsQueryable();

                // Network contains 'كريمي' أو 'kareem' (غير حسّاس لحالة الأحرف)
                q = q.Where(x =>
                    (!string.IsNullOrEmpty(x.Network) &&
                     (EF.Functions.ILike(x.Network, "%كريمي%") ||
                      EF.Functions.ILike(x.Network, "%kareem%") ||
                      EF.Functions.ILike(x.Network, "%alkuraimi%"))) ||
                    (!string.IsNullOrEmpty(x.Message) &&
                      (EF.Functions.ILike(x.Message, "%كريمي%") ||
                       EF.Functions.ILike(x.Message, "%kareem%") ||
                       EF.Functions.ILike(x.Message, "%alkuraimi%")))
                );

                if (!string.IsNullOrEmpty(number) && int.TryParse(number, out var id))
                    q = q.Where(x => x.Id == id);
                if (!string.IsNullOrEmpty(phone))
                    q = q.Where(x => x.Sender.Contains(phone));
                if (!string.IsNullOrEmpty(message))
                    q = q.Where(x => x.Message.Contains(message));
                if (!string.IsNullOrEmpty(sendDate) && DateTime.TryParse(sendDate, out var dt))
                {
                    var start = dt.Date;
                    var end = start.AddDays(1);
                    q = q.Where(x => x.CreatedAt >= start && x.CreatedAt < end);
                }

                var totalCount = await q.CountAsync();
                var data = await q.OrderByDescending(x => x.CreatedAt)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToListAsync();

                var mapped = data.Select(d => new
                {
                    id = d.Id,
                    phone = d.Sender,
                    message = d.Message,
                    sendDate = d.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    network = d.Network
                });

                return Json(new { success = true, data = mapped, totalCount });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Server error: " + ex.Message });
            }
        }
    }
}
