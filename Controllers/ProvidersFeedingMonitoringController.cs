using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inspinia.Controllers
{
    [Authorize]
    public class ProvidersFeedingMonitoringController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
