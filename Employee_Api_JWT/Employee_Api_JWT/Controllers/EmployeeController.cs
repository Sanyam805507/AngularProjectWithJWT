using Employee_Api_JWT.Identity;
using Employee_Api_JWT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Api_JWT.Controllers
{
  [Route("api/Employee")]
  [ApiController]
  [Authorize]
  public class EmployeeController : Controller
  {
    private readonly ApplicationDbContext _context;
    public EmployeeController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public IActionResult GetEmployee()
    {
      return Ok (_context.Employees.ToList());
    }
    [HttpPost]
    public IActionResult SaveEmployee([FromBody] Employee employee)
    {
      if (employee == null) return NotFound();
      if (!ModelState.IsValid) return BadRequest();
      _context.Employees.Add(employee);
      _context.SaveChanges();
      return Ok();
    }
    [HttpPut]
    public IActionResult UpdateEmployee([FromBody] Employee employee)
    {
      if (employee ==null) return NotFound();
      if(!ModelState.IsValid) return BadRequest();
      _context.Employees.Update(employee);
      _context.SaveChanges();
      return Ok();
    }
    [HttpDelete("{id:int}")]
    public IActionResult DeleteEmployee(int id)
    {
      var EmployeeInDb = _context.Employees.Find(id);
      if (EmployeeInDb == null) return NotFound();
      _context.Employees.Remove(EmployeeInDb);
      _context.SaveChanges();
      return Ok();
    }
  }
}
