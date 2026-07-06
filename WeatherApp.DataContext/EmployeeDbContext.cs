using Microsoft.EntityFrameworkCore;
using WeatherApp.DataContext.Models;
namespace WeatherApp.DataContext;

public class EmployeeDbContext : DbContext
{
    public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
    {
        Database.EnsureCreated();
    }
    public DbSet<Employee_Table> Employees { get; set; }
}
