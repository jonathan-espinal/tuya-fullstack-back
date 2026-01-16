using CreditApp.Auth.Dtos;
using CreditApp.Common.Entities;


namespace CreditApp.Auth.Repositories;


public interface IAuthRepository
{
    public Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    public Task<ApplicationUserDto?> GetUserByIdAsync(string id);
}
