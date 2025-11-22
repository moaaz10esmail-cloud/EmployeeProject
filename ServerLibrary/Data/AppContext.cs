 
using BaseLibrary.Entites;
using Microsoft.EntityFrameworkCore;

namespace ServerLibrary.Data
{

        public class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
        {
        public DbSet<Employee> Employees { get; set; }

        //General Departments /Department /Branch
        public DbSet<GeneralDepartment> GeneralDepartments { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Branch> Branches { get; set; }

          //Country / City /Town 
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Town> Towns { get; set; }

        // Authentication /Role /SystemRole /UserRole /RfreshToken
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<SystemRole> SystemRoles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RefreshTokenInfo> RefreshTokenInfos { get; set; }

        //Other /Vaction /Sanction / Doctor /OverTime
        public DbSet<Vacation> Vacations { get; set; }
        public DbSet<VacationType> VacationTypes { get; set; }
        public DbSet<OverTime> OverTimes { get; set; }
        public DbSet<OverTimeType> OverTimeTypes { get; set; }
        public DbSet<Sanction> Sanctions { get; set; }
        public DbSet<SanctionType> SanctionTypes { get; set; }
        public DbSet<Doctor> Doctors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Add indexes for frequently queried fields
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.CivilId);

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.FileNumber);

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.FullName);

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.BranchId);

            modelBuilder.Entity<Vacation>()
                .HasIndex(v => v.EmployeeId);

            modelBuilder.Entity<Vacation>()
                .HasIndex(v => v.StartDate);

            modelBuilder.Entity<OverTime>()
                .HasIndex(o => o.EmployeeId);

            modelBuilder.Entity<OverTime>()
                .HasIndex(o => o.StartDate);

            modelBuilder.Entity<Sanction>()
                .HasIndex(s => s.EmployeeId);

            modelBuilder.Entity<Sanction>()
                .HasIndex(s => s.Date);

            // Configure relationships
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany()
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Town)
                .WithMany()
                .HasForeignKey(e => e.TownId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
    
}
