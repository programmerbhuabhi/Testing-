using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WeatherApp.DataContext;
using WeatherApp.DataContext.Models;

namespace WeatherApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeeMasterController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpPost("AddUser")]
        public IActionResult Adduser([FromBody] Employee_Table emp)
        {
            bool exists = _context.Employees.Any(d => d.email.ToLower() == emp.email.ToLower());
            if (exists)
            {
                return BadRequest("Email id already exist");
            }
            _context.Employees.Add(emp);
            _context.SaveChanges();
            return Ok("User has been Registered Successfully");
        }


    }
}
