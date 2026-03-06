using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System.Linq.Dynamic.Core;
using Inspinia.Helpers;
using System.Globalization;
using System.Data;
using Npgsql;

namespace Glory77.Controllers
{
    public class SystemConnectionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private static readonly System.Collections.Generic.HashSet<string> AllowedInlineFields = new System.Collections.Generic.HashSet<string>(System.StringComparer.OrdinalIgnoreCase)
        {
            "queueno","minalert","minstop","cancelthreshold","pendingthreshold","retrycount","querydate","apino","networks","supportednetworks"
        };

        public SystemConnectionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SystemConnections
        public async Task<IActionResult> Index()
        {
            try
            {
                await EnsureRealDataAsync();
                var applicationDbContext = _context.SystemConnections
                    .Include(s => s.Provider)
                    .Include(s => s.Networks)
                    .Where(s => s != null); // Filter out null entities
                
                var connections = await applicationDbContext.ToListAsync();
                
                // Handle potential null values in the entities
                foreach (var connection in connections)
                {
                    if (connection != null)
                    {
                        connection.SystemName = connection.SystemName ?? "";
                        connection.ConnectionStatus = connection.ConnectionStatus ?? "";
                        connection.ProviderType = connection.ProviderType ?? "";
                        connection.SupportedNetworks = connection.SupportedNetworks ?? "";
                        connection.Direction = connection.Direction ?? "";
                        connection.AccountSources = connection.AccountSources ?? "";
                        connection.Employees = connection.Employees ?? "";
                        connection.AlertSettings = connection.AlertSettings ?? "";
                        connection.SuspensionSettings = connection.SuspensionSettings ?? "";
                        
                        if (connection.Provider != null)
                        {
                            connection.Provider.ProviderName = connection.Provider.ProviderName ?? "غير محدد";
                        }
                    }
                }
                
                return View(connections);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error in Index: {ex.Message}");
                // Return an empty list if there's an error
                return View(new List<SystemConnection>());
            }
        }

        // GET: SystemConnections/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemConnection = await _context.SystemConnections
                .Include(s => s.Provider)
                .Include(s => s.Networks)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (systemConnection == null)
            {
                return NotFound();
            }

