using Microsoft.EntityFrameworkCore;
using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Equipment> Equipment { get; set; } = default!;
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
