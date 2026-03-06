using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CustomerReportsController : Controller
    {
        public IActionResult Index() => View();
    }
}
