using CreditApp.Cards.Dtos.Card;
using CreditApp.Cards.Services.Card;
using CreditApp.Common.Dtos;
using CreditApp.Common.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CreditApp.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CardController : ControllerBase
{
    [HttpPost("add")]
    public async Task<ActionResult<CardResponseDto>> Add(
        [FromBody] CardAddRequestDto request,
        [FromServices] ICardService service,
        [FromServices] IValidator<CardAddRequestDto> validator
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

        var response = await service.AddAsync(request, userId);
        return Ok(response);
    }


    [HttpPut("edit/{id}")]
    public async Task<ActionResult<CardResponseDto>> Edit(
        Guid id,
        [FromBody] CardEditRequestDto request,
        [FromServices] ICardService service
    )
    {
        var userId = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var response = await service.EditAsync(id, request, userId);
        return Ok(response);
    }


    [HttpDelete("delete/{id}")]
    public async Task<ActionResult> Delete(
        Guid id,
        [FromServices] ICardService service
    )
    {
        var userId = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        await service.DeleteAsync(id, userId);
        return Ok();
    }


    [HttpGet("list-by-current-user")]
    public async Task<ActionResult<ICollection<CardResponseDto>>> ListByCurrentUser([FromServices] ICardService service)
    {
        var userId = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        return Ok(await service.ListByUserAsync(userId));
    }


    [HttpGet("list-available-by-current-user")]
    public async Task<ActionResult<ICollection<CardResponseDto>>> ListAvailableByCurrentUser([FromServices] ICardService service)
    {
        var userId = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        return Ok(await service.ListAvailableByUserAsync(userId));
    }


    [HttpGet("get-by-current-user/{id}")]
    public async Task<ActionResult<CardResponseDto>> GetByCurrentUser(Guid id,
        [FromServices] ICardService service
    )
    {
        var userId = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var card = await service.GetByUserAsync(id, userId);

        if(card is not null)
        {
            return Ok(card);
        }
        else
        {
            return NotFound();
        }
    }


    [HttpGet("card-brands")]
    public async Task<ActionResult<GenericResponse<ICollection<KeyValueDto<int, string>>>>> CardBrands()
    {
        var list = Enum.GetValues(typeof(CardBrandEnum))
        .Cast<CardBrandEnum>()
        .Select(e => new KeyValueDto<int, string> { Key = (int)e, Value = e.ToString() })
        .ToList();

        new GenericResponse<ICollection<KeyValueDto<int, string>>>
        {
            Data = list
        };

        return Ok(list);
    }


    [HttpGet("card-types")]
    public async Task<ActionResult<GenericResponse<ICollection<KeyValueDto<int, string>>>>> CardTypes()
    {
        var list = Enum.GetValues(typeof(CardTypeEnum))
        .Cast<CardTypeEnum>()
        .Select(e => new KeyValueDto<int, string> { Key = (int)e, Value = e.ToString() })
        .ToList();

        new GenericResponse<ICollection<KeyValueDto<int, string>>>
        {
            Data = list
        };

        return Ok(list);
    }
}
