using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly DatabaseContext _context;

        public DoctorsController(DatabaseContext context)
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

            var vm = new AdminDoctorsViewModel
            {
                Doctors = await _context.Doctor
                    .AsNoTracking()
                    .OrderBy(d => d.DocId)
                    .ToListAsync(),

                Schedules = await _context.DoctorSchedule
                    .AsNoTracking()
                    .OrderBy(s => s.SchedId)
                    .ToListAsync()
            };

            return View("~/Views/Account/AdminMas/AdminDoctors.cshtml", vm);
        }
    }
}