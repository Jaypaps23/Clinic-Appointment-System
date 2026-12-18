using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class DoctorController : Controller
    {
        private readonly DatabaseContext _context;

        public DoctorController(DatabaseContext context)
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

            var doctors = await (
                from d in _context.Doctor.AsNoTracking()
                join s in _context.ClinicStaff.AsNoTracking()
                    on d.StaffId equals s.StaffId
                orderby d.DocId
                select new DoctorRowVm
                {
                    DocId = d.DocId,
                    StaffId = d.StaffId,
                    StaffFname = s.StaffFname,
                    StaffLname = s.StaffLname,
                    StaffEmail = s.StaffEmail,
                    StaffContactNumber = s.StaffContactNumber,
                    DocSpec = d.DocSpec,
                    DocIsActive = d.DocIsActive
                }
            ).ToListAsync();

            ViewBag.TotalDoctors = doctors.Count;
            ViewBag.ActiveDoctors = doctors.Count(x => x.DocIsActive);
            ViewBag.InactiveDoctors = doctors.Count(x => !x.DocIsActive);

            return View("~/Views/Account/AdminMas/AdminDoctors.cshtml", doctors);
        }

        [HttpGet]
        public async Task<IActionResult> MySchedule(DateTime? selectedDate = null)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            var docId = HttpContext.Session.GetInt32("DocId");
            if (!docId.HasValue)
            {
                var staffId = HttpContext.Session.GetInt32("StaffId");
                if (staffId.HasValue)
                {
                    var docLookup = await _context.Doctor
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.StaffId == staffId.Value);

                    if (docLookup != null)
                    {
                        docId = docLookup.DocId;
                        HttpContext.Session.SetInt32("DocId", docLookup.DocId);
                        HttpContext.Session.SetString("DocSpec", docLookup.DocSpec ?? "");
                    }
                }
            }

            var targetDate = (selectedDate ?? DateTime.Today).Date;
            var vm = new DoctorSchedulePageVm
            {
                SelectedDate = targetDate,
                DoctorName = HttpContext.Session.GetString("FullName") ?? "Doctor",
                DocSpec = HttpContext.Session.GetString("DocSpec") ?? ""
            };

            if (!docId.HasValue)
            {
                return View("~/Views/Account/DoctorDomain/DoctorSchedule.cshtml", vm);
            }

            var docInfo = await (
                from d in _context.Doctor.AsNoTracking()
                join s in _context.ClinicStaff.AsNoTracking() on d.StaffId equals s.StaffId
                where d.DocId == docId.Value
                select new { s.StaffFname, s.StaffLname, d.DocSpec }
            ).FirstOrDefaultAsync();

            if (docInfo != null)
            {
                vm.DoctorName = $"{docInfo.StaffFname} {docInfo.StaffLname}".Trim();
                vm.DocSpec = docInfo.DocSpec;
            }

            vm.WeeklyShifts = await _context.DoctorSchedule
                .AsNoTracking()
                .Where(ds => ds.DocId == docId.Value)
                .OrderBy(ds => ds.SchedId)
                .Select(ds => new DoctorShiftRowVm
                {
                    DayOfWeek = ds.SchedDayOfWeek,
                    StartTime = ds.SchedStartTime,
                    EndTime = ds.SchedEndTime,
                    IsAvailable = ds.SchedIsAvailable
                })
                .ToListAsync();

            vm.Appointments = await (
                from a in _context.Appointment.AsNoTracking()
                join p in _context.Patient.AsNoTracking() on a.PtId equals p.pt_id
                where a.DocId == docId.Value
                orderby a.AppDate, a.AppTime
                select new DoctorScheduleApptVm
                {
                    AppId = a.AppId,
                    PatientName = $"{p.pt_fname} {p.pt_lname}".Trim(),
                    AppDate = a.AppDate,
                    AppTime = a.AppTime,
                    AppStatus = a.AppStatus
                }
            ).ToListAsync();

            return View("~/Views/Account/DoctorDomain/DoctorSchedule.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorCreateVm input)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            await using var tx = await _context.Database.BeginTransactionAsync();

            var staff = new ClinicStaff
            {
                StaffFname = input.StaffFname?.Trim() ?? "",
                StaffLname = input.StaffLname?.Trim() ?? "",
                StaffRole = "Doctor",
                StaffEmail = input.StaffEmail?.Trim() ?? "",
                StaffContactNumber = input.StaffContactNumber?.Trim() ?? ""
            };

            _context.ClinicStaff.Add(staff);
            await _context.SaveChangesAsync();

            var doctor = new Doctor
            {
                StaffId = staff.StaffId,
                DocSpec = input.DocSpec?.Trim() ?? "",
                DocIsActive = input.DocIsActive
            };

            _context.Doctor.Add(doctor);
            await _context.SaveChangesAsync();

            await tx.CommitAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DoctorEditVm input)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            var doctor = await _context.Doctor.FirstOrDefaultAsync(d => d.DocId == input.DocId);
            if (doctor == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var staff = await _context.ClinicStaff.FirstOrDefaultAsync(s => s.StaffId == doctor.StaffId);
            if (staff != null)
            {
                staff.StaffFname = input.StaffFname?.Trim() ?? "";
                staff.StaffLname = input.StaffLname?.Trim() ?? "";
                staff.StaffEmail = input.StaffEmail?.Trim() ?? "";
                staff.StaffContactNumber = input.StaffContactNumber?.Trim() ?? "";
            }

            doctor.DocSpec = input.DocSpec?.Trim() ?? "";
            doctor.DocIsActive = input.DocIsActive;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            var doctor = await _context.Doctor.FirstOrDefaultAsync(d => d.DocId == id);
            if (doctor == null)
            {
                return RedirectToAction(nameof(Index));
            }

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var appointmentIds = await _context.Appointment
                    .Where(a => a.DocId == id)
                    .Select(a => a.AppId)
                    .ToListAsync();

                var consultations = await _context.ConsultationRecord
                    .Where(c => c.DocId == id || appointmentIds.Contains(c.AppId))
                    .ToListAsync();
                if (consultations.Count > 0)
                {
                    _context.ConsultationRecord.RemoveRange(consultations);
                    await _context.SaveChangesAsync();
                }

                var schedules = await _context.DoctorSchedule
                    .Where(ds => ds.DocId == id)
                    .ToListAsync();
                if (schedules.Count > 0)
                {
                    _context.DoctorSchedule.RemoveRange(schedules);
                    await _context.SaveChangesAsync();
                }

                var appointments = await _context.Appointment
                    .Where(a => a.DocId == id)
                    .ToListAsync();
                if (appointments.Count > 0)
                {
                    _context.Appointment.RemoveRange(appointments);
                    await _context.SaveChangesAsync();
                }

                _context.Doctor.Remove(doctor);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();
                TempData["Success"] = $"Doctor #{id} deleted successfully!";
            }
            catch (DbUpdateException)
            {
                await tx.RollbackAsync();
                TempData["Error"] = $"Could not delete Doctor #{id} due to remaining database references.";
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            var doctor = await _context.Doctor.FirstOrDefaultAsync(d => d.DocId == id);
            if (doctor == null)
            {
                return RedirectToAction(nameof(Index));
            }

            doctor.DocIsActive = !doctor.DocIsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Doctor #{id} is now {(doctor.DocIsActive ? "Active" : "Inactive")}.";
            return RedirectToAction(nameof(Index));
        }
    }

    public class DoctorRowVm
    {
        public int DocId { get; set; }
        public int StaffId { get; set; }
        public string StaffFname { get; set; } = "";
        public string StaffLname { get; set; } = "";
        public string StaffEmail { get; set; } = "";
        public string StaffContactNumber { get; set; } = "";
        public string DocSpec { get; set; } = "";
        public bool DocIsActive { get; set; }
    }

    public class DoctorCreateVm
    {
        public string StaffFname { get; set; } = "";
        public string StaffLname { get; set; } = "";
        public string StaffEmail { get; set; } = "";
        public string StaffContactNumber { get; set; } = "";
        public string DocSpec { get; set; } = "";
        public bool DocIsActive { get; set; } = true;
    }

    public class DoctorEditVm : DoctorCreateVm
    {
        public int DocId { get; set; }
    }

    public class DoctorSchedulePageVm
    {
        public string DoctorName { get; set; } = "Doctor";
        public string DocSpec { get; set; } = "";
        public DateTime SelectedDate { get; set; } = DateTime.Today;
        public List<DoctorShiftRowVm> WeeklyShifts { get; set; } = new();
        public List<DoctorScheduleApptVm> Appointments { get; set; } = new();
    }

    public class DoctorShiftRowVm
    {
        public string DayOfWeek { get; set; } = "";
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class DoctorScheduleApptVm
    {
        public int AppId { get; set; }
        public string PatientName { get; set; } = "";
        public DateTime AppDate { get; set; }
        public TimeSpan AppTime { get; set; }
        public string AppStatus { get; set; } = "Pending";
    }
}