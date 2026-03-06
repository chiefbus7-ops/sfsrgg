using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Inspinia.Models;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace Inspinia.Controllers
{
    [Route("Data")]
    public class DataController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public DataController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [AllowAnonymous]
        [HttpGet("")]
        public IActionResult Index()
        {
            ViewBag.Title = "البيانات";
            ViewBag.SubTitle = "إدارة البيانات";
            ViewData["Direction"] = "rtl";
            
            return View();
        }
        
        /// <summary>
        /// API Endpoint to get data items with server-side filtering
        /// </summary>
        [HttpGet("GetDataItems")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDataItems(
            string service = null,
            string customer = null,
            string readiness = null,
            string review = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            string phoneNumber = null,
            int? limit = 100)
        {
            try
            {
                // بناء الاستعلام الأساسي
                var query = _context.DataItems.AsQueryable();
                
                // تطبيق الفلاتر
                if (!string.IsNullOrEmpty(service))
                    query = query.Where(d => d.Service.Contains(service));
                    
                if (!string.IsNullOrEmpty(customer))
                    query = query.Where(d => d.Customer.Contains(customer));
                    
                if (!string.IsNullOrEmpty(readiness))
                    query = query.Where(d => d.Readiness == readiness);
                    
                if (!string.IsNullOrEmpty(review))
                    query = query.Where(d => d.Review == review);
                    
                if (dateFrom.HasValue)
                    query = query.Where(d => d.SubmissionDate >= dateFrom.Value);
                    
                if (dateTo.HasValue)
                    query = query.Where(d => d.SubmissionDate <= dateTo.Value);
                    
                if (!string.IsNullOrEmpty(phoneNumber))
                    query = query.Where(d => d.PhoneNumber.Contains(phoneNumber));
                
                // تطبيق الحد الأقصى للنتائج
                query = query.Take(limit ?? 100);
                
                // ترتيب حسب تاريخ التقديم (الأحدث أولاً)
                query = query.OrderByDescending(d => d.SubmissionDate);
                
                // تنفيذ الاستعلام
                var dataItems = await query.ToListAsync();
                
                return Json(new
                {
                    success = true,
                    data = dataItems,
                    count = dataItems.Count
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "خطأ في تحميل البيانات: " + ex.Message
                });
            }
        }
        
        /// <summary>
        /// API Endpoint to get a single data item by ID
        /// </summary>
        [HttpGet("GetDataItem")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDataItem(int id)
        {
            var item = await _context.DataItems.FindAsync(id);
            
            if (item == null)
                return NotFound(new { success = false, message = "البيانات غير موجودة" });
                
            return Json(new { success = true, data = item });
        }

        [HttpPost("Create")]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] DataItem dto)
        {
            if (dto == null) return BadRequest(new { success = false });
            dto.CreatedDate = DateTime.UtcNow;
            _context.DataItems.Add(dto);
            await _context.SaveChangesAsync();
            return Json(new { success = true, id = dto.Id });
        }

        [HttpPost("Update")]
        [AllowAnonymous]
        public async Task<IActionResult> Update([FromBody] DataItem dto)
        {
            if (dto == null || dto.Id <= 0) return BadRequest(new { success = false });
            var item = await _context.DataItems.FindAsync(dto.Id);
            if (item == null) return NotFound(new { success = false });
            item.Service = dto.Service;
            item.Device = dto.Device;
            item.Card = dto.Card;
            item.ExecutionLink = dto.ExecutionLink;
            item.PhoneNumber = dto.PhoneNumber;
            item.SimOrDevice = dto.SimOrDevice;
            item.SubmissionDate = dto.SubmissionDate;
            item.Review = dto.Review;
            item.Readiness = dto.Readiness;
            item.Customer = dto.Customer;
            item.ProcessPrice = dto.ProcessPrice;
            item.ActualPrice = dto.ActualPrice;
            item.AdditionalAmount = dto.AdditionalAmount;
            item.Cost = dto.Cost;
            item.Currency = dto.Currency;
            item.CustomerNumber = dto.CustomerNumber;
            item.Name = dto.Name;
            item.Description = dto.Description;
            item.Category = dto.Category;
            item.Status = dto.Status;
            item.Notes = dto.Notes;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost("Delete")]
        [AllowAnonymous]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            var item = await _context.DataItems.FindAsync(id);
            if (item == null) return NotFound(new { success = false });
            _context.DataItems.Remove(item);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}