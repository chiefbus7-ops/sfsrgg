using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CustomerPerformanceReportsController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();
    }
}
