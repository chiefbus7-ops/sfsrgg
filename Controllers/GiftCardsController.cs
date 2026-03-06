using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inspinia.Controllers
{
    [Authorize]
    public class GiftCardsController : Controller
    {
        public IActionResult Index() => View();
    }
}
