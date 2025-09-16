using Employee_Api_JWT.Identity;
using Employee_Api_JWT.Models.ViewModel;
using Employee_Api_JWT.ServiceContract;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Employee_Api_JWT.Services
{
  public class UserService : IUserService
  {
    private readonly ApplicationSignInManager _applicationsignInManager;
    private readonly ApplicationUserManager _applicationUserManager;
    private readonly AppSettings _appSettings;  
    public UserService(ApplicationSignInManager applicationSignInManager,
      ApplicationUserManager applicationUserManager,IOptions<AppSettings>appSettings)

    {
        _applicationsignInManager = applicationSignInManager;
        _applicationUserManager = applicationUserManager;
        _appSettings = appSettings.Value;
    }
    public async Task<ApplicationUser> Authenticate(LoginVM loginVM)
    {
      var result =await _applicationsignInManager.PasswordSignInAsync
        (loginVM.UserName, loginVM.Password,false,false);
      if (result.Succeeded)
      {
        var applicationUser = await _applicationUserManager.FindByNameAsync(loginVM.UserName);
        applicationUser.PasswordHash = "";

        //JWT
        if(await _applicationUserManager.IsInRoleAsync(applicationUser,SD.Role_Admin))
          applicationUser.Role = SD.Role_Admin;
        if(await _applicationUserManager.IsInRoleAsync(applicationUser,SD.Role_Employee))
          applicationUser.Role = SD.Role_Employee;

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor()
        {
          Subject = new ClaimsIdentity(new Claim[]
            {
                    new Claim(ClaimTypes.Name,applicationUser.Id),
                    new Claim(ClaimTypes.Email,applicationUser.Email),
                    new Claim(ClaimTypes.Role,applicationUser.Role)
            }),
          Expires = DateTime.UtcNow.AddDays(7),
          SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        applicationUser.Token = tokenHandler.WriteToken(token);

        //********
        return applicationUser;
      }
      return null;
    }
  }
}
