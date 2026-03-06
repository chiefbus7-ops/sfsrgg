using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    /// <summary>
    /// متحكم صفحة باقات واي فقط - لا يستخدم WifiPackages.
    /// الواجهة تستدعي API: api/BaqatWifi (نموذج BaqatWifi).
    /// </summary>
    [Authorize]
    public class BaqatWaiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
