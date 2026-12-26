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

            var staffList = await _context.ClinicStaff
                .AsNoTracking()
                .OrderBy(s => s.StaffId)
                .ToListAsync();

            var accountsByStaffId = await _context.Accounts
                .AsNoTracking()
                .GroupBy(a => a.StaffId)
                .Select(g => g.First())
                .ToDictionaryAsync(a => a.StaffId);

            var doctorsByStaffId = await _context.Doctor
                .AsNoTracking()
                .GroupBy(d => d.StaffId)
                .Select(g => g.First())
                .ToDictionaryAsync(d => d.StaffId);

            var staffRows = staffList.Select(s =>
            {
                accountsByStaffId.TryGetValue(s.StaffId, out var acc);
                doctorsByStaffId.TryGetValue(s.StaffId, out var doc);

                return new AdminStaffRowVm
                {
                    StaffId = s.StaffId,
                    StaffFname = s.StaffFname,
                    StaffLname = s.StaffLname,
                    StaffRole = s.StaffRole,
                    StaffEmail = s.StaffEmail,
                    StaffContactNumber = s.StaffContactNumber,
                    Username = acc?.Username ?? "",
                    IsActive = acc?.IsActive ?? true,
                    DocSpec = doc?.DocSpec ?? ""
                };
            }).ToList();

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
            var isDoctor = string.Equals(roleValue, "Doctor", StringComparison.OrdinalIgnoreCase);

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

                if (isDoctor)
                {
                    _context.Doctor.Add(new Doctor
                    {
                        StaffId = staff.StaffId,
                        DocSpec = string.IsNullOrWhiteSpace(input.DocSpec) ? "General Medicine" : input.DocSpec.Trim(),
                        DocIsActive = input.IsActive
                    });
                    await _context.SaveChangesAsync();
                }

                if (!string.IsNullOrWhiteSpace(input.Username))
                {
                    _context.Accounts.Add(new Accounts
                    {
                        StaffId = staff.StaffId,
                        Username = input.Username.Trim(),
                        PasswordHash = string.IsNullOrWhiteSpace(input.PasswordHash) ? "1234" : input.PasswordHash.Trim(),
                        Role = roleValue,
                        IsActive = input.IsActive
                    });
                    await _context.SaveChangesAsync();
                }

                await tx.CommitAsync();
                TempData["Success"] = isDoctor
                    ? "New doctor staff account created successfully!"
                    : "New staff account created successfully!";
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
            var isDoctor = string.Equals(roleValue, "Doctor", StringComparison.OrdinalIgnoreCase);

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

                var existingDoctor = await _context.Doctor.FirstOrDefaultAsync(d => d.StaffId == input.StaffId);
                if (isDoctor)
                {
                    if (existingDoctor != null)
                    {
                        existingDoctor.DocSpec = string.IsNullOrWhiteSpace(input.DocSpec)
                            ? existingDoctor.DocSpec
                            : input.DocSpec.Trim();
                        existingDoctor.DocIsActive = input.IsActive;
                    }
                    else
                    {
                        _context.Doctor.Add(new Doctor
                        {
                            StaffId = existing.StaffId,
                            DocSpec = string.IsNullOrWhiteSpace(input.DocSpec) ? "General Medicine" : input.DocSpec.Trim(),
                            DocIsActive = input.IsActive
                        });
                    }
                }
                else if (existingDoctor != null)
                {
                    existingDoctor.DocIsActive = false;
                }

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

                // 1. Clean up linked Doctor and its dependent records first (flushing each step for RESTRICT FKs)
                var doctor = await _context.Doctor.FirstOrDefaultAsync(d => d.StaffId == id);
                if (doctor != null)
                {
                    var appointmentIds = await _context.Appointment
                        .Where(a => a.DocId == doctor.DocId)
                        .Select(a => a.AppId)
                        .ToListAsync();

                    var consultations = await _context.ConsultationRecord
                        .Where(c => c.DocId == doctor.DocId || appointmentIds.Contains(c.AppId))
                        .ToListAsync();
                    if (consultations.Count > 0)
                    {
                        _context.ConsultationRecord.RemoveRange(consultations);
                        await _context.SaveChangesAsync();
                    }

                    var schedules = await _context.DoctorSchedule
                        .Where(ds => ds.DocId == doctor.DocId)
                        .ToListAsync();
                    if (schedules.Count > 0)
                    {
                        _context.DoctorSchedule.RemoveRange(schedules);
                        await _context.SaveChangesAsync();
                    }

                    var appointments = await _context.Appointment
                        .Where(a => a.DocId == doctor.DocId)
                        .ToListAsync();
                    if (appointments.Count > 0)
                    {
                        _context.Appointment.RemoveRange(appointments);
                        await _context.SaveChangesAsync();
                    }

                    _context.Doctor.Remove(doctor);
                    await _context.SaveChangesAsync();
                }

                // 2. Remove linked Accounts
                var linkedAccounts = await _context.Accounts.Where(a => a.StaffId == id).ToListAsync();
                if (linkedAccounts.Count > 0)
                {
                    _context.Accounts.RemoveRange(linkedAccounts);
                    await _context.SaveChangesAsync();
                }

                // 3. Remove ClinicStaff
                _context.ClinicStaff.Remove(existing);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();
                TempData["Success"] = $"Staff account STF-{id:D2} removed.";
            }
            catch (DbUpdateException)
            {
                await tx.RollbackAsync();
                TempData["Error"] = $"Cannot remove STF-{id:D2} because it is still referenced by other database records.";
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
        public string DocSpec { get; set; } = "";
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
        public string? DocSpec { get; set; }
    }
}