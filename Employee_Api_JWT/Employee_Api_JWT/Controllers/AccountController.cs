using Employee_Api_JWT.Models.ViewModel;
using Employee_Api_JWT.ServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Api_JWT.Controllers
{
  [Route("api/User")]
  [ApiController]
  public class AccountController : Controller
  {
    private readonly IUserService _userService;
    public AccountController(IUserService userService)
    {
        _userService = userService; 
    }
    [HttpPost("Authenticate")]
    public async Task<IActionResult> Authenticate([FromBody] LoginVM loginVM )
    {
      var user =await _userService.Authenticate(loginVM);
      if (user == null) return BadRequest("Wrong User /Password");
      return Ok(user);
    }
  }
}
