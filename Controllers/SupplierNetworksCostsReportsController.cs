using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inspinia.Controllers
{
    [Authorize]
    public class SupplierNetworksCostsReportsController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();
    }
}
