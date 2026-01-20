using Microsoft.EntityFrameworkCore;
using AttendanceManagementSystem.Models.Entities;

namespace AttendanceManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ===================== TABLES =====================

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<LeaveApplication> LeaveApplications { get; set; }

        // ===================== CONFIG =====================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Roles
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { UserRoleId = 1, RoleName = "Admin" },
                new UserRole { UserRoleId = 2, RoleName = "User" }
            );

            // Prevent duplicate attendance for same user on same day
            modelBuilder.Entity<Attendance>()
                .HasIndex(a => new { a.ApplicationUserId, a.AttendanceDate })
                .IsUnique();

            // Relationships (optional but professional)
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.ApplicationUserId);

            modelBuilder.Entity<LeaveApplication>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.ApplicationUserId);
        }
    }
}
