using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace NurseAppointment.Tests
{
    public class AccountControllerTests
    {
        private DatabaseContext _db = null!;
        private AccountController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new AccountController(_db).WithSession();
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
            _db.Dispose();
        }

        private void AddAccount(string username, string password, string role)
        {
            var staff = new ClinicStaff { StaffFname = "Test", StaffLname = "User", StaffRole = role };
            _db.ClinicStaff.Add(staff);
            _db.SaveChanges();

            _db.Accounts.Add(new Accounts
            {
                StaffId = staff.StaffId,
                Username = username,
                PasswordHash = password,
                Role = role
            });
            _db.SaveChanges();
        }

        // Each valid role should land on its own page after logging in.
        [TestCase("Admin", "Index", "Admin")]
        [TestCase("Doctor", "MySchedule", "Doctor")]
        [TestCase("Receptionist", "Dashboard", "Receptionist")]
        public async Task Login_ValidAccount_RedirectsToPageForRole(string role, string action, string controller)
        {
            AddAccount("tester", "test-password", role);

            var result = await _controller.Login(new Accounts { Username = "tester", PasswordHash = "test-password" });

            var redirect = result as RedirectToActionResult;
            Assert.That(redirect, Is.Not.Null);
            Assert.That(redirect!.ActionName, Is.EqualTo(action));
            Assert.That(redirect.ControllerName, Is.EqualTo(controller));
        }

        [Test]
        public async Task Login_ValidAccount_SavesUserInSession()
        {
            AddAccount("tester", "test-password", "Admin");

            await _controller.Login(new Accounts { Username = "tester", PasswordHash = "test-password" });

            var session = _controller.HttpContext.Session;
            Assert.That(session.GetString("Username"), Is.EqualTo("tester"));
            Assert.That(session.GetString("Role"), Is.EqualTo("Admin"));
            Assert.That(session.GetString("FullName"), Is.EqualTo("Test User"));
        }

        [TestCase("tester", "wrong-password")]
        [TestCase("nobody", "test-password")]
        [TestCase("", "")]
        public async Task Login_InvalidAccount_ShowsErrorAndDoesNotLogIn(string username, string password)
        {
            AddAccount("tester", "test-password", "Admin");

            var result = await _controller.Login(new Accounts { Username = username, PasswordHash = password });

            Assert.That(result, Is.InstanceOf<ViewResult>());
            Assert.That(_controller.ViewData["Error"], Is.EqualTo("Invalid username or password."));
            Assert.That(_controller.HttpContext.Session.GetString("Role"), Is.Null);
        }

        [Test]
        public void Logout_ClearsSessionAndRedirectsToLogin()
        {
            _controller.WithSession(role: "Admin");

            var result = _controller.Logout() as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Login"));
            Assert.That(_controller.HttpContext.Session.GetString("Role"), Is.Null);
        }
    }
}
