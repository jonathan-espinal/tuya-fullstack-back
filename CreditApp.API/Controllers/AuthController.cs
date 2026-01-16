using CreditApp.Auth.Dtos;
using CreditApp.Auth.Services;
using CreditApp.Common.Dtos;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;


namespace Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }


    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto request,
        [FromServices] IValidator<LoginRequestDto> validator
    )
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        try
        {
            return Ok(await _authService.LoginAsync(request));
        }
        catch (UnauthorizedAccessException error)
        {
            return BadRequest(new List<ErrorResponseDto> { { new ErrorResponseDto { PropertyName = "Common", ErrorMessage = error.Message } } });
        }
        catch (Exception error)
        {
            return BadRequest(new List<ErrorResponseDto> { { new ErrorResponseDto { PropertyName = "Common", ErrorMessage = "Error desconocido" } } });
        }
    }
}
