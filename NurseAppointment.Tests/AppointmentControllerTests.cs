using Microsoft.AspNetCore.Mvc;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;

namespace NurseAppointment.Tests
{
    public class AppointmentControllerTests
    {
        private DatabaseContext _db = null!;
        private AppointmentController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _db = TestDatabase.Create();
            _controller = new AppointmentController(_db).WithSession(role: "Admin");
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
            _db.Dispose();
        }

        private static AppointmentSaveVm NewInput() => new()
        {
            PtId = 1,
            DocId = 2,
            StaffId = 3,
            AppDate = new DateTime(2027, 1, 15),
            AppTime = "14:30",
            AppReason = "  Check-up  ",
            AppStatus = "Pending"
        };

        [Test]
        public async Task Index_NotLoggedIn_RedirectsToLogin()
        {
            _controller.WithSession();

            var result = await _controller.Index() as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Login"));
            Assert.That(result.ControllerName, Is.EqualTo("Account"));
        }

        [Test]
        public async Task Create_SavesAppointment()
        {
            await _controller.Create(NewInput());

            var saved = _db.Appointment.Single();
            Assert.That(saved.PtId, Is.EqualTo(1));
            Assert.That(saved.DocId, Is.EqualTo(2));
            Assert.That(saved.AppTime, Is.EqualTo(new TimeSpan(14, 30, 0)));
            Assert.That(saved.AppReason, Is.EqualTo("Check-up"));
        }

        [Test]
        public async Task Create_BlankStatus_DefaultsToPending()
        {
            var input = NewInput();
            input.AppStatus = "";

            await _controller.Create(input);

            Assert.That(_db.Appointment.Single().AppStatus, Is.EqualTo("Pending"));
        }

        [Test]
        public async Task Create_InvalidTime_DefaultsToNineAM()
        {
            var input = NewInput();
            input.AppTime = "not a time";

            await _controller.Create(input);

            Assert.That(_db.Appointment.Single().AppTime, Is.EqualTo(new TimeSpan(9, 0, 0)));
        }

        [Test]
        public async Task Create_NotLoggedIn_DoesNotSaveAppointment()
        {
            _controller.WithSession();

            await _controller.Create(NewInput());

            Assert.That(_db.Appointment.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task Edit_UpdatesAppointment()
        {
            await _controller.Create(NewInput());
            var changes = NewInput();
            changes.AppId = _db.Appointment.Single().AppId;
            changes.AppStatus = "Approved";
            changes.AppTime = "10:00";

            await _controller.Edit(changes);

            var saved = _db.Appointment.Single();
            Assert.That(saved.AppStatus, Is.EqualTo("Approved"));
            Assert.That(saved.AppTime, Is.EqualTo(new TimeSpan(10, 0, 0)));
        }

        [Test]
        public async Task Cancel_SetsStatusToCancelled()
        {
            await _controller.Create(NewInput());
            var id = _db.Appointment.Single().AppId;

            await _controller.Cancel(id, null);

            Assert.That(_db.Appointment.Single().AppStatus, Is.EqualTo("Cancelled"));
        }
    }
}
