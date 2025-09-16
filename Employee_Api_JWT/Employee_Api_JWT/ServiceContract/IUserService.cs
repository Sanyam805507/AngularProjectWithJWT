using Employee_Api_JWT.Identity;
using Employee_Api_JWT.Models.ViewModel;

namespace Employee_Api_JWT.ServiceContract
{
  public interface IUserService
  {
    Task<ApplicationUser>Authenticate(LoginVM loginVM);
  }
}
