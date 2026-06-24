using BitCollageTask.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitCollageTask
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<TrainingProgram> TrainingPrograms { get; set; }
        public DbSet<EmployeeTraining> EmployeeTrainings { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<EmployeeAsset> EmployeeAssets { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Document> Documents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure explicit keys for non-standard primary key names
            modelBuilder.Entity<LeaveRequest>().HasKey(r => r.LeaveId);
            modelBuilder.Entity<PerformanceReview>().HasKey(r => r.ReviewId);
            modelBuilder.Entity<TrainingProgram>().HasKey(r => r.TrainingId);

            // Soft delete query filter for Employee
            modelBuilder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);

            // Configure relationships
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.User)
                .WithOne(u => u.Employee)
                .HasForeignKey<User>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "HR" },
                new Role { RoleId = 3, RoleName = "Manager" },
                new Role { RoleId = 4, RoleName = "Employee" }
            );

            // Seed Designations
            modelBuilder.Entity<Designation>().HasData(
                new Designation { DesignationId = 1, DesignationName = "Software Engineer", Description = "Develops software" },
                new Designation { DesignationId = 2, DesignationName = "Senior Software Engineer", Description = "Leads development" },
                new Designation { DesignationId = 3, DesignationName = "HR Specialist", Description = "Manages human resources" },
                new Designation { DesignationId = 4, DesignationName = "Project Manager", Description = "Manages projects" }
            );

            // Seed Leave Types
            modelBuilder.Entity<LeaveType>().HasData(
                new LeaveType { LeaveTypeId = 1, LeaveTypeName = "Casual Leave", DaysAllowed = 12 },
                new LeaveType { LeaveTypeId = 2, LeaveTypeName = "Sick Leave", DaysAllowed = 10 },
                new LeaveType { LeaveTypeId = 3, LeaveTypeName = "Earned Leave", DaysAllowed = 15 }
            );
        }
    }
}
