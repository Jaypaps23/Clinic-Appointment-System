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
        //larping different users kai cenat
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (model.Username == "user1")
            {
                return RedirectToAction("Admin");
            }
            else if (model.Username == "user2")
            {
                return RedirectToAction("User2Page");
            }
            else if (model.Username == "user3")
            {
                return RedirectToAction("User3Page");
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
            return RedirectToAction("Admin");
        }
        [HttpGet]
        public IActionResult Appointment()
        {
            return RedirectToAction("AdminAppointment");
        }
        [HttpGet]
        public IActionResult Staff()
        {
            return RedirectToAction("AdminStaff");
        }
        [HttpGet]
        public IActionResult Patients()
        {
            return RedirectToAction("AdminPatients");
        }
        [HttpGet]
        public IActionResult Doctors()
        {
            return RedirectToAction("AdminDcotors");
        }
        [HttpGet]
        public IActionResult ConsultationRecords()
        {
            return RedirectToAction("AdminConsultationRecords");
        }
        [HttpGet]
        public IActionResult About()
        {
            return RedirectToAction("AdminAbout");
        }
    }
}
