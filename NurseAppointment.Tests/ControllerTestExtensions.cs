using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace NurseAppointment.Tests
{
    // Gives a controller the Session and TempData it would normally get from the web server.
    public static class ControllerTestExtensions
    {
        public static T WithSession<T>(this T controller, string? role = null) where T : Controller
        {
            var httpContext = new DefaultHttpContext { Session = new FakeSession() };

            if (role != null)
            {
                httpContext.Session.SetString("Role", role);
            }

            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
            return controller;
        }

        private class FakeSession : ISession
        {
            private readonly Dictionary<string, byte[]> _values = new();

            public bool IsAvailable => true;
            public string Id => "test-session";
            public IEnumerable<string> Keys => _values.Keys;

            public void Clear() => _values.Clear();
            public void Remove(string key) => _values.Remove(key);
            public void Set(string key, byte[] value) => _values[key] = value;
            public bool TryGetValue(string key, out byte[] value) => _values.TryGetValue(key, out value!);

            public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
            public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        }

        private class FakeTempDataProvider : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
            public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
        }
    }
}
