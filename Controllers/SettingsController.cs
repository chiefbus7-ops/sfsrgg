using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Glory77.Data;
using Glory77.Models;

namespace Glory77.Controllers
{
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        
        public SettingsController(ApplicationDbContext db) => _db = db;

        // GET: /Settings أو /Settings/Index (صفحة الإعدادات الأساسية)
        public IActionResult Index()
        {
            _db.Database.ExecuteSqlRaw(@"
                UPDATE basic_settings 
                SET manual_services_numbers = '' 
                WHERE manual_services_numbers IS NULL;
            ");
            var basic = _db.BasicSettings.FirstOrDefault();
            if (basic == null)
            {
                basic = new BasicSetting
                {
                    ManualServicesNumbers = ""
                };
                _db.BasicSettings.Add(basic);
                _db.SaveChanges();
            }
            ViewBag.CommissionAccounts = _db.Accounts
                .OrderBy(a => a.AccountNumber)
                .Select(a => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = a.AccountNumber + " - " + a.AccountName
                }).ToList();
            var vm = new BasicSettingsPageVm { BasicSetting = basic };
            return View(vm);
        }

        // GET: /Settings/Basic
        public IActionResult Basic() => NotFound();

        // GET: /Settings/ListBasicSettings?page=1&pageSize=30&number=...&send=... الخ
        [HttpGet]
        public IActionResult ListBasicSettings(
            int page = 1,
            int pageSize = 30,
            string? number = null,
            int? sendTransferServiceId = null,
            int? receiveTransferServiceId = null,
            int? instantRechargeServiceId = null,
            int? youPackagesServiceId = null,
            int? sabafonPackagesServiceId = null,
            int? sabafonUnitsServiceId = null,
            int? mobileBalanceServiceId = null,
            int? wholesaleServiceId = null,
            int? fixedDiscountsServiceId = null,
            int? internetDiscountsServiceId = null,
            int? mobileWholesaleServiceId = null,
            int? sabafonWholesaleServiceId = null,
            int? youWholesaleServiceId = null
        )
        {
            var empty = new System.Collections.Generic.List<Glory77.Models.BasicSettingRowVm>(0);
            return Json(new { success = true, totalCount = 0, items = empty });
        }

        // POST: /Settings/SaveBasicSettings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async System.Threading.Tasks.Task<IActionResult> SaveBasicSettings([FromForm] Glory77.Models.BasicSetting input)
        {
            var entity = await _db.BasicSettings.FirstOrDefaultAsync(x => x.Id == 1);
            if (entity == null)
            {
                entity = new BasicSetting { Id = 1 };
                _db.BasicSettings.Add(entity);
            }
            entity.SendTransferServiceId = input.SendTransferServiceId;
            entity.ReceiveTransferServiceId = input.ReceiveTransferServiceId;
            entity.InstantRechargeYemenMobileServiceId = input.InstantRechargeYemenMobileServiceId;
            entity.InstantRechargeServiceId = input.InstantRechargeServiceId;
            entity.YouPackagesServiceId = input.YouPackagesServiceId;
            entity.InstantRechargeWaiServiceId = input.InstantRechargeWaiServiceId;
            entity.InstantRechargeSabafonServiceId = input.InstantRechargeSabafonServiceId;
            entity.InstantRechargeYouServiceId = input.InstantRechargeYouServiceId;
            entity.SabafonPackagesServiceId = input.SabafonPackagesServiceId;
            entity.SabafonUnitsServiceId = input.SabafonUnitsServiceId;
            entity.WholesaleServiceId = input.WholesaleServiceId;
            entity.MobileBalanceServiceId = input.MobileBalanceServiceId;
            entity.InternetDiscountsServiceId = input.InternetDiscountsServiceId;
            entity.FixedDiscountsServiceId = input.FixedDiscountsServiceId;
            entity.SabafonWholesaleServiceId = input.SabafonWholesaleServiceId;
            entity.MobileWholesaleServiceId = input.MobileWholesaleServiceId;
            entity.YouWholesaleServiceId = input.YouWholesaleServiceId;
            entity.ManualServicesNumbers = input.ManualServicesNumbers;
            entity.YemenMobilePackagesServiceId = input.YemenMobilePackagesServiceId;
            entity.FixedPhoneServiceId = input.FixedPhoneServiceId;
            entity.LandlineInternetServiceId = input.LandlineInternetServiceId;
            entity.SabafonSouthPackagesServiceId = input.SabafonSouthPackagesServiceId;
            entity.InstantRechargeSabafonSouthServiceId = input.InstantRechargeSabafonSouthServiceId;
            entity.WifiCardsSalesServiceId = input.WifiCardsSalesServiceId;
            entity.DefaultCurrency = input.DefaultCurrency;
            entity.DefaultCommissionAccountId = input.DefaultCommissionAccountId;
            var smsSelected = Request.Form["SmsNotifications"].ToArray();
            entity.SmsNotificationServices = (smsSelected != null && smsSelected.Length > 0) ? string.Join(",", smsSelected) : "";
            entity.TransferBetweenAccountsNumber = input.TransferBetweenAccountsNumber;
            entity.CommissionsAddedByAdminNumber = input.CommissionsAddedByAdminNumber;
            entity.SmsPaymentNumbers = input.SmsPaymentNumbers;
            entity.ExchangeFundAccountNumber = input.ExchangeFundAccountNumber;
            entity.FullCardsSalesClientAccountNumber = input.FullCardsSalesClientAccountNumber;
            entity.DesignNumber = input.DesignNumber;
            entity.AlkareemDirectAccountNumbers = input.AlkareemDirectAccountNumbers;
            entity.AlkareemNorthAccountNumbers = input.AlkareemNorthAccountNumbers;
            entity.AlkareemSouthAccountNumbers = input.AlkareemSouthAccountNumbers;
            entity.WhatsappNumbers = input.WhatsappNumbers;
            entity.SmsPaymentWaitingMinutes = input.SmsPaymentWaitingMinutes;
            entity.AdditionalAmountForSmsPayment = input.AdditionalAmountForSmsPayment;
            entity.ProviderAmountType = input.ProviderAmountType;
            entity.FeederName = input.FeederName;
            entity.FeederPhone = input.FeederPhone;
            entity.ChatImageUploadToken = input.ChatImageUploadToken;
            entity.WebAppUrl = input.WebAppUrl;
            entity.EmployeeLoginNotificationAccounts = input.EmployeeLoginNotificationAccounts;
            entity.WhatsappConfirmationDevices = input.WhatsappConfirmationDevices;
            entity.UpdatedAtUtc = System.DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
