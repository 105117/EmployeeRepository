using EFCoreWithAsp.netCore.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreWithAsp.netCore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        //DbSet properties for the Employee and Department entities
        public DbSet<Department> departments { get; set; }
        public object Departments { get; internal set; }
        public DbSet<Employee> Employees { get; set; }
    }
}