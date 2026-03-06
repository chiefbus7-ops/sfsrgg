using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CustomersEmployeesActivitiesReportsController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();
    }
}
