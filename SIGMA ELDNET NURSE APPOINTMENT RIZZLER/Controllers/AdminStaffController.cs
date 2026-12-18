using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class AdminStaffController : Controller
    {
        private readonly DatabaseContext _context;

        public AdminStaffController(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            var staffRows = await (
                from s in _context.ClinicStaff.AsNoTracking()
                join a in _context.Accounts.AsNoTracking()
                    on s.StaffId equals a.StaffId into accJoin
                from a in accJoin.DefaultIfEmpty()
                orderby s.StaffId
                select new AdminStaffRowVm
                {
                    StaffId = s.StaffId,
                    StaffFname = s.StaffFname,
                    StaffLname = s.StaffLname,
                    StaffRole = s.StaffRole,
                    StaffEmail = s.StaffEmail,
                    StaffContactNumber = s.StaffContactNumber,
                    Username = a != null ? a.Username : "",
                    IsActive = a == null || a.IsActive
                }
            ).ToListAsync();

            var vm = new AdminStaffPageVm
            {
                Staff = staffRows,
                TotalStaff = staffRows.Count,
                ReceptionistCount = staffRows.Count(s => string.Equals(s.StaffRole, "Receptionist", StringComparison.OrdinalIgnoreCase)),
                NurseCount = staffRows.Count(s => string.Equals(s.StaffRole, "Nurse", StringComparison.OrdinalIgnoreCase))
            };

            return View("~/Views/Account/AdminMas/AdminStaff.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminStaffSaveVm input)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var roleValue = string.IsNullOrWhiteSpace(input.StaffRole) ? "Receptionist" : input.StaffRole.Trim();

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var staff = new ClinicStaff
                {
                    StaffFname = input.StaffFname?.Trim() ?? "",
                    StaffLname = input.StaffLname?.Trim() ?? "",
                    StaffRole = roleValue,
                    StaffEmail = input.StaffEmail?.Trim() ?? "",
                    StaffContactNumber = input.StaffContactNumber?.Trim() ?? ""
                };

                _context.ClinicStaff.Add(staff);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(input.Username))
                {
                    var account = new Accounts
                    {
                        StaffId = staff.StaffId,
                        Username = input.Username.Trim(),
                        PasswordHash = string.IsNullOrWhiteSpace(input.PasswordHash) ? "1234" : input.PasswordHash.Trim(),
                        Role = roleValue,
                        IsActive = input.IsActive
                    };

                    _context.Accounts.Add(account);
                    await _context.SaveChangesAsync();
                }

                await tx.CommitAsync();
                TempData["Success"] = "New staff account created successfully!";
            }
            catch (DbUpdateException)
            {
                await tx.RollbackAsync();
                TempData["Error"] = "Could not create staff account. Check for duplicate username or database constraints.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdminStaffSaveVm input)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var roleValue = string.IsNullOrWhiteSpace(input.StaffRole) ? "Receptionist" : input.StaffRole.Trim();

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.ClinicStaff.FirstOrDefaultAsync(s => s.StaffId == input.StaffId);
                if (existing == null)
                    return RedirectToAction(nameof(Index));

                existing.StaffFname = input.StaffFname?.Trim() ?? existing.StaffFname;
                existing.StaffLname = input.StaffLname?.Trim() ?? existing.StaffLname;
                existing.StaffRole = roleValue;
                existing.StaffEmail = input.StaffEmail?.Trim() ?? existing.StaffEmail;
                existing.StaffContactNumber = input.StaffContactNumber?.Trim() ?? existing.StaffContactNumber;

                var account = await _context.Accounts.FirstOrDefaultAsync(a => a.StaffId == input.StaffId);
                if (account != null)
                {
                    account.Role = roleValue;
                    account.IsActive = input.IsActive;
                    if (!string.IsNullOrWhiteSpace(input.Username))
                        account.Username = input.Username.Trim();
                    if (!string.IsNullOrWhiteSpace(input.PasswordHash))
                        account.PasswordHash = input.PasswordHash.Trim();
                }
                else if (!string.IsNullOrWhiteSpace(input.Username))
                {
                    _context.Accounts.Add(new Accounts
                    {
                        StaffId = existing.StaffId,
                        Username = input.Username.Trim(),
                        PasswordHash = string.IsNullOrWhiteSpace(input.PasswordHash) ? "1234" : input.PasswordHash.Trim(),
                        Role = roleValue,
                        IsActive = input.IsActive
                    });
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                TempData["Success"] = "Staff account updated successfully!";
            }
            catch (DbUpdateException)
            {
                await tx.RollbackAsync();
                TempData["Error"] = "Could not update staff account.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var existing = await _context.ClinicStaff.FirstOrDefaultAsync(s => s.StaffId == id);
                if (existing == null)
                    return RedirectToAction(nameof(Index));

                var linkedAccounts = await _context.Accounts.Where(a => a.StaffId == id).ToListAsync();
                if (linkedAccounts.Count > 0)
                {
                    _context.Accounts.RemoveRange(linkedAccounts);
                }

                _context.ClinicStaff.Remove(existing);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                TempData["Success"] = $"Staff account STF-{id:D2} removed.";
            }
            catch (DbUpdateException)
            {
                await tx.RollbackAsync();
                TempData["Error"] = $"Cannot remove STF-{id:D2} because it is still referenced by doctor profiles or appointment records.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    public class AdminStaffPageVm
    {
        public List<AdminStaffRowVm> Staff { get; set; } = new();
        public int TotalStaff { get; set; }
        public int ReceptionistCount { get; set; }
        public int NurseCount { get; set; }
    }

    public class AdminStaffRowVm
    {
        public int StaffId { get; set; }
        public string StaffFname { get; set; } = "";
        public string StaffLname { get; set; } = "";
        public string StaffRole { get; set; } = "Receptionist";
        public string StaffEmail { get; set; } = "";
        public string StaffContactNumber { get; set; } = "";
        public string Username { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }

    public class AdminStaffSaveVm
    {
        public int StaffId { get; set; }
        public string StaffFname { get; set; } = "";
        public string StaffLname { get; set; } = "";
        public string StaffRole { get; set; } = "Receptionist";
        public string StaffEmail { get; set; } = "";
        public string StaffContactNumber { get; set; } = "";
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public bool IsActive { get; set; } = true;
    }
}