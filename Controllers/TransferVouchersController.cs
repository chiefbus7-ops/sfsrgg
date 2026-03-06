using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    public class TransferVouchersController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "سندات التحويل";
            return View();
        }
    }
}