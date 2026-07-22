using Microsoft.EntityFrameworkCore;
using WebAPIProject.Model;

namespace WebAPIProject.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }

        public DbSet<User> AccountUsers {  get; set; }

        public DbSet<Employee> Employees { get; set; }
    }
}
