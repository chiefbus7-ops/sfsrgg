using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Npgsql;
using System;
using System.Linq;

namespace Glory77.Controllers
{
    public class DatabaseHealthController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DatabaseHealthController(ApplicationDbContext db) => _db = db;

        [HttpGet("db/health")]
        public IActionResult Health()
        {
            try
            {
                var provider = _db.Database.ProviderName;
                var conn = _db.Database.GetDbConnection();
                bool canConnect = _db.Database.CanConnect();
                int appliedCount = 0;
                string? host = null;
                int? port = null;
                string? database = null;
                if (conn is NpgsqlConnection npg)
                {
                    host = npg.Host;
                    port = npg.Port;
                    database = npg.Database;
                }
                else
                {
                    host = conn.DataSource;
                    database = conn.Database;
                }
                try
                {
                    appliedCount = _db.Database.GetAppliedMigrations().Count();
                }
                catch { }
                return Json(new { success = canConnect, provider, host, port, database, appliedMigrations = appliedCount });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
