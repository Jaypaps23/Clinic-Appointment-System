using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

namespace NurseAppointment.Tests
{
    // Creates an empty, temporary database in memory for each test.
    // The tests never connect to the real PostgreSQL (Neon) database.
    public static class TestDatabase
    {
        public static DatabaseContext Create()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                // The in-memory database has no transactions, so ignore that warning.
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            return new DatabaseContext(options);
        }
    }
}
