using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class NetworkFeedingController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "التغذية عبر الشبكات";
            return View();
        }
    }
}