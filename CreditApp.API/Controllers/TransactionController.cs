using CreditApp.Cards.Dtos.Card;
using CreditApp.Cards.Dtos.Payment;
using CreditApp.Cards.Services.Payment;
using CreditApp.Cards.Services.Transaction;
using CreditApp.Common.Dtos;
using CreditApp.Common.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CreditApp.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionController : ControllerBase
{
    [HttpGet("list-by-current-user/{cardId}")]
    public async Task<ActionResult<ICollection<CardResponseDto>>> ListByCurrentUser(
        Guid cardId,
        [FromServices] ITransactionService service
    )
    {
        var userId = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var response = await service.ListByCurrentUserAsync(cardId, userId);
        return Ok(response);
    }


    [HttpGet("transaction-type")]
    public async Task<ActionResult<GenericResponse<ICollection<KeyValueDto<int, string>>>>> TransactionType()
    {
        var list = Enum.GetValues(typeof(TransactionTypeEnum))
        .Cast<TransactionTypeEnum>()
        .Select(e => new KeyValueDto<int, string> { Key = (int)e, Value = e.ToString() })
        .ToList();

        new GenericResponse<ICollection<KeyValueDto<int, string>>>
        {
            Data = list
        };

        return Ok(list);
    }
}
