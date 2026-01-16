using CreditApp.Auth.Dtos;
using CreditApp.Common.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace CreditApp.Auth.Repositories;


public class AuthRepository : IAuthRepository
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;

    public AuthRepository(UserManager<ApplicationUser> userManager,
                          SignInManager<ApplicationUser> signInManager,
                          IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
    }

    async Task<LoginResponseDto> IAuthRepository.LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email!);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password!, false);
        if (!result.Succeeded)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        var claims = new[]
        {
            new Claim("email", user.Email!),
            new Claim("uid", user.Id.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds);

        return new LoginResponseDto { Token = new JwtSecurityTokenHandler().WriteToken(token) };
    }


    async Task<ApplicationUserDto?> IAuthRepository.GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if(user is null)
        {
            return null;
        }

        return new ApplicationUserDto
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
        };
    }
}
