using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers
{
    public class AdminController : Controller
    {
        private readonly DatabaseContext _context;

        public AdminController(DatabaseContext context)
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

            var totalPatients = await _context.Patient.AsNoTracking().CountAsync();
            var activeDoctors = await _context.Doctor.AsNoTracking().CountAsync(d => d.DocIsActive);
            var totalRecords = await _context.ConsultationRecord.AsNoTracking().CountAsync();

            var pendingCount = await _context.Appointment.AsNoTracking().CountAsync(a => a.AppStatus == "Pending");
            var approvedCount = await _context.Appointment.AsNoTracking().CountAsync(a => a.AppStatus == "Approved" || a.AppStatus == "Scheduled");
            var completedCount = await _context.Appointment.AsNoTracking().CountAsync(a => a.AppStatus == "Completed");
            var cancelledCount = await _context.Appointment.AsNoTracking().CountAsync(a => a.AppStatus == "Cancelled");

            var recentAppointments = await (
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
                select new AdminDashboardAppointmentRowVm
                {
                    PatientName = $"{p.pt_fname} {p.pt_lname}",
                    NurseName = n != null ? $"{n.StaffFname} {n.StaffLname}" : "—",
                    DoctorName = $"Dr. {ds.StaffFname} {ds.StaffLname}",
                    AppDate = a.AppDate,
                    AppStatus = a.AppStatus
                }
            ).Take(5).ToListAsync();

            var vm = new AdminDashboardVm
            {
                TotalPatients = totalPatients,
                ActiveDoctors = activeDoctors,
                TotalConsultationRecords = totalRecords,
                PendingCount = pendingCount,
                ApprovedCount = approvedCount,
                CompletedCount = completedCount,
                CancelledCount = cancelledCount,
                RecentAppointments = recentAppointments
            };

            return View("~/Views/Account/AdminMas/Admin.cshtml", vm);
        }

        public Task<IActionResult> Dashboard() => Index();
    }

    public class AdminDashboardVm
    {
        public int TotalPatients { get; set; }
        public int ActiveDoctors { get; set; }
        public int TotalConsultationRecords { get; set; }
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }
        public List<AdminDashboardAppointmentRowVm> RecentAppointments { get; set; } = new();
    }

    public class AdminDashboardAppointmentRowVm
    {
        public string PatientName { get; set; } = "";
        public string NurseName { get; set; } = "—";
        public string DoctorName { get; set; } = "";
        public DateTime AppDate { get; set; }
        public string AppStatus { get; set; } = "Pending";
    }
}