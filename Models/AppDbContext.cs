using Microsoft.EntityFrameworkCore;


namespace EmployeeApp.Models
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }  // மற்ற tables இங்க add பண்ணலாம்
        public DbSet<EmployeeDepartment> EmployeeDepartments { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<State> States { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ Table mapping (singular names DB-க்கு map ஆகும்)
            modelBuilder.Entity<Employee>().ToTable("Employee");
            modelBuilder.Entity<EmployeeDepartment>().ToTable("EmployeeDepartment");
            modelBuilder.Entity<Country>().ToTable("Country");
            modelBuilder.Entity<State>().ToTable("State");
        }
    }
}

