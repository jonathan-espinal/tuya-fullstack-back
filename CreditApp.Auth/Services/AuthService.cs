using CreditApp.Auth.Dtos;
using CreditApp.Auth.Repositories;

namespace CreditApp.Auth.Services;


public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    
    public AuthService(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
    }

    async Task<LoginResponseDto> IAuthService.LoginAsync(LoginRequestDto request) => await _authRepository.LoginAsync(request);
    async Task<ApplicationUserDto?> IAuthService.GetUserByIdAsync(string id) => await _authRepository.GetUserByIdAsync(id);
}
