using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly DatabaseContext _context;

        public AppointmentController(DatabaseContext context)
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

            var patients = await _context.Patient
                .AsNoTracking()
                .OrderBy(p => p.pt_id)
                .ToListAsync();

            var doctors = await (
                from d in _context.Doctor.AsNoTracking()
                join s in _context.ClinicStaff.AsNoTracking()
                    on d.StaffId equals s.StaffId
                orderby d.DocId
                select new DoctorOptionVm
                {
                    DocId = d.DocId,
                    Label = $"Dr. {s.StaffFname} {s.StaffLname} ({d.DocSpec})"
                }
            ).ToListAsync();

            var nurses = await _context.ClinicStaff
                .AsNoTracking()
                .Where(s => s.StaffRole == "Nurse")
                .OrderBy(s => s.StaffFname)
                .Select(s => new NurseOptionVm
                {
                    StaffId = s.StaffId,
                    Label = $"{s.StaffFname} {s.StaffLname}"
                })
                .ToListAsync();

            var appointments = await (
                from a in _context.Appointment.AsNoTracking()
                join p in _context.Patient.AsNoTracking()
                    on a.PtId equals p.pt_id
                join d in _context.Doctor.AsNoTracking()
                    on a.DocId equals d.DocId
                join ds in _context.ClinicStaff.AsNoTracking()
                    on d.StaffId equals ds.StaffId
                join n in _context.ClinicStaff.AsNoTracking()
                    on a.StaffId equals n.StaffId into nurseJoin
                from n in nurseJoin.DefaultIfEmpty()
                orderby a.AppId descending
                select new AppointmentRowVm
                {
                    AppId = a.AppId,
                    PtId = a.PtId,
                    PatientName = $"{p.pt_fname} {p.pt_lname}",
                    DocId = a.DocId,
                    DoctorName = $"Dr. {ds.StaffFname} {ds.StaffLname}",
                    StaffId = a.StaffId,
                    NurseName = n != null ? $"{n.StaffFname} {n.StaffLname}" : "—",
                    AppDate = a.AppDate,
                    AppTime = a.AppTime,
                    AppReason = a.AppReason,
                    AppStatus = a.AppStatus
                }
            ).ToListAsync();

            var vm = new AppointmentPageVm
            {
                Appointments = appointments,
                Patients = patients,
                Doctors = doctors,
                Nurses = nurses,
                TotalCount = appointments.Count,
                PendingCount = appointments.Count(x => x.AppStatus == "Pending"),
                ApprovedCount = appointments.Count(x => x.AppStatus == "Approved" || x.AppStatus == "Scheduled"),
                CompletedCount = appointments.Count(x => x.AppStatus == "Completed"),
                CancelledCount = appointments.Count(x => x.AppStatus == "Cancelled")
            };

            return View("~/Views/Account/AdminMas/AdminAppointment.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentSaveVm input)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var nowUtc = DateTime.UtcNow;
            var utcDate = DateTime.SpecifyKind(input.AppDate.Date, DateTimeKind.Utc);
            var parsedTime = TimeSpan.TryParse(input.AppTime, out var ts) ? ts : new TimeSpan(9, 0, 0);

            var entity = new Appointment
            {
                PtId = input.PtId,
                DocId = input.DocId,
                StaffId = input.StaffId,
                AppDate = utcDate,
                AppTime = parsedTime,
                AppReason = input.AppReason?.Trim() ?? "",
                AppStatus = string.IsNullOrWhiteSpace(input.AppStatus) ? "Pending" : input.AppStatus.Trim(),
                AppDateCreated = nowUtc,
                AppDateUpdated = nowUtc
            };

            _context.Appointment.Add(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Appointment created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AppointmentSaveVm input)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var existing = await _context.Appointment.FirstOrDefaultAsync(a => a.AppId == input.AppId);
            if (existing == null)
                return RedirectToAction(nameof(Index));

            var parsedTime = TimeSpan.TryParse(input.AppTime, out var ts) ? ts : existing.AppTime;

            existing.PtId = input.PtId;
            existing.DocId = input.DocId;
            existing.StaffId = input.StaffId;
            existing.AppDate = DateTime.SpecifyKind(input.AppDate.Date, DateTimeKind.Utc);
            existing.AppTime = parsedTime;
            existing.AppReason = input.AppReason?.Trim() ?? "";
            existing.AppStatus = input.AppStatus?.Trim() ?? existing.AppStatus;
            existing.AppDateUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Appointment updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string? cancelNote)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var existing = await _context.Appointment.FirstOrDefaultAsync(a => a.AppId == id);
            if (existing != null)
            {
                existing.AppStatus = "Cancelled";
                existing.AppDateUpdated = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Appointment #{id} cancelled.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    public class AppointmentPageVm
    {
        public List<AppointmentRowVm> Appointments { get; set; } = new();
        public List<Patient> Patients { get; set; } = new();
        public List<DoctorOptionVm> Doctors { get; set; } = new();
        public List<NurseOptionVm> Nurses { get; set; } = new();
        public int TotalCount { get; set; }
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }
    }

    public class AppointmentRowVm
    {
        public int AppId { get; set; }
        public int PtId { get; set; }
        public string PatientName { get; set; } = "";
        public int DocId { get; set; }
        public string DoctorName { get; set; } = "";
        public int StaffId { get; set; }
        public string NurseName { get; set; } = "—";
        public DateTime AppDate { get; set; }
        public TimeSpan AppTime { get; set; }
        public string AppReason { get; set; } = "";
        public string AppStatus { get; set; } = "Pending";
    }

    public class AppointmentSaveVm
    {
        public int AppId { get; set; }
        public int PtId { get; set; }
        public int DocId { get; set; }
        public int StaffId { get; set; }
        public DateTime AppDate { get; set; }
        public string AppTime { get; set; } = "";
        public string AppReason { get; set; } = "";
        public string AppStatus { get; set; } = "Pending";
    }

    public class DoctorOptionVm
    {
        public int DocId { get; set; }
        public string Label { get; set; } = "";
    }

    public class NurseOptionVm
    {
        public int StaffId { get; set; }
        public string Label { get; set; } = "";
    }
}