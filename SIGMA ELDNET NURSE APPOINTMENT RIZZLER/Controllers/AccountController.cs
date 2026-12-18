using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;
using Microsoft.EntityFrameworkCore;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class AccountController(DatabaseContext db) : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        // [HttpGet]
        // public IActionResult SignUp() {
        //     return View("SignUp");
        // }
        //larping different users kai cenat
        [HttpPost]
        public async Task<IActionResult> Login(Accounts model)
        {
            // Find the account using the submitted username.
            var account = await db.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Username == model.Username && a.PasswordHash == model.PasswordHash);

            // Check if the account exists first.
            if (account == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View("Login");
            }

            // staff check rizz
            var staff = await db.ClinicStaff
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StaffId == account.StaffId);

            HttpContext.Session.SetInt32("AccountId", account.AccountId);
            HttpContext.Session.SetInt32("StaffId", account.StaffId);
            HttpContext.Session.SetString("Username", account.Username);
            HttpContext.Session.SetString("Role", account.Role);
            HttpContext.Session.SetString("FullName", staff != null ? $"{staff.StaffFname} {staff.StaffLname}" : account.Username);
            if (account.Role == "Admin")
            {

                return RedirectToAction("Index", "Admin");
            }
            else if (account.Role == "Doctor")

            {
                var doctor = await db.Doctor.AsNoTracking().FirstOrDefaultAsync(d => d.StaffId == account.StaffId && d.DocIsActive);

                if (doctor != null)
                {
                    HttpContext.Session.SetInt32("DocId", doctor.DocId);
                    HttpContext.Session.SetString("DocSpec", doctor.DocSpec);
                }
                return RedirectToAction("MySchedule", "Doctor");
            }
            else if (account.Role == "Receptionist")
            {
                return View("Receptionist/ReceptionistAppointment");
            }
            else if (account.Role == "Nurse")
            {
                return View("~/Views/Account/StaffDomainExpansion/_StaffLayout.cshtml");
            }

            else
            {
                return View(model);
            }
        }
        [HttpGet]
        public IActionResult Logout()
        {
            // Clear all session information.
            HttpContext.Session.Clear();

            // Return to the login page.
            return RedirectToAction("Login");
        }

        public IActionResult Admin()
        {
            return View();
        }
        public IActionResult User2Page()
        {
            return View();
        }
        public IActionResult User3Page()
        {
            return View();
        }






        //admin nav bar
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View("AdminMas/Admin");
        }
        [HttpGet]
        public IActionResult Appointment()
        {
            return View("AdminMas/AdminAppointment");
        }
        [HttpGet]
        public IActionResult Staff()
        {
            return View("AdminMas/AdminStaff");
        }
        [HttpGet]
        public IActionResult Patients()
        {

            return View("AdminMas/AdminPatients");
        }
        [HttpGet]
        public IActionResult Doctors()
        {
            return View("AdminMas/AdminDoctors");
        }
        [HttpGet]
        public IActionResult ConsultationRecords()
        {
            return View("AdminMas/AdminConsultationRecords");
        }
        [HttpGet]
        public IActionResult Settings()
        {
            return View("AdminMas/AdminSettings");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAppointment(string pt_id, string doc_id, string staff_id, string app_status, DateTime app_date, string app_time)
        {
            // TODO: Save appointment record to PostgreSQL database
            TempData["SuccessMessage"] = $"Appointment created for {pt_id} on {app_date:yyyy-MM-dd} at {app_time}.";
            return RedirectToAction("Appointment");
        }


        //Doctor nav bar
        [HttpGet]
        public IActionResult drSchedule()
        {
            return View("DoctorDomain/DoctorSchedule");
        }
        [HttpGet]
        public IActionResult drAppointment()
        {
            return RedirectToAction("MyAppointments", "Doctor");
        }
        [HttpGet]
        public IActionResult drConsultationRecords()
        {
            return RedirectToAction("DoctorRecords", "ConsultationRecord");
        }



        //staff nav bar
        [HttpGet]
        public IActionResult ReceptionistDashboard()
        {
            return View("Receptionist/ReceptionistDashboard");
        }

        [HttpGet]
        public IActionResult ReceptionistAppointment()
        {
            return View("Receptionist/ReceptionistAppointment");
        }

        [HttpGet]
        public IActionResult ReceptionistConsultation()
        {
            return View("Receptionist/ReceptionistConsultation");
        }

        [HttpGet]
        public IActionResult ReceptionistPatients()
        {
            return View("Receptionist/ReceptionistPatients");
        }

        [HttpGet]
        public IActionResult ReceptionistDoctor()
        {
            return View("Receptionist/ReceptionistDoctor");
        }



        //patient nav bar
        [HttpGet]
        public IActionResult PatientDashboard()
        {
            return View("Patient/PatientDashboard");
        }

        [HttpGet]
        public IActionResult PatientBookAppointment()
        {
            return View("Patient/PatientBookAppointment");
        }

        [HttpGet]
        public IActionResult PatientAppointment()
        {
            return View("Patient/PatientAppointment");
        }

        [HttpGet]
        public IActionResult PatientConsultation()
        {
            return View("Patient/PatientConsultation");
        }


    }
}
