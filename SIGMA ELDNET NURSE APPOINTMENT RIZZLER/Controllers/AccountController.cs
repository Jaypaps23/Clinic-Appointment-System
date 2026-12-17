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
                return View("Receptionist/ReceptionistAppointment");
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
