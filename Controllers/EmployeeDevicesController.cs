using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class EmployeeDevicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
