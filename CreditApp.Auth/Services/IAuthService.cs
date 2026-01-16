using CreditApp.Auth.Dtos;


namespace CreditApp.Auth.Services;


public interface IAuthService
{
    public Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    public Task<ApplicationUserDto?> GetUserByIdAsync(string id);
}
