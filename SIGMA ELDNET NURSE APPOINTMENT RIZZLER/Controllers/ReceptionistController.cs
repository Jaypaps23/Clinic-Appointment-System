using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class ReceptionistController : Controller
    {
        private readonly DatabaseContext _context;

        public ReceptionistController(DatabaseContext context)
        {
            _context = context;
        }

        private bool IsAuthorized()
        {
            var role = HttpContext.Session.GetString("Role");
            return !string.IsNullOrWhiteSpace(role);
        }

        private void PopulateStaffBag()
        {
            var fullName = HttpContext.Session.GetString("FullName");
            var staffId = HttpContext.Session.GetInt32("StaffId");
            ViewBag.StaffName = string.IsNullOrWhiteSpace(fullName) ? "Receptionist" : fullName;
            ViewBag.StaffCode = staffId.HasValue ? $"STF-{staffId.Value:D2}" : "STF-00";
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");
            PopulateStaffBag();

            var doctors = await (
                from d in _context.Doctor.AsNoTracking()
                join s in _context.ClinicStaff.AsNoTracking() on d.StaffId equals s.StaffId
                orderby d.DocId
                select new ReceptionistDoctorRowVm
                {
                    DocId = d.DocId,
                    DoctorName = $"Dr. {s.StaffFname} {s.StaffLname}".Trim(),
                    DocSpec = d.DocSpec ?? "",
                    Contact = s.StaffContactNumber ?? "",
                    IsActive = d.DocIsActive
                }
            ).ToListAsync();

            var nurses = await _context.ClinicStaff.AsNoTracking()
                .Where(s => s.StaffRole == "Nurse")
                .OrderBy(s => s.StaffFname)
                .Select(s => new ReceptionistNurseOptionVm
                {
                    StaffId = s.StaffId,
                    Label = $"{s.StaffFname} {s.StaffLname}".Trim()
                })
                .ToListAsync();

            var queue = await (
                from a in _context.Appointment.AsNoTracking()
                join p in _context.Patient.AsNoTracking() on a.PtId equals p.pt_id
                join d in _context.Doctor.AsNoTracking() on a.DocId equals d.DocId
                join ds in _context.ClinicStaff.AsNoTracking() on d.StaffId equals ds.StaffId
                join n in _context.ClinicStaff.AsNoTracking() on a.StaffId equals n.StaffId into nj
                from n in nj.DefaultIfEmpty()
                orderby a.AppDate descending, a.AppTime descending
                select new ReceptionistAppointmentRowVm
                {
                    AppId = a.AppId,
                    PtId = a.PtId,
                    PatientName = $"{p.pt_fname} {p.pt_lname}".Trim(),
                    DocId = a.DocId,
                    DoctorName = $"Dr. {ds.StaffFname} {ds.StaffLname}".Trim(),
                    StaffId = a.StaffId,
                    NurseName = n != null ? $"{n.StaffFname} {n.StaffLname}".Trim() : "",
                    AppDate = a.AppDate,
                    AppTime = a.AppTime,
                    AppReason = a.AppReason ?? "",
                    AppStatus = a.AppStatus ?? "Pending"
                }
            ).ToListAsync();

            var today = DateTime.UtcNow.Date;
            var vm = new ReceptionistDashboardVm
            {
                IncomingCount = queue.Count(x => x.AppStatus == "Pending"),
                CheckedInTodayCount = queue.Count(x => x.AppDate.Date == today && x.AppStatus != "Cancelled"),
                AvailableDoctorsCount = doctors.Count(x => x.IsActive),
                Queue = queue.Take(8).ToList(),
                Doctors = doctors,
                Nurses = nurses
            };

            return View("~/Views/Account/Receptionist/ReceptionistDashboard.cshtml", vm);
        }

        [HttpGet]
        public async Task<IActionResult> Appointments(string? status = null)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");
            PopulateStaffBag();

            var patients = await _context.Patient.AsNoTracking()
                .OrderBy(p => p.pt_lname).ThenBy(p => p.pt_fname)
                .ToListAsync();

            var doctors = await (
                from d in _context.Doctor.AsNoTracking()
                join s in _context.ClinicStaff.AsNoTracking() on d.StaffId equals s.StaffId
                orderby d.DocId
                select new ReceptionistDoctorOptionVm
                {
                    DocId = d.DocId,
                    Label = $"Dr. {s.StaffFname} {s.StaffLname} ({d.DocSpec})"
                }
            ).ToListAsync();

            var nurses = await _context.ClinicStaff.AsNoTracking()
                .Where(s => s.StaffRole == "Nurse")
                .OrderBy(s => s.StaffFname)
                .Select(s => new ReceptionistNurseOptionVm
                {
                    StaffId = s.StaffId,
                    Label = $"{s.StaffFname} {s.StaffLname}".Trim()
                })
                .ToListAsync();

            var rows = await (
                from a in _context.Appointment.AsNoTracking()
                join p in _context.Patient.AsNoTracking() on a.PtId equals p.pt_id
                join d in _context.Doctor.AsNoTracking() on a.DocId equals d.DocId
                join ds in _context.ClinicStaff.AsNoTracking() on d.StaffId equals ds.StaffId
                join n in _context.ClinicStaff.AsNoTracking() on a.StaffId equals n.StaffId into nj
                from n in nj.DefaultIfEmpty()
                orderby a.AppId descending
                select new ReceptionistAppointmentRowVm
                {
                    AppId = a.AppId,
                    PtId = a.PtId,
                    PatientName = $"{p.pt_fname} {p.pt_lname}".Trim(),
                    DocId = a.DocId,
                    DoctorName = $"Dr. {ds.StaffFname} {ds.StaffLname}".Trim(),
                    StaffId = a.StaffId,
                    NurseName = n != null ? $"{n.StaffFname} {n.StaffLname}".Trim() : "",
                    AppDate = a.AppDate,
                    AppTime = a.AppTime,
                    AppReason = a.AppReason ?? "",
                    AppStatus = a.AppStatus ?? "Pending"
                }
            ).ToListAsync();

            var vm = new ReceptionistAppointmentsPageVm
            {
                SelectedStatus = status ?? "ALL",
                TotalCount = rows.Count,
                PendingCount = rows.Count(x => x.AppStatus == "Pending"),
                ApprovedCount = rows.Count(x => x.AppStatus == "Approved" || x.AppStatus == "Scheduled"),
                CompletedCount = rows.Count(x => x.AppStatus == "Completed"),
                Appointments = rows,
                Patients = patients,
                Doctors = doctors,
                Nurses = nurses
            };

            return View("~/Views/Account/Receptionist/ReceptionistAppointment.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAppointment(ReceptionistAppointmentInputVm input)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var nowUtc = DateTime.UtcNow;
            var parsedTime = TimeSpan.TryParse(input.AppointmentTime, out var ts) ? ts : new TimeSpan(9, 0, 0);
            var staffId = input.StaffId > 0
    ? input.StaffId
    : await _context.ClinicStaff.AsNoTracking().Select(s => s.StaffId).FirstOrDefaultAsync();
            var entity = new Appointment
            {
                PtId = input.PtId,
                DocId = input.DocId,
                StaffId = staffId,
                AppDate = DateTime.SpecifyKind(input.AppointmentDate.Date, DateTimeKind.Utc),
                AppTime = parsedTime,
                AppReason = input.Reason?.Trim() ?? "",
                AppStatus = string.IsNullOrWhiteSpace(input.Status) ? "Pending" : input.Status.Trim(),
                AppDateCreated = nowUtc,
                AppDateUpdated = nowUtc
            };

            _context.Appointment.Add(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Appointment created.";
            return RedirectToAction(nameof(Appointments));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppointment(ReceptionistAppointmentInputVm input)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var appt = await _context.Appointment.FirstOrDefaultAsync(a => a.AppId == input.BookingId);
            if (appt == null) return RedirectToAction(nameof(Appointments));

            if (input.DocId > 0) appt.DocId = input.DocId;
            if (input.StaffId > 0) appt.StaffId = input.StaffId;
            appt.AppDate = DateTime.SpecifyKind(input.AppointmentDate.Date, DateTimeKind.Utc);
            if (TimeSpan.TryParse(input.AppointmentTime, out var ts)) appt.AppTime = ts;
            if (!string.IsNullOrWhiteSpace(input.Reason)) appt.AppReason = input.Reason.Trim();
            appt.AppStatus = string.IsNullOrWhiteSpace(input.Status) ? "Approved" : input.Status.Trim();
            appt.AppDateUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Appointment APP-{appt.AppId:D2} updated.";

            return RedirectToAction(input.ReturnTo == "Dashboard" ? nameof(Dashboard) : nameof(Appointments));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelAppointment(int BookingId, string? CancelReason)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var appt = await _context.Appointment.FirstOrDefaultAsync(a => a.AppId == BookingId);
            if (appt != null)
            {
                appt.AppStatus = "Cancelled";
                appt.AppDateUpdated = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Appointment APP-{BookingId:D2} cancelled.";
            }

            return RedirectToAction(nameof(Appointments));
        }

        [HttpGet]
        public async Task<IActionResult> Patients()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");
            PopulateStaffBag();

            var patients = await _context.Patient.AsNoTracking()
                .OrderBy(p => p.pt_id)
                .ToListAsync();

            return View("~/Views/Account/Receptionist/ReceptionistPatients.cshtml", patients);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterWalkInPatient(ReceptionistPatientInputVm input)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var birthdayUtc = DateTime.SpecifyKind(input.Birthday.Date, DateTimeKind.Utc);
            var patient = new Patient
            {
                pt_fname = input.FirstName?.Trim() ?? "",
                pt_lname = input.LastName?.Trim() ?? "",
                pt_birthday = birthdayUtc,
                pt_gender = input.Gender?.Trim() ?? "",
                pt_contact_number = input.ContactNumber?.Trim() ?? "",
                pt_email = input.Email?.Trim() ?? "",
                pt_address = input.Address?.Trim() ?? ""
            };

            _context.Patient.Add(patient);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Registered {patient.pt_fname} {patient.pt_lname}.";
            return RedirectToAction(nameof(Patients));
        }

        [HttpGet]
        public async Task<IActionResult> Doctors()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");
            PopulateStaffBag();

            var doctors = await (
                from d in _context.Doctor.AsNoTracking()
                join s in _context.ClinicStaff.AsNoTracking() on d.StaffId equals s.StaffId
                orderby d.DocId
                select new ReceptionistDoctorRowVm
                {
                    DocId = d.DocId,
                    DoctorName = $"Dr. {s.StaffFname} {s.StaffLname}".Trim(),
                    DocSpec = d.DocSpec ?? "",
                    Contact = s.StaffContactNumber ?? "",
                    IsActive = d.DocIsActive
                }
            ).ToListAsync();

            return View("~/Views/Account/Receptionist/ReceptionistDoctor.cshtml", doctors);
        }

        [HttpGet]
        public async Task<IActionResult> Consultations()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");
            PopulateStaffBag();

            var records = await (
                from c in _context.ConsultationRecord.AsNoTracking()
                join p in _context.Patient.AsNoTracking() on c.PtId equals p.pt_id
                join d in _context.Doctor.AsNoTracking() on c.DocId equals d.DocId
                join ds in _context.ClinicStaff.AsNoTracking() on d.StaffId equals ds.StaffId
                orderby c.ConsId descending
                select new ReceptionistConsultationRowVm
                {
                    ConsId = c.ConsId,
                    PatientName = $"{p.pt_fname} {p.pt_lname}".Trim(),
                    DoctorName = $"Dr. {ds.StaffFname} {ds.StaffLname}".Trim(),
                    ConsDate = c.ConsDate,
                    Summary = c.ConsIsConfidential ? "Confidential Medical Note" : (c.ConsDiagnosis ?? "Consultation"),
                    TreatmentCost = c.ConsTreatmentCosts,
                    IsConfidential = c.ConsIsConfidential
                }
            ).ToListAsync();

            return View("~/Views/Account/Receptionist/ReceptionistConsultation.cshtml", records);
        }
    }

    public class ReceptionistNurseOptionVm { public int StaffId { get; set; } public string Label { get; set; } = ""; }
    public class ReceptionistDoctorOptionVm { public int DocId { get; set; } public string Label { get; set; } = ""; }

    public class ReceptionistShiftVm
    {
        public string DayOfWeek { get; set; } = "";
        public string StartTime { get; set; } = "";
        public string EndTime { get; set; } = "";
        public bool IsAvailable { get; set; }
    }

    public class ReceptionistDoctorRowVm
    {
        public int DocId { get; set; }
        public string DoctorName { get; set; } = "";
        public string DocSpec { get; set; } = "";
        public string Contact { get; set; } = "";
        public bool IsActive { get; set; }
        public List<ReceptionistShiftVm> Shifts { get; set; } = new();
    }

    public class ReceptionistAppointmentRowVm
    {
        public int AppId { get; set; }
        public int PtId { get; set; }
        public string PatientName { get; set; } = "";
        public int DocId { get; set; }
        public string DoctorName { get; set; } = "";
        public int StaffId { get; set; }
        public string NurseName { get; set; } = "";
        public DateTime AppDate { get; set; }
        public TimeSpan AppTime { get; set; }
        public string AppReason { get; set; } = "";
        public string AppStatus { get; set; } = "Pending";
    }

    public class ReceptionistAppointmentsPageVm
    {
        public string SelectedStatus { get; set; } = "ALL";
        public int TotalCount { get; set; }
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int CompletedCount { get; set; }
        public List<ReceptionistAppointmentRowVm> Appointments { get; set; } = new();
        public List<Patient> Patients { get; set; } = new();
        public List<ReceptionistDoctorOptionVm> Doctors { get; set; } = new();
        public List<ReceptionistNurseOptionVm> Nurses { get; set; } = new();
    }

    public class ReceptionistDashboardVm
    {
        public int IncomingCount { get; set; }
        public int CheckedInTodayCount { get; set; }
        public int AvailableDoctorsCount { get; set; }
        public List<ReceptionistAppointmentRowVm> Queue { get; set; } = new();
        public List<ReceptionistDoctorRowVm> Doctors { get; set; } = new();
        public List<ReceptionistNurseOptionVm> Nurses { get; set; } = new();
    }

    public class ReceptionistAppointmentInputVm
    {
        public int BookingId { get; set; }
        public int PtId { get; set; }
        public int DocId { get; set; }
        public int StaffId { get; set; }
        public DateTime AppointmentDate { get; set; } = DateTime.Today;
        public string AppointmentTime { get; set; } = "09:00";
        public string Reason { get; set; } = "";
        public string Status { get; set; } = "Approved";
        public string? ReturnTo { get; set; }
    }

    public class ReceptionistPatientInputVm
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateTime Birthday { get; set; } = new DateTime(1996, 6, 15);
        public string Gender { get; set; } = "Female";
        public string ContactNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
    }

    public class ReceptionistConsultationRowVm
    {
        public int ConsId { get; set; }
        public string PatientName { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public DateTime ConsDate { get; set; }
        public string Summary { get; set; } = "";
        public decimal TreatmentCost { get; set; }
        public bool IsConfidential { get; set; }
    }
}