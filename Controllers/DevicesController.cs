using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;
using Glory77.Models;

namespace Inspinia.Controllers
{
    [Authorize]
    public class DevicesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DevicesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Devices
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult List(
            int? id,
            string? deviceName,
            string? mobileNumber,
            string? deviceNumber,
            string? deviceType,
            bool? isWorking,
            decimal? balanceMin,
            decimal? balanceMax,
            int? status,
            int page = 1,
            int pageSize = 30)
        {
            var q = _db.Devices.AsQueryable();

            if (id.HasValue) q = q.Where(d => d.Id == id.Value);
            if (!string.IsNullOrWhiteSpace(deviceName)) q = q.Where(d => d.DeviceName.Contains(deviceName));
            if (!string.IsNullOrWhiteSpace(mobileNumber)) q = q.Where(d => d.MobileNumber.Contains(mobileNumber));
            if (!string.IsNullOrWhiteSpace(deviceNumber)) q = q.Where(d => d.DeviceNumber.Contains(deviceNumber));
            if (!string.IsNullOrWhiteSpace(deviceType)) q = q.Where(d => d.DeviceType.Contains(deviceType));
            if (isWorking.HasValue) q = q.Where(d => d.IsWorking == isWorking.Value);
            if (balanceMin.HasValue) q = q.Where(d => (d.Balance ?? 0) >= balanceMin.Value);
            if (balanceMax.HasValue) q = q.Where(d => (d.Balance ?? 0) <= balanceMax.Value);
            if (status.HasValue) q = q.Where(d => d.Status == status.Value);

            var totalCount = q.Count();
            var items = q
                .OrderBy(d => d.Id)
                .Skip(Math.Max(0, (page - 1) * pageSize))
                .Take(pageSize)
                .ToList();

            return Ok(new { items, totalCount });
        }

        [HttpGet]
        public IActionResult Get(int id)
        {
            var item = _db.Devices.FirstOrDefault(d => d.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] DeviceEntity model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Devices.Add(model);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, id = model.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, [FromForm] DeviceEntity input)
        {
            var item = _db.Devices.FirstOrDefault(d => d.Id == id);
            if (item == null) return NotFound();
            item.DeviceName = input.DeviceName;
            item.MobileNumber = input.MobileNumber;
            item.DeviceNumber = input.DeviceNumber;
            item.SerialNumber = input.SerialNumber;
            item.DeviceType = input.DeviceType;
            item.IsWorking = input.IsWorking;
            item.IsBusy = input.IsBusy;
            item.QueueNumber = input.QueueNumber;
            item.Balance = input.Balance;
            item.Account = input.Account;
            item.Network = input.Network;
            item.SimCode = input.SimCode;
            item.MinAmount = input.MinAmount;
            item.Coverage = input.Coverage;
            item.PurchaseDate = input.PurchaseDate;
            item.WarrantyExpiryDate = input.WarrantyExpiryDate;
            item.Status = input.Status;
            item.Notes = input.Notes;
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = _db.Devices.FirstOrDefault(d => d.Id == id);
            if (item == null) return NotFound();
            _db.Devices.Remove(item);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
    }
}
