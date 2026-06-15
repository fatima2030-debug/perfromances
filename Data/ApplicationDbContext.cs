using Empolyee_PerformanceAPI.Models;

namespace EmployeePerformanceAPI.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<PerformanceReview> PerformanceReviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }

    public class IdentityDbContext<T>
    {
        internal void OnModelCreating(ModelBuilder builder)
        {
            throw new NotImplementedException();
        }
    }

    public class DbContextOptions<T>
    {
    }
}