using System.Security.Claims;

namespace wsConvenios.Services
{
    public interface IUserPrincipalService
    {
        public ClaimsPrincipal GetCurrentUser();
    }
}
