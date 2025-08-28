using Microsoft.EntityFrameworkCore;
using SimpleJobPortal.Models;

namespace SimpleJobPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opts) : base(opts) { }
        public DbSet<User> Users => Set<User>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<Application> Applications => Set<Application>();
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            builder.Entity<Job>().HasOne(j => j.Employer).WithMany().HasForeignKey(j => j.EmployerId);
            builder.Entity<Application>().HasOne(a => a.Job).WithMany().HasForeignKey(a => a.JobId);
            builder.Entity<Application>().HasOne(a => a.JobSeeker).WithMany().HasForeignKey(a => a.JobSeekerId);
            builder.Entity<Job>().Property(j => j.JobType).HasConversion<string>();
            builder.Entity<Application>().Property(a => a.Status).HasConversion<string>();
        }
    }
}
