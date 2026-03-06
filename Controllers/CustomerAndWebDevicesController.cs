using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Inspinia.Models;
using Glory77.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Npgsql;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CustomerAndWebDevicesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CustomerAndWebDevicesController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            // Create sample data for demonstration
            var viewModel = new CustomerAndWebDevicesIndexVm
            {
                CustomerDevices = new List<CustomerDevice>
                {
                    new CustomerDevice { Id = 1, CustomerId = 1, DeviceId = "SRV123456", DeviceType = "خادم", CreatedAt = DateTime.Now.AddDays(-30) },
                    new CustomerDevice { Id = 2, CustomerId = 2, DeviceId = "NET789012", DeviceType = "جهاز شبكة", CreatedAt = DateTime.Now.AddDays(-29) },
                    new CustomerDevice { Id = 3, CustomerId = 3, DeviceId = "STO345678", DeviceType = "جهاز تخزين", CreatedAt = DateTime.Now.AddDays(-28) }
                },
                WebDevices = new List<WebDevice>
                {
                    new WebDevice
                    {
                        Id = 1,
                        DeviceTypeId = 1,
                        DeviceType = "خادم ويب",
                        SerialNumber = "WEB123456",
                        PurchaseDate = DateTime.Now.AddYears(-2),
                        WarrantyExpiryDate = DateTime.Now.AddMonths(6),
                        Status = 1,
                        Notes = "خادم ويب رئيسي"
                    },
                    new WebDevice
                    {
                        Id = 2,
                        DeviceTypeId = 2,
                        DeviceType = "جهاز شبكة",
                        SerialNumber = "NET789012",
                        PurchaseDate = DateTime.Now.AddYears(-1),
                        WarrantyExpiryDate = DateTime.Now.AddMonths(12),
                        Status = 1,
                        Notes = "جهاز شبكة للويب"
                    },
                    new WebDevice
                    {
                        Id = 3,
                        DeviceTypeId = 3,
                        DeviceType = "جهاز أمان",
                        SerialNumber = "SEC345678",
                        PurchaseDate = DateTime.Now.AddMonths(-6),
                        WarrantyExpiryDate = DateTime.Now.AddMonths(18),
                        Status = 0,
                        Notes = "جهاز أمان معطل"
                    }
                }
            };

            return View(viewModel);
        }
        
        [HttpGet("CustomerAndWebDevices/DbStatus")]
        public IActionResult DbStatus()
        {
            try
            {
                var provider = _db.Database.ProviderName;
                var conn = _db.Database.GetDbConnection();
                bool existsCustomerDevices = false;
                bool existsWebDevices = false;
                if (conn.State != ConnectionState.Open) conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'CustomerDevices');";
                    var result = cmd.ExecuteScalar();
                    if (result is bool b) existsCustomerDevices = b;
                }
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'web_devices');";
                    var result = cmd.ExecuteScalar();
                    if (result is bool b) existsWebDevices = b;
                }
                int? port = null;
                string? host = null;
                string? database = null;
                if (conn is NpgsqlConnection npg)
                {
                    port = npg.Port;
                    host = npg.Host;
                    database = npg.Database;
                }
                else
                {
                    host = conn.DataSource;
                    database = conn.Database;
                }
                var counts = new
                {
                    customerDevices = _db.CustomerDevices.Count(),
                    webDevices = _db.WebDevices.Count()
                };
                return Json(new { success = true, provider, host, port, database, existsCustomerDevices, existsWebDevices, counts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
