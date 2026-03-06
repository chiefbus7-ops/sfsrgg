using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    public class FeedingVouchersController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "سندات التغذية الشبكات";
            return View();
        }
    }
}