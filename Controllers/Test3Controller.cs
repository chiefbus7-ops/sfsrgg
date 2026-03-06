using Microsoft.AspNetCore.Mvc;

namespace Glory77.Controllers
{
    public class Test3Controller : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Json(new { success = true, message = "Test3 controller working" });
        }
        
        [HttpPost]
        public IActionResult TestPost()
        {
            Console.WriteLine("Test3 TestPost endpoint hit");
            return Json(new { success = true, message = "Test3 TestPost endpoint working" });
        }
    }
}