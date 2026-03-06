using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Models;
using Glory77.Data;

namespace Glory77.Controllers
{
    public class DatabaseCheckController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DatabaseCheckController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> CheckUserTypes()
        {
            try
            {
                // Get all users with their roles
                var users = await _context.Users
                    .Select(u => new { 
                        u.Id, 
                        u.FullName, 
                        u.Email, 
                        u.Role,
                        RoleDisplayName = u.Role.ToString(),
                        RoleEnglishName = u.Role.GetEnglishName()
                    })
                    .ToListAsync();

                // Group by role to see distribution
                var roleDistribution = users
                    .GroupBy(u => u.Role)
                    .Select(g => new {
                        Role = g.Key,
                        RoleDisplayName = g.Key.ToString(),
                        RoleEnglishName = g.Key.GetEnglishName(),
                        Count = g.Count(),
                        Users = g.Select(u => new { u.Id, u.FullName, u.Email }).ToList()
                    })
                    .ToList();

                ViewBag.Users = users;
                ViewBag.RoleDistribution = roleDistribution;
                ViewBag.TotalUsers = users.Count;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}