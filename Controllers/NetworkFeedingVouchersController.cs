using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    public class NetworkFeedingVouchersController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "سندات التغذية الشبكات";
            return View();
        }
    }
}