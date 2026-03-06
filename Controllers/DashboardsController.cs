using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class DashboardsController : Controller
    {
        public IActionResult Index1() => View();
        public IActionResult Index2() => View();
        public IActionResult Index3() => View();
        public IActionResult PaymentDashboard() => View();
        public IActionResult ElectricityDashboard() => View("Index1");
        public IActionResult WaterDashboard() => View("Index3");
    }
}