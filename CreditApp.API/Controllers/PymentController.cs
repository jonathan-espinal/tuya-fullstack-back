using CreditApp.Cards.Dtos.Card;
using CreditApp.Cards.Dtos.Payment;
using CreditApp.Cards.Services.Payment;
using CreditApp.Common.Dtos;
using CreditApp.Common.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CreditApp.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    [HttpPost("pay")]
    public async Task<ActionResult<PaymentResponseDto>> Pay(
        [FromBody] PaymentRequestDto request,
        [FromServices] IPaymentService service,
        [FromServices] IValidator<PaymentRequestDto> validator
    )
    {
        var userId = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return BadRequest(result.Errors);
        }

        var response = await service.PayAsync(request, userId);
        return Ok(response);
    }


    [HttpGet("payment-status")]
    public async Task<ActionResult<GenericResponse<ICollection<KeyValueDto<int, string>>>>> PaymentStatus()
    {
        var list = Enum.GetValues(typeof(PaymentStatusEnum))
        .Cast<PaymentStatusEnum>()
        .Select(e => new KeyValueDto<int, string> { Key = (int)e, Value = e.ToString() })
        .ToList();

        new GenericResponse<ICollection<KeyValueDto<int, string>>>
        {
            Data = list
        };

        return Ok(list);
    }
}
