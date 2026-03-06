using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inspinia.Controllers
{
    [Authorize]
    public class SupplierNetworkCollectionsReportsController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();
    }
}
