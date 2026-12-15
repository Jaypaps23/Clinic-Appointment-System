using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class AccountController : Controller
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
        public IActionResult Login(LoginViewModel model)
        {
            if (model.Username == "user1")
            {
                return View("AdminMas/Admin");
            }
            else if (model.Username == "user2")
            {
                return View("DoctorDomain/DoctorSchedule");
            }
            else if (model.Username == "user3")
            {
                return View("StaffDomainExpansion/StaffAppointment");
            }
            else if (model.Username == "user4")
            {
                return View("Patient/PatientDashboard");
            }

            else
            {
                return View(model);
            }
        }
        [HttpGet]
        public IActionResult Logout()
        { 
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
            return View("DoctorDomain/DoctorAppointment");
        }
        [HttpGet]
        public IActionResult drConsultationRecords()
        {
            return View("DoctorDomain/DoctorConsultationRecord");
        }
        


        //staff nav bar
        [HttpGet]
        public IActionResult stfSchedule()
        {
            return View("StaffDomainExpansion/StaffSchedule");
        }
        [HttpGet]
        public IActionResult stfAppointment()
        {
            return View("StaffDomainExpansion/StaffAppointment");
        }
        [HttpGet]
        public IActionResult stfConsultationRecord()
        {
            return View("StaffDomainExpansion/StaffConsultationRecords");
        }
       
        [HttpGet]
        public IActionResult stfPatient()
        {
            return View("StaffDomainExpansion/StaffPatient");
        }
        [HttpGet]
        public IActionResult stfDoctor()
        {
            return View("StaffDomainExpansion/StaffDoctor");
        }


        //patient nav bar
        [HttpGet]
        public IActionResult PatientDashboard()
        {
            return View("Patient/PatientDashboard");
        }
        [HttpGet]
        public IActionResult PatientDoctor()
        {
            return View("Patient/PatientDoctor");
        }
        [HttpGet]
        public IActionResult PatientAppointment()
        {
            return View("Patient/PatientAppointment");
        }
        [HttpGet]
        public IActionResult PatientRecords()
        {
            return View("Patient/PatientRecords");
        }
        [HttpGet]
        public IActionResult PatientConsulatation()
        {
            return View("Patient/PatientConsulatation");
        }

    }
}
