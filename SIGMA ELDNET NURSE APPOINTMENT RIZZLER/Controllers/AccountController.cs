using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class AccountController : Controller
    {
        private readonly IMongoCollection<LoginViewModel> _accounts;

        public AccountController(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("clinicrizzdb");
            _accounts = database.GetCollection<LoginViewModel>("testaccount");
        }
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
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var user = await _accounts
        .Find(a => a.Username == model.Username && a.Password == model.Password)
        .FirstOrDefaultAsync();
            if (user.Username == "kaicenatadmin")
            {
                return View("AdminMas/Admin");
            }
            else if (user.Username == "rizzler")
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
        public IActionResult About()
        {
            return View("AdminMas/AdminAbout");
        }
    }
}
