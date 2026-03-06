using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Inspinia.Models;

namespace Inspinia.Controllers
{
    [Authorize]
    public class RealSlidesController : Controller
    {
        // GET: RealSlides
        public IActionResult Index()
        {
            var viewModel = new SlidesIndexVm { Slides = new List<Slide>() };
            return View(viewModel);
        }
    }
}
