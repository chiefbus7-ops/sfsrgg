using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;
using System.Linq;

namespace Glory77.Controllers
{
    public class AccountTreeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountTreeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var exists = _context.Accounts.Any(a => a.AccountNumber == "10001" || a.AccountName == "ذمم العملاء");
                if (!exists)
                {
                    var acc = new Account
                    {
                        AccountNumber = "10001",
                        AccountName = "ذمم العملاء",
                        ParentId = null,
                        IsPrimary = true,
                        Side = null,
                        AccountNature = 1,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Accounts.Add(acc);
                    _context.SaveChanges();
                }
            }
            catch { }
            return View("~/Views/AccountTree/Index.cshtml");
        }

        [HttpGet]
        public IActionResult GetBoxes()
        {
            var boxes = _context.Accounts
                .Include(a => a.Parent)
                .Where(a => a.ParentId != null)
                .OrderBy(a => a.AccountNumber)
                .Select(a => new
                {
                    id = a.Id,
                    name = a.AccountNumber + " / " + a.AccountName
                })
                .ToList();

            return Json(new { success = true, data = boxes });
        }

        [HttpGet("/Accounts/GetCashAccounts")]
        public IActionResult GetCashAccounts()
        {
            try
            {
                var query = _context.Accounts.AsQueryable();
                var rule = _context.ReservedAccountRules
                    .AsNoTracking()
                    .FirstOrDefault(r => r.IsActive && (r.AccountName == "الصندوق" || r.AccountName.ToLower().Contains("cash")));

                if (rule != null)
                {
                    var cashRoot = _context.Accounts.AsNoTracking().FirstOrDefault(a => a.AccountNumber == rule.ForcedAccountNumber);
                    if (cashRoot != null)
                    {
                        query = _context.Accounts.Where(a => a.ParentId == cashRoot.Id);
                    }
                }

                if (rule == null || !query.Any())
                {
                    query = _context.Accounts
                        .Include(a => a.Parent)
                        .Where(a => a.ParentId != null && a.Parent.AccountNumber != null && a.Parent.AccountNumber.Trim() == "320");
                }

                var data = query
                    .OrderBy(a => a.AccountName)
                    .Select(a => new
                    {
                        id = a.Id,
                        name = (a.AccountNumber ?? string.Empty) + " / " + (a.AccountName ?? string.Empty)
                    })
                    .ToList();

                return Json(data);
            }
            catch
            {
                return Json(Array.Empty<object>());
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAccountTree(string id)
        {
            var accounts = await _context.Accounts
                .AsNoTracking()
                .OrderBy(a => a.AccountNumber)
                .Select(a => new
                {
                    id = a.Id.ToString(),
                    parent = (a.ParentId == null || a.ParentId == 0) ? "#" : a.ParentId.ToString(),
                    text = (a.AccountNumber ?? string.Empty) + " / " + (a.AccountName ?? string.Empty),
                    type = a.IsPrimary ? "primary" : "sub",
                    icon = a.IsPrimary ? "ti ti-folder" : "ti ti-file"
                })
                .ToListAsync();

            return Json(accounts);
        }
        
        [HttpGet]
        public IActionResult GetAccountTreeNested()
        {
            var all = _context.Accounts
                .Select(a => new { a.Id, a.AccountNumber, a.AccountName, a.ParentId })
                .OrderBy(a => a.AccountNumber)
                .ToList();
            
            List<object> BuildChildren(int parentId)
            {
                return all
                    .Where(x => x.ParentId == parentId)
                    .Select(x => new
                    {
                        id = x.Id,
                        code = x.AccountNumber,
                        name = x.AccountName,
                        children = BuildChildren(x.Id)
                    })
                    .ToList<object>();
            }
            
            var roots = all
                .Where(x => x.ParentId == null)
                .Select(x => new
                {
                    id = x.Id,
                    code = x.AccountNumber,
                    name = x.AccountName,
                    children = BuildChildren(x.Id)
                })
                .ToList();
            
            return Json(new { success = true, data = roots });
        }
        [HttpGet]
        public IActionResult GetAccounts(string name = null, string account = null)
        {
            try
            {
                var query = _context.Accounts
                    .Include(x => x.Parent)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(name))
                    query = query.Where(x => x.AccountName.Contains(name));

                if (!string.IsNullOrEmpty(account))
                    query = query.Where(x => x.AccountNumber.Contains(account));

                var data = query.Select(x => new
                {
                    id = x.Id,
                    name = x.AccountName,
                    accountNumber = x.AccountNumber,
                    parentId = x.ParentId, // Return the ID instead of the name
                    parentAccount = x.Parent != null 
                        ? (string.IsNullOrWhiteSpace(x.Parent.AccountNumber) 
                            ? x.Parent.AccountName 
                            : (x.Parent.AccountNumber + " " + x.Parent.AccountName)) 
                        : "-",
                    type = x.IsPrimary ? "رئيسي" : "فرعي",
                    entity = x.Side.HasValue ? (x.Side == 0 ? "شمال" : "جنوب") : "بدون",
                    nature = x.AccountNature.HasValue ? (x.AccountNature == 1 ? "ميزانية عمومية" : "أرباح وخسائر") : "غير محدد"
                }).ToList();

                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, error = ex.ToString() });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetParentAccounts()
        {
            var data = await _context.Accounts
                .Where(a => a.IsPrimary) // Only primary accounts can be parents
                .OrderBy(a => a.AccountNumber)
                .Select(a => new
                {
                    id = a.Id,
                    text = (a.AccountNumber ?? string.Empty) + " " + (a.AccountName ?? string.Empty)
                })
                .ToListAsync();

            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetParentAccountsGrouped()
        {
            var accounts = await _context.Accounts
                .Where(a => a.IsPrimary) // حسابات أب فقط
                .Select(a => new
                {
                    a.Id,
                    a.AccountName,
                    a.AccountNumber,
                    a.AccountType   // الأصول / الخصوم / الإيرادات ...
                })
                .OrderBy(a => a.AccountType)
                .ThenBy(a => a.AccountNumber)
                .ToListAsync();

            var grouped = accounts
                .GroupBy(a => a.AccountType)
                .Select(g => new
                {
                    Category = g.Key,
                    Items = g.Select(x => new
                    {
                        id = x.Id,
                        text = $"{x.AccountNumber} - {x.AccountName}"
                    })
                });

            return Json(grouped);
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAccount(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
                return NotFound(new { success = false, message = "الحساب غير موجود" });

            return Json(new { success = true, data = account });
        }

        [HttpGet]
        public async Task<IActionResult> GetAccountDetails(int id)
        {
            var account = await _context.Accounts
                .Include(a => a.Parent)
                .FirstOrDefaultAsync(a => a.Id == id);
                
            if (account == null)
                return NotFound(new { success = false, message = "الحساب غير موجود" });
                
            // Get group name if exists
            string groupName = null;
            if (account.GroupId.HasValue && account.GroupId.Value > 0)
            {
                // Assuming you have a Groups table - adjust table name as needed
                var group = await _context.Set<dynamic>()
                    .FromSqlRaw("SELECT Name FROM Groups WHERE Id = {0}", account.GroupId.Value)
                    .FirstOrDefaultAsync();
                groupName = group?.Name;
            }
            
            // Get employee name if exists
            string employeeName = null;
            if (account.EmployeeId.HasValue && account.EmployeeId.Value > 0)
            {
                // Assuming you have an Employees table - adjust table name as needed
                var employee = await _context.Set<dynamic>()
                    .FromSqlRaw("SELECT Name FROM Employees WHERE Id = {0}", account.EmployeeId.Value)
                    .FirstOrDefaultAsync();
                employeeName = employee?.Name;
            }
                
            return Json(new { 
                success = true, 
                data = new {
                    id = account.Id,
                    name = account.AccountName,
                    accountNumber = account.AccountNumber,
                    parentId = account.ParentId,
                    parentName = account.Parent?.AccountName ?? "-",
                    parentAccountNumber = account.Parent?.AccountNumber,
                    side = account.Side,
                    sideText = account.Side.HasValue ? (account.Side == 0 ? "شمال" : "جنوب") : "بدون",
                    accountType = account.IsPrimary ? 1 : 0,
                    accountTypeText = account.IsPrimary ? "رئيسي" : "فرعي",
                    accountNature = account.AccountNature,
                    accountNatureText = account.AccountNature.HasValue ? (account.AccountNature == 1 ? "ميزانية عمومية" : "أرباح وخسائر") : "غير محدد",
                    groupId = account.GroupId,
                    groupName = groupName ?? "غير محدد",
                    employeeId = account.EmployeeId,
                    employeeName = employeeName ?? "غير محدد"
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddAccount([FromBody] AddAccountDto dto)
        {
            // Basic validation
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { success = false, message = "اسم الحساب مطلوب" });

            // 5️⃣ Server-Side Protection
            if (dto.AccountType == 0 && dto.ParentId == null)
            {
                return BadRequest(new { success = false, message = "الحساب الفرعي يجب أن يكون له حساب أب" });
            }

            // Rule 2: Parent account is mandatory (but allow 0 for root accounts)
            if (dto.ParentId < 0)
                return BadRequest(new { success = false, message = "يجب اختيار الحساب الأب" });

            // Rule 3: Account side must be selected
            // if (!dto.Side.HasValue)
            //    return BadRequest(new { success = false, message = "يجب اختيار جهة الحساب: شمال / جنوب / بدون" });

            // Rule 1: Reserved account numbers validation (from database)
            var reservedRules = await _context.ReservedAccountRules
                .Where(r => r.IsActive)
                .ToDictionaryAsync(r => r.AccountName, r => r.ForcedAccountNumber);

            if (reservedRules.TryGetValue(dto.Name, out var forcedNumber))
            {
                if (dto.AccountNumber != forcedNumber)
                {
                    return BadRequest(new { 
                        success = false, 
                        message = $"رقم الحساب لهذا الاسم يجب أن يكون {forcedNumber}" 
                    });
                }
            }

            // Rule 6: Account nature validation
            // 1 = Balance Sheet (transferred annually)
            // 2 = Income Statement (not transferred)
            if (dto.AccountNature != 1 && dto.AccountNature != 2)
                return BadRequest(new { success = false, message = "طبيعة الحساب غير صحيحة" });

            // Rule 2: Prevent sub account from being parent (only check if parentId > 0)
            if (dto.ParentId > 0)
            {
                var parent = await _context.Accounts.FindAsync(dto.ParentId);
                if (parent != null && !parent.IsPrimary)
                {
                    return BadRequest(new {
                        success = false,
                        message = "لا يمكن اختيار حساب فرعي كحساب أب"
                    });
                }
            }

            var account = new Account
            {
                AccountName = dto.Name,
                AccountNumber = dto.AccountNumber,
                ParentId = dto.ParentId > 0 ? dto.ParentId : (int?)null,
                IsPrimary = dto.AccountType == 1,
                Side = dto.Side,
                AccountNature = dto.AccountNature,
                GroupId = dto.GroupId,
                EmployeeId = dto.EmployeeId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAccount(int id, [FromBody] AddAccountDto dto)
        {
            if (dto == null)
                return BadRequest(new { success = false, message = "بيانات الحساب غير صحيحة" });

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
                return NotFound(new { success = false, message = "الحساب غير موجود" });

            // Integrity Check 1: Unique Account Number (excluding self)
            if (await _context.Accounts.AnyAsync(a => a.AccountNumber == dto.AccountNumber && a.Id != id))
            {
                 return BadRequest(new { success = false, message = "رقم الحساب موجود مسبقاً لحساب آخر" });
            }

            // Integrity Check 2: Cannot change to Sub Account if it has children
            var hasChildren = await _context.Accounts.AnyAsync(a => a.ParentId == id);
            if (dto.AccountType == 0 && hasChildren) // 0 = Sub
            {
                return BadRequest(new { success = false, message = "لا يمكن تحويل الحساب إلى فرعي لأنه يحتوي على حسابات تابعة له" });
            }

            // Integrity Check 3: Circular Reference (Cannot set Parent to one of its own children)
            if (dto.ParentId.HasValue)
            {
                if (dto.ParentId.Value == id)
                     return BadRequest(new { success = false, message = "لا يمكن للحساب أن يكون أباً لنفسه" });

                // Simple check: Is the new parent actually a child of this account?
                // This is a shallow check. For deep check we need recursion, but this covers direct loops.
                var newParent = await _context.Accounts.FindAsync(dto.ParentId.Value);
                if (newParent != null && newParent.ParentId == id)
                {
                     return BadRequest(new { success = false, message = "لا يمكن اختيار حساب ابن ليكون أباً لهذا الحساب (دورة مغلقة)" });
                }
            }

            // Check if name is being changed and validation rules apply
            if (account.AccountName != dto.Name)
            {
                var reservedRules = await _context.ReservedAccountRules
                    .Where(r => r.IsActive)
                    .ToDictionaryAsync(r => r.AccountName, r => r.ForcedAccountNumber);

                if (reservedRules.TryGetValue(dto.Name, out var forcedNumber))
                {
                    if (dto.AccountNumber != forcedNumber)
                    {
                        return BadRequest(new { 
                            success = false, 
                            message = $"رقم الحساب لهذا الاسم يجب أن يكون {forcedNumber}" 
                        });
                    }
                }
            }

            account.AccountName = dto.Name;
            account.AccountNumber = dto.AccountNumber;
            account.ParentId = dto.ParentId.HasValue && dto.ParentId.Value > 0 ? dto.ParentId : (int?)null;
            account.IsPrimary = dto.AccountType == 1;
            account.Side = dto.Side;
            account.AccountNature = dto.AccountNature;
            account.GroupId = dto.GroupId;
            account.EmployeeId = dto.EmployeeId;

            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAccount(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
                return NotFound(new { success = false, message = "الحساب غير موجود" });

            // Check for children
            var hasChildren = await _context.Accounts.AnyAsync(a => a.ParentId == id);
            if (hasChildren)
                return BadRequest(new { success = false, message = "لا يمكن حذف حساب يحتوي على حسابات فرعية" });

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // Methods for managing reserved account rules
        [HttpGet]
        public async Task<IActionResult> GetReservedAccountRules()
        {
            var rules = await _context.ReservedAccountRules
                .Where(r => r.IsActive)
                .Select(r => new
                {
                    r.Id,
                    r.AccountName,
                    r.ForcedAccountNumber,
                    r.Description
                })
                .ToListAsync();

            return Json(new { success = true, data = rules });
        }

        [HttpPost]
        public async Task<IActionResult> AddReservedAccountRule([FromBody] ReservedAccountRule rule)
        {
            if (string.IsNullOrWhiteSpace(rule.AccountName) || string.IsNullOrWhiteSpace(rule.ForcedAccountNumber))
            {
                return BadRequest(new { success = false, message = "اسم الحساب ورقم الحساب مطلوبان" });
            }

            _context.ReservedAccountRules.Add(rule);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateReservedAccountRule(int id, [FromBody] ReservedAccountRule rule)
        {
            var existingRule = await _context.ReservedAccountRules.FindAsync(id);
            if (existingRule == null)
            {
                return BadRequest(new { success = false, message = "القاعدة غير موجودة" });
            }

            existingRule.AccountName = rule.AccountName;
            existingRule.ForcedAccountNumber = rule.ForcedAccountNumber;
            existingRule.Description = rule.Description;
            existingRule.IsActive = rule.IsActive;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteReservedAccountRule(int id)
        {
            var rule = await _context.ReservedAccountRules.FindAsync(id);
            if (rule == null)
            {
                return BadRequest(new { success = false, message = "القاعدة غير موجودة" });
            }

            _context.ReservedAccountRules.Remove(rule);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