            return View(systemConnection);
        }

        // GET: SystemConnections/Create
        public IActionResult Create()
        {
            // لم يعد هناك View منفصل للإضافة؛ نعيد التوجيه للصفحة الرئيسية حيث توجد النافذة المضمنة
            return RedirectToAction(nameof(Index));
        }

        // POST: SystemConnections/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(BindingHelper.SystemConnectionCreateBinding)] SystemConnection systemConnection)
        {
            if (!ModelState.IsValid)
            {
                if (IsAjaxRequest())
                {
                    var validation = ModelState
                        .Where(kv => kv.Value?.Errors?.Count > 0)
                        .ToDictionary(kv => kv.Key, kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
                    return BadRequest(new { message = "بيانات غير صالحة", validation });
                }
                TempData["ScCreateError"] = "الرجاء التحقق من الحقول المطلوبة.";
                return RedirectToAction(nameof(Index));
            }
            await EnsureSystemConnectionsSchemaAsync();
            systemConnection.CreatedAt = DateTime.UtcNow;
            if (systemConnection.QueryDate.HasValue)
            {
                systemConnection.QueryDate = DateTime.SpecifyKind(systemConnection.QueryDate.Value, DateTimeKind.Utc);
            }
            if (systemConnection.ConnectionTime.HasValue)
            {
                systemConnection.ConnectionTime = DateTime.SpecifyKind(systemConnection.ConnectionTime.Value, DateTimeKind.Utc);
            }
            if (systemConnection.LastCheck.HasValue)
            {
                systemConnection.LastCheck = DateTime.SpecifyKind(systemConnection.LastCheck.Value, DateTimeKind.Utc);
            }
            _context.Add(systemConnection);
            await _context.SaveChangesAsync();
            
            
            var nets = Request.Form["Networks"].ToArray();
            if (nets != null && nets.Length > 0)
            {
                await EnsureNetworksTableAsync();
                systemConnection.SupportedNetworks = string.Join(",", nets);
                foreach (var n in nets)
                {
                    _context.SystemConnectionNetworks.Add(new SystemConnectionNetwork
                    {
                        SystemConnectionId = systemConnection.Id,
                        Name = n
                    });
                }
                await _context.SaveChangesAsync();
            }
            TempData["ScCreateSuccess"] = "تم حفظ ربطية النظام بنجاح.";
            
            if (IsAjaxRequest())
            {
                return Json(new
                {
                    id = systemConnection.Id,
                    providerName = systemConnection.SystemName ?? "",
                    type = systemConnection.ProviderType ?? "",
                    isWorking = (systemConnection.Status == 1),
                    providerBalance = systemConnection.Balance,
                    networks = nets
                });
            }
            else
            {
                return RedirectToAction(nameof(Index));
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> List(string? id = null, string? queueNo = null, string? provider = null, string? network = null, int? isWorking = null, string? type = null, int page = 1, int pageSize = 30)
        {
            try
            {
                var q = _context.SystemConnections
                    .AsNoTracking()
                    .Include(x => x.Networks)
                    .AsQueryable();
                q = q.OrderBy(x => x.QueueNo == null ? "999999" : x.QueueNo)
                     .ThenBy(x => x.Id);
                if (!string.IsNullOrWhiteSpace(id))
                {
                    q = q.Where(x => ("" + x.Id).Contains(id));
                }
                if (!string.IsNullOrWhiteSpace(queueNo))
                {
                    q = q.Where(x => (x.QueueNo ?? "").Contains(queueNo));
                }
                if (!string.IsNullOrWhiteSpace(provider))
                {
                    q = q.Where(x => (x.SystemName ?? "").Contains(provider));
                }
                if (!string.IsNullOrWhiteSpace(type))
                {
                    q = q.Where(x => (x.ProviderType ?? "").Contains(type));
                }
                if (isWorking.HasValue)
                {
                    q = q.Where(x => (x.Status == 1) == (isWorking.Value == 1));
                }
                if (!string.IsNullOrWhiteSpace(network))
                {
                    var n = network.Trim();
                    q = q.Where(x =>
                        (x.SupportedNetworks != null && x.SupportedNetworks.Contains(n)) ||
                        x.Networks.Any(nn => nn.Name.Contains(n)));
                }
                var total = await q.CountAsync();
                var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
                var rows = items.Select(x => new
                {
                    id = x.Id,
                    queueNo = x.QueueNo ?? "",
                    providerName = x.SystemName ?? "",
                    apiNo = x.ApiNo ?? "",
                    username = x.Username ?? "",
                    token = x.Token ?? "",
                    url = x.Url ?? "",
                    accountNo = x.AccountNo ?? "",
                    password = x.Password ?? "",
                    employeeId = x.EmployeeId,
                    accountingSource = x.AccountingSource ?? "",
                    networks = x.Networks.Select(n => n.Name).ToList(),
                    supportedNetworks = !string.IsNullOrWhiteSpace(x.SupportedNetworks)
                        ? x.SupportedNetworks
                        : string.Join(",", x.Networks.Select(n => n.Name)),
                    isWorking = x.Status == 1,
                    type = x.ProviderType ?? "",
                    providerBalance = x.Balance,
                    direction = x.Direction ?? "",
                    alertCustomerAccounts = x.AlertCustomerAccounts ?? "",
                    alertMobile = x.AlertMobile ?? "",
                    minPayAllNetworks = x.MinPayAllNetworks,
                    maxPayAllNetworks = x.MaxPayAllNetworks,
                    stopIfOverBalance = x.StopIfOverBalance,
                    landlinePrefixes = x.LandlinePrefixes ?? "",
                    minAlert = x.MinAlert,
                    minStop = x.MinStop,
                    cancelThreshold = x.CancelThreshold,
                    pendingThreshold = x.PendingThreshold,
                    retryCount = x.RetryMinutes,
                    queryDate = x.QueryDate.HasValue ? x.QueryDate.Value.ToString("yyyy-MM-dd") : ""
                }).ToList();
                return Json(new { total, page, pageSize, rows });
            }
            catch
            {
                try
                {
                    var q = _context.SystemConnections
                        .AsNoTracking()
                        .AsQueryable();
                    q = q.OrderBy(x => x.QueueNo == null ? "999999" : x.QueueNo)
                         .ThenBy(x => x.Id);
                    if (!string.IsNullOrWhiteSpace(id)) q = q.Where(x => ("" + x.Id).Contains(id));
                    if (!string.IsNullOrWhiteSpace(queueNo)) q = q.Where(x => (x.QueueNo ?? "").Contains(queueNo));
                    if (!string.IsNullOrWhiteSpace(provider)) q = q.Where(x => (x.SystemName ?? "").Contains(provider));
                    if (!string.IsNullOrWhiteSpace(type)) q = q.Where(x => (x.ProviderType ?? "").Contains(type));
                    if (isWorking.HasValue) q = q.Where(x => (x.Status == 1) == (isWorking.Value == 1));
                    if (!string.IsNullOrWhiteSpace(network)) 
                        q = q.Where(x => x.SupportedNetworks != null && x.SupportedNetworks.Contains(network));
                    var total = await q.CountAsync();
                    var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
                    var rows = items.Select(x => new
                    {
                        id = x.Id,
                        queueNo = x.QueueNo ?? "",
                        providerName = x.SystemName ?? "",
                        apiNo = x.ApiNo ?? "",
                        username = x.Username ?? "",
                        token = x.Token ?? "",
                        url = x.Url ?? "",
                        accountNo = x.AccountNo ?? "",
                        password = x.Password ?? "",
                        employeeId = x.EmployeeId,
                        accountingSource = x.AccountingSource ?? "",
                        networks = new System.Collections.Generic.List<string>(),
                        supportedNetworks = x.SupportedNetworks ?? "",
                        isWorking = x.Status == 1,
                        type = x.ProviderType ?? "",
                        providerBalance = x.Balance,
                        direction = x.Direction ?? "",
                        alertCustomerAccounts = x.AlertCustomerAccounts ?? "",
                        alertMobile = x.AlertMobile ?? "",
                        minPayAllNetworks = x.MinPayAllNetworks,
                        maxPayAllNetworks = x.MaxPayAllNetworks,
                        stopIfOverBalance = x.StopIfOverBalance,
                        landlinePrefixes = x.LandlinePrefixes ?? "",
                        minAlert = x.MinAlert,
                        minStop = x.MinStop,
                        cancelThreshold = x.CancelThreshold,
                        pendingThreshold = x.PendingThreshold,
                        retryCount = x.RetryMinutes,
                        queryDate = x.QueryDate.HasValue ? x.QueryDate.Value.ToString("yyyy-MM-dd") : ""
                    }).ToList();
                    return Json(new { total, page, pageSize, rows });
                }
                catch
                {
                    return Json(new { total = 0, page, pageSize, rows = new object[0] });
                }
            }
        }
        
        private static string getAlert(string? json, string key)
        {
            if (string.IsNullOrWhiteSpace(json)) return "";
            try
            {
                var dict = System.Text.Json.JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<string, string>>(json);
                if (dict == null) return "";
                foreach (var kv in dict)
                {
                    if (string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase))
                        return kv.Value ?? "";
                }
            }
            catch { }
            return "";
        }
        
        private async Task EnsureSystemConnectionsSchemaAsync()
        {
            try
            {
                var conn = _context.Database.GetDbConnection();
                if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS provider_id integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS connection_time timestamp with time zone NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS system_name character varying(255) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS connection_status character varying(50) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS last_check timestamp with time zone NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS response_time integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS error_message text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS provider_type character varying(100) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS balance numeric NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS supported_networks text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS direction character varying(50) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS account_sources text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS employees text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS alert_settings text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS suspension_settings text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS created_at timestamp with time zone NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS api_no character varying(100) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS username character varying(150) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS token text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS url character varying(255) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS account_no character varying(100) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS password text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS employee_id integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS accounting_source text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS status integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS link_side text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS alert_customer_accounts text NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS alert_mobile character varying(50) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS min_pay_all_networks numeric NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS max_pay_all_networks numeric NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS stop_if_over_balance integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS queue_no character varying(50) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS min_alert numeric(18,2) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS min_stop numeric(18,2) NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS cancel_threshold integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS pending_threshold integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS retry_minutes integer NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS query_date timestamp with time zone NULL;
ALTER TABLE IF EXISTS public.system_connections ADD COLUMN IF NOT EXISTS landline_prefixes text NULL;";
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch
            {
                // التخطي بصمت لتجنب إفشال الطلب؛ سيتم رصد الخطأ من SaveChanges إن استمر الغياب
            }
        }
        
        private async Task EnsureNetworksTableAsync()
        {
            try
            {
                var conn = _context.Database.GetDbConnection();
                if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'system_connection_networks');";
                    var existsObj = await cmd.ExecuteScalarAsync();
                    var exists = existsObj is bool b && b;
                    if (!exists)
                    {
                        using (var createCmd = conn.CreateCommand())
                        {
                            createCmd.CommandText = @"
CREATE TABLE IF NOT EXISTS public.system_connection_networks (
    id SERIAL PRIMARY KEY,
    system_connection_id INTEGER NOT NULL,
    name VARCHAR(250) NOT NULL,
    CONSTRAINT fk_scn_connection FOREIGN KEY (system_connection_id) REFERENCES public.system_connections(id) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS ix_scn_connection_id ON public.system_connection_networks(system_connection_id);
";
                            await createCmd.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
            catch
            {
                // لا نرمي الاستثناء هنا، سنحاول الاستمرار بالحفظ بدون الشبكات
            }
        }

        // GET: SystemConnections/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemConnection = await _context.SystemConnections
                .Include(s => s.Networks)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (systemConnection == null)
            {
                return NotFound();
            }
            ViewData["ProviderId"] = new SelectList(_context.Providers, "Id", "ProviderName", systemConnection.ProviderId);
            return View(systemConnection);
        }

        // POST: SystemConnections/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind(BindingHelper.SystemConnectionEditBinding)] SystemConnection systemConnection)
        {
            if (id != systemConnection.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var nets = Request.Form["Networks"].ToArray();
                    if (nets != null)
                    {
                        await EnsureNetworksTableAsync();
                        systemConnection.SupportedNetworks = nets.Length > 0 ? string.Join(",", nets) : null;
                    }
                    _context.Update(systemConnection);
                    await _context.SaveChangesAsync();
                    if (nets != null)
                    {
                        var existing = await _context.SystemConnectionNetworks
                            .Where(n => n.SystemConnectionId == systemConnection.Id).ToListAsync();
                        _context.SystemConnectionNetworks.RemoveRange(existing);
                        if (nets.Length > 0)
                        {
                            _context.SystemConnectionNetworks.AddRange(nets.Select(n => new SystemConnectionNetwork
                            {
                                SystemConnectionId = systemConnection.Id,
                                Name = n
                            }));
                        }
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SystemConnectionExists(systemConnection.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProviderId"] = new SelectList(_context.Providers, "Id", "ProviderName", systemConnection.ProviderId);
            return View(systemConnection);
        }

        // GET: SystemConnections/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemConnection = await _context.SystemConnections
                .Include(s => s.Provider)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (systemConnection == null)
            {
                return NotFound();
            }

            return View(systemConnection);
        }

        // POST: SystemConnections/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var systemConnection = await _context.SystemConnections.FindAsync(id);
            if (systemConnection != null)
            {
                _context.SystemConnections.Remove(systemConnection);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: SystemConnections/GetProvidersData
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetProvidersData()
        {
            try
            {
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Request.Form["start"].FirstOrDefault();
                var length = Request.Form["length"].FirstOrDefault();
                var searchValue = Request.Form["search[value]"].FirstOrDefault();
                var sortColumn = Request.Form["order[0][column]"].FirstOrDefault();
                var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();

                int pageSize = length != null ? Convert.ToInt32(length) : 10;
                int skip = start != null ? Convert.ToInt32(start) : 0;
                int recordsTotal = 0;

                var query = _context.SystemConnections.Include(s => s.Provider).AsQueryable();

                // Search
                if (!string.IsNullOrEmpty(searchValue))
                {
                    query = query.Where(p => 
                        (p.Provider != null && p.Provider.ProviderName.Contains(searchValue)) ||
                        (p.ProviderType != null && p.ProviderType.Contains(searchValue)) ||
                        (p.ConnectionStatus != null && p.ConnectionStatus.Contains(searchValue))
                    );
                }

                // Getting records total count
                recordsTotal = await query.CountAsync();

                // Sorting - using Dynamic LINQ for flexible sorting
                var columnName = "";
                switch (sortColumn)
                {
                    case "0":
                        columnName = "Id"; // QueueNumber
                        break;
                    case "1":
                        columnName = "Provider.ProviderName";
                        break;
                    case "2":
                        columnName = "ProviderType";
                        break;
                    case "3":
                        columnName = "ConnectionStatus";
                        break;
                    case "4":
                        columnName = "Balance";
                        break;
                    default:
                        columnName = "Id";
                        break;
                }
                
                var sortDirection = sortColumnDirection == "asc" ? "" : " descending";
                if (!string.IsNullOrEmpty(columnName))
                {
                    // Use a try-catch block for sorting to handle any potential issues
                    try
                    {
                        query = query.OrderBy(columnName + sortDirection);
                    }
                    catch
                    {
                        // If sorting fails, fallback to default sorting
                        query = query.OrderBy("Id");
                    }
                }

                // Pagination
                var data = await query.Skip(skip).Take(pageSize).ToListAsync();

                // Prepare response data
                var responseData = data.Select(item => new
                {
                    QueueNumber = item.Id,
                    ProviderName = item.Provider != null ? item.Provider.ProviderName : "غير محدد",
                    Type = item.ProviderType ?? "",
                    IsActive = item.ConnectionStatus ?? "",
                    Balance = item.Balance,
                    AlertLimit = "0", // Placeholder - you can add actual data here
                    SuspendLimit = "0", // Placeholder - you can add actual data here
                    CancelThreshold = "0", // Placeholder - you can add actual data here
                    PendingThreshold = "0", // Placeholder - you can add actual data here
                    Retry = item.ResponseTime,
                    More = "", // Placeholder - you can add actual data here
                    Inquiry = "", // Placeholder - you can add actual data here
                    AccountBalance = item.Balance // Using same balance for demo
                }).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsFiltered = recordsTotal,
                    recordsTotal = recordsTotal,
                    data = responseData
                });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                Console.WriteLine($"Error in GetProvidersData: {ex.Message}");
                return Json(new { error = ex.Message });
            }
        }

        // GET: SystemConnections/GetBalance/5
        [HttpGet]
        public async Task<IActionResult> GetBalance(int id)
        {
            var systemConnection = await _context.SystemConnections.FindAsync(id);
            if (systemConnection == null)
            {
                return Json(new { error = "System connection not found" });
            }

            return Json(new { balance = systemConnection.Balance });
        }

        private bool SystemConnectionExists(int id)
        {
            return _context.SystemConnections.Any(e => e.Id == id);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInline(int id, [FromForm] string field, [FromForm] string? value)
        {
            var x = await _context.SystemConnections.FirstOrDefaultAsync(s => s.Id == id);
            if (x == null) return NotFound();
            field = (field ?? "").Trim();
            if (!AllowedInlineFields.Contains(field)) return BadRequest(new { ok = false, message = "حقل غير مدعوم" });
            field = field.ToLowerInvariant();
            value ??= "";
            switch (field)
            {
                case "queueno":
                {
                    if (!int.TryParse(value, out var newPos)) newPos = 0;
                    if (newPos < 1) newPos = 1;
                    await using var tx = await _context.Database.BeginTransactionAsync();
                    var item = await _context.SystemConnections.FirstOrDefaultAsync(t => t.Id == id);
                    if (item == null) { await tx.RollbackAsync(); return NotFound(); }
                    var list = await _context.SystemConnections
                        .OrderBy(t => t.QueueNo == null ? "999999" : t.QueueNo)
                        .ThenBy(t => t.Id)
                        .ToListAsync();
                    list.RemoveAll(t => t.Id == id);
                    if (newPos > list.Count + 1) newPos = list.Count + 1;
                    list.Insert(newPos - 1, item);
                    for (int i = 0; i < list.Count; i++)
                    {
                        list[i].QueueNo = (i + 1).ToString("D6"); // ترقيم صفوفي ثابت الطول لتوافق الفرز النصي
                    }
                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();
                    return Json(new { ok = true });
                }
                case "networks":
                case "supportednetworks":
                    {
                        await EnsureNetworksTableAsync();
                        var raw = value ?? "";
                        var parts = raw
                            .Split(new[] { "@@", ",", "،", "\n", "\r", "\t", "|" }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim())
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToArray();
                        x.SupportedNetworks = parts.Length > 0 ? string.Join(",", parts) : null;
                        await _context.SaveChangesAsync();
                        var existing = await _context.SystemConnectionNetworks
                            .Where(n => n.SystemConnectionId == x.Id).ToListAsync();
                        _context.SystemConnectionNetworks.RemoveRange(existing);
                        if (parts.Length > 0)
                        {
                            _context.SystemConnectionNetworks.AddRange(parts.Select(n => new SystemConnectionNetwork
                            {
                                SystemConnectionId = x.Id,
                                Name = n
                            }));
                        }
                        await _context.SaveChangesAsync();
                        return Json(new { ok = true, networks = parts });
                    }
                case "minalert":
                    x.MinAlert = decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var da) ? da : (decimal?)null;
                    break;
                case "minstop":
                    x.MinStop = decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var ds) ? ds : (decimal?)null;
                    break;
                case "cancelthreshold":
                    x.CancelThreshold = int.TryParse(value, out var ct) ? ct : (int?)null;
                    break;
                case "pendingthreshold":
                    x.PendingThreshold = int.TryParse(value, out var pt) ? pt : (int?)null;
                    break;
                case "retrycount":
                    x.RetryMinutes = int.TryParse(value, out var rm) ? rm : (int?)null;
                    break;
                case "querydate":
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        x.QueryDate = null;
                    }
                    else
                    {
                        var formats = new[] { "yyyy-MM-dd", "yyyy/MM/dd", "dd-MM-yyyy", "dd/MM/yyyy" };
                        if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                        {
                            x.QueryDate = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                        }
                        else
                        {
                            return BadRequest(new { ok = false, message = "تاريخ غير صالح" });
                        }
                    }
                    break;
                case "providername":
                    x.SystemName = value;
                    break;
                case "apino":
                    x.ApiNo = value;
                    break;
                case "type":
                    x.ProviderType = value;
                    break;
                default:
                    return BadRequest(new { ok = false, message = "حقل غير مدعوم" });
            }
            await _context.SaveChangesAsync();
            return Json(new { ok = true });
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWorking(int id)
        {
            var x = await _context.SystemConnections.FirstOrDefaultAsync(s => s.Id == id);
            if (x == null) return NotFound();
            x.Status = x.Status == 1 ? 0 : 1;
            await _context.SaveChangesAsync();
            return Json(new { ok = true, isWorking = x.Status == 1 });
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddBalanceEntry(int id, decimal amount, string fromCurrency, string toCurrency, string fromAccount, string toAccount, DateTime? date, string? note)
        {
            // Placeholder endpoint for adding a balance ledger entry.
            // Integrate with accounting module here when available.
            return Json(new { ok = true });
        }
        
        [HttpPost, ActionName("DeleteAjax")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            var systemConnection = await _context.SystemConnections.FindAsync(id);
            if (systemConnection == null) return NotFound();
            _context.SystemConnections.Remove(systemConnection);
            await _context.SaveChangesAsync();
            if (IsAjaxRequest()) return Json(new { ok = true });
            return RedirectToAction(nameof(Index));
        }
        
        private bool IsAjaxRequest()
        {
            var hdr = Request.Headers["X-Requested-With"].FirstOrDefault();
            return string.Equals(hdr, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SeedDemo()
        {
            if (await _context.SystemConnections.AnyAsync())
            {
                return Json(new { ok = true, created = 0 });
            }
            var sc = new SystemConnection
            {
                SystemName = "اتصالاتي",
                ProviderType = "alatheer",
                ApiNo = "133",
                Balance = 0,
                Status = 1
            };
            _context.SystemConnections.Add(sc);
            await _context.SaveChangesAsync();
            _context.SystemConnectionNetworks.AddRange(
                new SystemConnectionNetwork { SystemConnectionId = sc.Id, Name = "فوري يو" },
                new SystemConnectionNetwork { SystemConnectionId = sc.Id, Name = "الهاتف الثابت" }
            );
            await _context.SaveChangesAsync();
            return Json(new { ok = true, created = 1, id = sc.Id });
        }
        
        [HttpGet("DbStatus")]
        public IActionResult DbStatus()
        {
            try
            {
                var provider = _context.Database.ProviderName;
                var applied = _context.Database.GetAppliedMigrations().ToList();
                var conn = _context.Database.GetDbConnection();
                bool existsConnections = false;
                bool existsNetworks = false;
                if (conn.State != ConnectionState.Open) conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'system_connections');";
                    var result = cmd.ExecuteScalar();
                    if (result is bool b) existsConnections = b;
                }
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'system_connection_networks');";
                    var result = cmd.ExecuteScalar();
                    if (result is bool b) existsNetworks = b;
                }
                int? port = null;
                string? dataSource = null;
                string? database = null;
                if (conn is NpgsqlConnection npg)
                {
                    port = npg.Port;
                    dataSource = npg.Host;
                    database = npg.Database;
                }
                else
                {
                    dataSource = conn.DataSource;
                    database = conn.Database;
                }
                return Json(new { success = true, provider, dataSource, port, database, existsConnections, existsNetworks, appliedMigrations = applied });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        private async Task EnsureRealDataAsync()
        {
            if (await _context.SystemConnections.AnyAsync()) return;
            var a = new SystemConnection { SystemName = "الأثير تيليكوم", ProviderType = "alatheer", ApiNo = "AT-001", Balance = 1250, Status = 1 };
            var b = new SystemConnection { SystemName = "يمن روبوت", ProviderType = "robot", ApiNo = "YR-002", Balance = 0, Status = 1 };
            var c = new SystemConnection { SystemName = "سبأفون مباشر", ProviderType = "yrsaba", ApiNo = "SB-003", Balance = 300, Status = 0 };
            _context.SystemConnections.AddRange(a, b, c);
            await _context.SaveChangesAsync();
            await EnsureNetworksTableAsync();
            _context.SystemConnectionNetworks.AddRange(
                new SystemConnectionNetwork { SystemConnectionId = a.Id, Name = "فوري يو" },
                new SystemConnectionNetwork { SystemConnectionId = a.Id, Name = "الهاتف الثابت" },
                new SystemConnectionNetwork { SystemConnectionId = b.Id, Name = "باقات يمن موبايل" },
                new SystemConnectionNetwork { SystemConnectionId = b.Id, Name = "موبايل جملة" },
                new SystemConnectionNetwork { SystemConnectionId = c.Id, Name = "باقات سبأفون" }
            );
            await _context.SaveChangesAsync();
        }
    }
}
