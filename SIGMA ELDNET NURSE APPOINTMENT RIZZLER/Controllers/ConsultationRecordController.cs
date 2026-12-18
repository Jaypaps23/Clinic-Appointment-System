using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class ConsultationRecordController : Controller
    {
        private readonly DatabaseContext _context;

        public ConsultationRecordController(DatabaseContext context)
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

            var appointments = await (
                from a in _context.Appointment.AsNoTracking()
                join p in _context.Patient.AsNoTracking()
                    on a.PtId equals p.pt_id
                join d in _context.Doctor.AsNoTracking()
                    on a.DocId equals d.DocId
                join ds in _context.ClinicStaff.AsNoTracking()
                    on d.StaffId equals ds.StaffId
                orderby a.AppId descending
                select new ConsultationAppointmentOptionVm
                {
                    AppId = a.AppId,
                    PtId = a.PtId,
                    DocId = a.DocId,
                    Label = $"APP-{a.AppId:D2} • {p.pt_fname} {p.pt_lname} (Dr. {ds.StaffFname} {ds.StaffLname})"
                }
            ).ToListAsync();

            var records = await (
                from c in _context.ConsultationRecord.AsNoTracking()
                join p in _context.Patient.AsNoTracking()
                    on c.PtId equals p.pt_id
                join d in _context.Doctor.AsNoTracking()
                    on c.DocId equals d.DocId
                join ds in _context.ClinicStaff.AsNoTracking()
                    on d.StaffId equals ds.StaffId
                orderby c.ConsId descending
                select new ConsultationRowVm
                {
                    ConsId = c.ConsId,
                    AppId = c.AppId,
                    PtId = c.PtId,
                    DocId = c.DocId,
                    PatientName = $"{p.pt_fname} {p.pt_lname}",
                    DoctorName = $"Dr. {ds.StaffFname} {ds.StaffLname}",
                    ConsDate = c.ConsDate,
                    ConsSymptoms = c.ConsSymptoms,
                    ConsDiagnosis = c.ConsDiagnosis,
                    ConsTreatmentCosts = c.ConsTreatmentCosts,
                    ConsPrescription = c.ConsPrescription,
                    ConsIsConfidential = c.ConsIsConfidential
                }
            ).ToListAsync();

            var today = DateTime.UtcNow.Date;

            var vm = new ConsultationPageVm
            {
                Records = records,
                Appointments = appointments,
                TotalRecords = records.Count,
                ConfidentialCount = records.Count(r => r.ConsIsConfidential),
                CompletedTodayCount = records.Count(r => r.ConsDate.Date == today)
            };

            return View("~/Views/Account/AdminMas/AdminConsultationRecords.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConsultationSaveVm input)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var appt = await _context.Appointment
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AppId == input.AppId);

            if (appt == null)
                return RedirectToAction(nameof(Index));

            var consDateUtc = input.ConsDate.HasValue
                ? DateTime.SpecifyKind(input.ConsDate.Value.Date, DateTimeKind.Utc)
                : DateTime.SpecifyKind(appt.AppDate.Date, DateTimeKind.Utc);

            var cost = input.ConsTreatmentCosts < 0 ? 0m : input.ConsTreatmentCosts;

            var entity = new ConsultationRecord
            {
                AppId = appt.AppId,
                PtId = appt.PtId,
                DocId = appt.DocId,
                ConsDate = consDateUtc,
                ConsSymptoms = string.IsNullOrWhiteSpace(input.ConsSymptoms) ? "Clinical Assessment" : input.ConsSymptoms.Trim(),
                ConsDiagnosis = input.ConsDiagnosis?.Trim() ?? "",
                ConsTreatmentCosts = cost,
                ConsPrescription = input.ConsPrescription?.Trim() ?? "",
                ConsIsConfidential = input.ConsIsConfidential
            };

            _context.ConsultationRecord.Add(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "New consultation record created successfully!";
            var returnTo = HttpContext.Session.GetString("Role") == "Doctor"
    ? nameof(DoctorRecords)
    : nameof(Index);

            return RedirectToAction(returnTo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ConsultationSaveVm input)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var existing = await _context.ConsultationRecord.FirstOrDefaultAsync(c => c.ConsId == input.ConsId);
            if (existing == null)
                return RedirectToAction(nameof(Index));

            var appt = await _context.Appointment
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AppId == input.AppId);

            if (appt != null)
            {
                existing.AppId = appt.AppId;
                existing.PtId = appt.PtId;
                existing.DocId = appt.DocId;
            }

            if (input.ConsDate.HasValue)
            {
                existing.ConsDate = DateTime.SpecifyKind(input.ConsDate.Value.Date, DateTimeKind.Utc);
            }

            existing.ConsSymptoms = string.IsNullOrWhiteSpace(input.ConsSymptoms) ? existing.ConsSymptoms : input.ConsSymptoms.Trim();
            existing.ConsDiagnosis = input.ConsDiagnosis?.Trim() ?? "";
            existing.ConsTreatmentCosts = input.ConsTreatmentCosts < 0 ? 0m : input.ConsTreatmentCosts;
            existing.ConsPrescription = input.ConsPrescription?.Trim() ?? "";
            existing.ConsIsConfidential = input.ConsIsConfidential;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Consultation record updated successfully!";
            var returnTo = HttpContext.Session.GetString("Role") == "Doctor"
    ? nameof(DoctorRecords)
    : nameof(Index);

            return RedirectToAction(returnTo);
        }
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> DoctorRecords()
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            var docId = HttpContext.Session.GetInt32("DocId");
            if (!docId.HasValue)
            {
                var staffId = HttpContext.Session.GetInt32("StaffId");
                if (staffId.HasValue)
                {
                    var doc = await _context.Doctor.AsNoTracking()
                        .FirstOrDefaultAsync(d => d.StaffId == staffId.Value);
                    if (doc != null)
                    {
                        docId = doc.DocId;
                        HttpContext.Session.SetInt32("DocId", doc.DocId);
                        HttpContext.Session.SetString("DocSpec", doc.DocSpec ?? "");
                    }
                }
            }

            if (!docId.HasValue)
                return View("~/Views/Account/DoctorDomain/DoctorConsultationRecord.cshtml", new ConsultationPageVm());

            var appointments = await (
                from a in _context.Appointment.AsNoTracking()
                join p in _context.Patient.AsNoTracking() on a.PtId equals p.pt_id
                where a.DocId == docId.Value
                orderby a.AppId descending
                select new ConsultationAppointmentOptionVm
                {
                    AppId = a.AppId,
                    PtId = a.PtId,
                    DocId = a.DocId,
                    Label = $"APP-{a.AppId:D2} • {p.pt_fname} {p.pt_lname} ({a.AppDate:yyyy-MM-dd})"
                }
            ).ToListAsync();

            var records = await (
                from c in _context.ConsultationRecord.AsNoTracking()
                join p in _context.Patient.AsNoTracking() on c.PtId equals p.pt_id
                join d in _context.Doctor.AsNoTracking() on c.DocId equals d.DocId
                join ds in _context.ClinicStaff.AsNoTracking() on d.StaffId equals ds.StaffId
                where c.DocId == docId.Value
                orderby c.ConsId descending
                select new ConsultationRowVm
                {
                    ConsId = c.ConsId,
                    AppId = c.AppId,
                    PtId = c.PtId,
                    DocId = c.DocId,
                    PatientName = $"{p.pt_fname} {p.pt_lname}".Trim(),
                    DoctorName = $"Dr. {ds.StaffFname} {ds.StaffLname}".Trim(),
                    ConsDate = c.ConsDate,
                    ConsSymptoms = c.ConsSymptoms,
                    ConsDiagnosis = c.ConsDiagnosis,
                    ConsTreatmentCosts = c.ConsTreatmentCosts,
                    ConsPrescription = c.ConsPrescription,
                    ConsIsConfidential = c.ConsIsConfidential
                }
            ).ToListAsync();

            var today = DateTime.UtcNow.Date;
            var vm = new ConsultationPageVm
            {
                Records = records,
                Appointments = appointments,
                TotalRecords = records.Count,
                ConfidentialCount = records.Count(r => r.ConsIsConfidential),
                CompletedTodayCount = records.Count(r => r.ConsDate.Date == today)
            };

            return View("~/Views/Account/DoctorDomain/DoctorConsultationRecord.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Role")))
                return RedirectToAction("Login", "Account");

            var existing = await _context.ConsultationRecord.FirstOrDefaultAsync(c => c.ConsId == id);
            if (existing != null)
            {
                _context.ConsultationRecord.Remove(existing);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Consultation record deleted.";
            }

            var returnTo = HttpContext.Session.GetString("Role") == "Doctor"
                ? nameof(DoctorRecords)
                : nameof(Index);

            return RedirectToAction(returnTo);
        }
    }

    public class ConsultationPageVm
    {
        public List<ConsultationRowVm> Records { get; set; } = new();
        public List<ConsultationAppointmentOptionVm> Appointments { get; set; } = new();
        public int TotalRecords { get; set; }
        public int ConfidentialCount { get; set; }
        public int CompletedTodayCount { get; set; }
    }

    public class ConsultationRowVm
    {
        public int ConsId { get; set; }
        public int AppId { get; set; }
        public int PtId { get; set; }
        public int DocId { get; set; }
        public string PatientName { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public DateTime ConsDate { get; set; }
        public string ConsSymptoms { get; set; } = "";
        public string ConsDiagnosis { get; set; } = "";
        public decimal ConsTreatmentCosts { get; set; }
        public string ConsPrescription { get; set; } = "";
        public bool ConsIsConfidential { get; set; }
    }

    public class ConsultationSaveVm
    {
        public int ConsId { get; set; }
        public int AppId { get; set; }
        public DateTime? ConsDate { get; set; }
        public string ConsSymptoms { get; set; } = "Clinical Assessment";
        public string ConsDiagnosis { get; set; } = "";
        public decimal ConsTreatmentCosts { get; set; }
        public string ConsPrescription { get; set; } = "";
        public bool ConsIsConfidential { get; set; }
    }

    public class ConsultationAppointmentOptionVm
    {
        public int AppId { get; set; }
        public int PtId { get; set; }
        public int DocId { get; set; }
        public string Label { get; set; } = "";
    }
}