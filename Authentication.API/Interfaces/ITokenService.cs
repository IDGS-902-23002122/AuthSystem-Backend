using Authentication.API.Models;

namespace Authentication.API.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(ApplicationUser user);
        string GenerateRefreshToken();
    }
}
