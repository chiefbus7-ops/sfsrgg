using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inspinia.Controllers
{
    [Authorize]
    public class WholesaleRatioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
