using Microsoft.AspNetCore.Mvc;

namespace Glory77.Controllers
{
    public class TestController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Json(new { success = true, message = "Test controller working" });
        }
        
        [HttpPost]
        public IActionResult AddAccount()
        {
            Console.WriteLine("Test AddAccount endpoint hit");
            return Json(new { success = true, message = "Test AddAccount endpoint working" });
        }
    }
}