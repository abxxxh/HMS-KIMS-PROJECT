using Microsoft.EntityFrameworkCore;

namespace HMS_KIMS.Infrastructure.Data
{
    public class HMSKIMSDbContext : DbContext
    {
        public HMSKIMSDbContext(DbContextOptions<HMSKIMSDbContext> options)
            : base(options)
        {
        }

        // DbSets will be added here
        // Example:
        // public DbSet<Patient> Patients { get; set; }
    }
}