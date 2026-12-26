using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

namespace NurseAppointment.Tests
{
    public class AdminStaffControllerTests
    {
        private DatabaseContext _db = null!;
        private AdminStaffController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new AdminStaffController(_db).WithSession(role: "Admin");
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
            _db.Dispose();
        }

        [Test]
        public async Task Index_NotLoggedIn_RedirectsToLogin()
        {
            _controller.WithSession();

            var result = await _controller.Index() as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Login"));
            Assert.That(result.ControllerName, Is.EqualTo("Account"));
        }

        private static AdminStaffSaveVm NewInput(string role) => new()
        {
            StaffFname = "Rosa",
            StaffLname = "Garcia",
            StaffRole = role,
            Username = "rosa",
            PasswordHash = "test-password",
            IsActive = true
        };

        [Test]
        public async Task Create_Receptionist_SavesStaffAndLoginAccount()
        {
            await _controller.Create(NewInput("Receptionist"));

            var staff = _db.ClinicStaff.Single();
            var account = _db.Accounts.Single();
            Assert.That(staff.StaffRole, Is.EqualTo("Receptionist"));
            Assert.That(account.StaffId, Is.EqualTo(staff.StaffId));
            Assert.That(account.Username, Is.EqualTo("rosa"));
            Assert.That(_db.Doctor.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task Create_Doctor_AlsoSavesDoctorRecord()
        {
            await _controller.Create(NewInput("Doctor"));

            Assert.That(_db.Doctor.Single().StaffId, Is.EqualTo(_db.ClinicStaff.Single().StaffId));
            Assert.That(_db.Doctor.Single().DocSpec, Is.EqualTo("General Medicine"));
        }

        [Test]
        public async Task Create_NoUsername_DoesNotCreateLoginAccount()
        {
            var input = NewInput("Nurse");
            input.Username = "";

            await _controller.Create(input);

            Assert.That(_db.ClinicStaff.Count(), Is.EqualTo(1));
            Assert.That(_db.Accounts.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task Edit_UpdatesStaffAndAccount()
        {
            await _controller.Create(NewInput("Receptionist"));
            var changes = NewInput("Receptionist");
            changes.StaffId = _db.ClinicStaff.Single().StaffId;
            changes.StaffLname = "Lopez";
            changes.IsActive = false;

            await _controller.Edit(changes);

            Assert.That(_db.ClinicStaff.Single().StaffLname, Is.EqualTo("Lopez"));
            Assert.That(_db.Accounts.Single().IsActive, Is.False);
        }

        [Test]
        public async Task Delete_RemovesStaffAndAccount()
        {
            await _controller.Create(NewInput("Receptionist"));

            await _controller.Delete(_db.ClinicStaff.Single().StaffId);

            Assert.That(_db.ClinicStaff.Count(), Is.EqualTo(0));
            Assert.That(_db.Accounts.Count(), Is.EqualTo(0));
        }
    }
}
