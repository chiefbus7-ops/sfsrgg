using Microsoft.AspNetCore.Mvc;

namespace Glory77.Controllers
{
    public class Test2Controller : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Json(new { success = true, message = "Test2 controller working" });
        }
        
        [HttpPost]
        public IActionResult AddAccount()
        {
            Console.WriteLine("Test2 AddAccount endpoint hit");
            return Json(new { success = true, message = "Test2 AddAccount endpoint working" });
        }
    }
}