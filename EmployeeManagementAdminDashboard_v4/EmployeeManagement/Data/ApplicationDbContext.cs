using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LoginRequest> Logins { get; set; }
        public DbSet<User> Users { get; set; }
        //public DbSet<PageResponse> Responses { get; set; }
    }
} 
