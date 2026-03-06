using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class ResponsesController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "ردود روبوتاتي";
            return View("~/Views/Responses/Index.cshtml");
        }
    }
}
