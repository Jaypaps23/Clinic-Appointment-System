using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Controllers;

namespace NurseAppointment.Tests
{
    public class HomeControllerTests
    {
        private HomeController _controller = null!;

        [SetUp]
        public void Setup()
        {
            // NullLogger avoids needing a real logging framework during unit tests
            _controller = new HomeController(NullLogger<HomeController>.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
        }

        [Test]
        public void Index_ReturnsViewResult()
        {
            var result = _controller.Index();

            Assert.That(result, Is.InstanceOf<ViewResult>());
        }

        [Test]
        public void Privacy_ReturnsViewResult()
        {
            var result = _controller.Privacy();

            Assert.That(result, Is.InstanceOf<ViewResult>());
        }
    }
}
