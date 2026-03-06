using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Inspinia.Controllers
{
    [Authorize]
    public class GameCategoriesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
