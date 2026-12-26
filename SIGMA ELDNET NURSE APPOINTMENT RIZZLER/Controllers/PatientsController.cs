using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;
using System.Data;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class PatientsController : Controller
    {
        private readonly DatabaseContext _context;

        public PatientsController(DatabaseContext context)
        {
            _context = context;
        }
        //Temporary patient records


        private static int nextId = 4;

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

            var today = DateOnly.FromDateTime(DateTime.Today); // or DateTime.Today if pt_birthday is DateTime

            // Live active visits from Appointment (adjust status strings to match your DB)
            var activeVisits = await _context.Appointment
                .AsNoTracking()
                .CountAsync(a => a.AppStatus != "Cancelled" && a.AppStatus != "Completed");

            ViewBag.TotalPatients = patients.Count;
            ViewBag.NewThisMonth = 0; // Needs a created_at column on Patient to compute accurately
            ViewBag.ActiveVisits = activeVisits;

            return View("~/Views/Account/AdminMas/AdminPatients.cshtml", patients);
        }
        //display patient


        //add patient
        [HttpPost]
        public async Task<IActionResult> CreateAsync(Patient patient)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }
            var birthday = patient.pt_birthday.Kind == DateTimeKind.Utc
    ? patient.pt_birthday
    : DateTime.SpecifyKind(patient.pt_birthday, DateTimeKind.Utc);
            var newpatient = new Patient
            {
                pt_fname = patient.pt_fname.Trim(),
                pt_lname = patient.pt_lname.Trim(),
                pt_birthday = birthday,
                pt_gender = patient.pt_gender?.Trim() ?? "",
                pt_contact_number = patient.pt_contact_number?.Trim() ?? "",
                pt_email = patient.pt_email?.Trim() ?? "",
                pt_address = patient.pt_address?.Trim() ?? ""
            };
            _context.Patient.Add(newpatient);
            await _context.SaveChangesAsync();


            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Patient updatedPatient)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
            {
                return RedirectToAction("Login", "Account");
            }

            var existing = await _context.Patient.FirstOrDefaultAsync(p => p.pt_id == updatedPatient.pt_id);
            if (existing == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var birthday = updatedPatient.pt_birthday.Kind == DateTimeKind.Utc
                ? updatedPatient.pt_birthday
                : DateTime.SpecifyKind(updatedPatient.pt_birthday, DateTimeKind.Utc);

            existing.pt_fname = updatedPatient.pt_fname?.Trim() ?? "";
            existing.pt_lname = updatedPatient.pt_lname?.Trim() ?? "";
            existing.pt_birthday = birthday;
            existing.pt_gender = updatedPatient.pt_gender?.Trim() ?? "";
            existing.pt_contact_number = updatedPatient.pt_contact_number?.Trim() ?? "";
            existing.pt_email = updatedPatient.pt_email?.Trim() ?? "";
            existing.pt_address = updatedPatient.pt_address?.Trim() ?? "";

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, bool force = false)
        {
            var role = HttpContext.Session.GetString("Role");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            var existing = await _context.Patient.FirstOrDefaultAsync(p => p.pt_id == id);
            if (existing == null)
                return RedirectToAction(nameof(Index));

            var appointmentIds = await _context.Appointment
                .Where(a => a.PtId == id)
                .Select(a => a.AppId)
                .ToListAsync();

            var consultCount = await _context.ConsultationRecord
                .CountAsync(c => appointmentIds.Contains(c.AppId) || c.PtId == id);

            if (!force && (appointmentIds.Count > 0 || consultCount > 0))
            {
                TempData["Error"] = $"Blocked: Patient #{id} has {appointmentIds.Count} appointment(s) and {consultCount} consultation record(s).";
                return RedirectToAction(nameof(Index));
            }

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var consultations = await _context.ConsultationRecord
                    .Where(c => appointmentIds.Contains(c.AppId) || c.PtId == id)
                    .ToListAsync();
                if (consultations.Count > 0)
                {
                    _context.ConsultationRecord.RemoveRange(consultations);
                    await _context.SaveChangesAsync();
                }

                var appointments = await _context.Appointment
                    .Where(a => a.PtId == id)
                    .ToListAsync();
                if (appointments.Count > 0)
                {
                    _context.Appointment.RemoveRange(appointments);
                    await _context.SaveChangesAsync();
                }

                _context.Patient.Remove(existing);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();
                TempData["Success"] = "Patient and linked records deleted.";
            }
            catch (DbUpdateException)
            {
                await tx.RollbackAsync();
                TempData["Error"] = "Blocked by another linked record in PostgreSQL (foreign key constraint).";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
    