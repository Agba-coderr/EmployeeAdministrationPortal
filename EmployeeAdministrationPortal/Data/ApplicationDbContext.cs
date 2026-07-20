using EmployeeAdministrationPortal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAdministrationPortal.Data
{
    public class ApplicationDbContext : DbContext //This is my application's gateway into the database. by inheriting DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Employee> Employees { get; set; } //this creates a table
    }
}
