using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Models;
using System.Security.Principal;

namespace SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data
{
    public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
    {

        public DbSet<LoginViewModel> Accounts => Set<LoginViewModel>();
       
    }
}
