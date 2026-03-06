using Glory77.Data;
using Glory77.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Glory77.Controllers
{
    public class BasicSettingsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BasicSettingsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // صفحة العرض
        public IActionResult Index() => NotFound();

        // DataTables Ajax
        [HttpGet]
        public IActionResult List() => Json(new { success = false, message = "تم حذف صفحة الإعدادات الأساسية." });

        [HttpGet]
        public IActionResult Get(int id) => NotFound();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] BasicSetting model) => NotFound();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] BasicSetting model) => NotFound();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromForm] int id) => NotFound();
    }
}
