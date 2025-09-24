using EmployeeManagement.models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>()
                .HasMany(d => d.Employees)
                .WithOne(d => d.Department)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Employee>()
                      .HasOne(e => e.Manager)
                      .WithMany(m => m.Subordinates)
                      .HasForeignKey(e => e.ManagerId)
                      .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Department>().HasData(
             new Department { Id = 1, Name = "HR" },
             new Department { Id = 2, Name = "IT" },
             new Department { Id = 3, Name = "Finance" }
         );

            modelBuilder.Entity<Employee>().HasData(
     new Employee { Id = 1, name = "Aflah KM", email = "aflah@example.com", DateOfJoining = DateTime.Parse("2022-01-15"), DepartmentId = 2 },
     new Employee { Id = 2, name = "Rinshad", email = "rinshad@example.com", DateOfJoining = DateTime.Parse("2023-03-10"), DepartmentId = 1 }
 );


        }
    }
}
