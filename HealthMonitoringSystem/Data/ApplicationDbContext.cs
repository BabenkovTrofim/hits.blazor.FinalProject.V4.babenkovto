using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HealthMonitoringSystem.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<WeightRecord> WeightRecords { get; set; }
        public DbSet<BloodPressureRecord> BloodPressureRecords { get; set; }
        public DbSet<SleepRecord> SleepRecords { get; set; }
    }
}
