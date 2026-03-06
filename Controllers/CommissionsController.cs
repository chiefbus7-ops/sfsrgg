using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Glory77.Data;

namespace Inspinia.Controllers
{
    [Authorize]
    public class CommissionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommissionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // For now, just return the view without any specific model data
            // The Commissions page is primarily client-side rendered
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult List()
        {
            var data = _context.Customers
                .Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    mobile = 0m,
                    mtn = 0m,
                    sabafon = 0m,
                    y = 0m,
                    mobileWholesale = 0m,
                    mtnWholesale = 0m,
                    sabafonWholesale = 0m,
                    landlineInternet = 0m,
                    phone = 0m,
                    fromDate = string.Empty,
                    toDate = string.Empty
                })
                .ToList();

            return Json(new { data });
        }
    }
}