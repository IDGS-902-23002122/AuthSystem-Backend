using Authentication.API.DTO;

namespace Authentication.API.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);

        Task LogoutAsync(string userId);

    }
}
