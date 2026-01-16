using CreditApp.Cards.Dtos.Payment;
using CreditApp.Cards.Services.Card;
using FluentValidation;


namespace CreditApp.Cards.Validators.Payment;


public class PaymentRequestValidator : AbstractValidator<PaymentRequestDto>
{
    public PaymentRequestValidator(ICardService cardService, IHttpContextAccessor httpContextAccessor)
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .NotEmpty();

        RuleFor(x => x.CardId)
            .NotEmpty()
            .DependentRules(() =>
            {
                RuleFor(x => x)
               .CustomAsync(async (request, context, cancellationToken) =>
               {
                   var userId = httpContextAccessor.HttpContext?.User?.FindFirst("uid")?.Value;

                   if (string.IsNullOrEmpty(userId))
                   {
                       context.AddFailure("UserId", "Usuario no autenticado.");
                       return;
                   }

                   var card = await cardService.GetByUserAsync(request.CardId, userId);

                   if (card is null)
                   {
                       context.AddFailure("CardId", "La tarjeta no existe.");
                       return;
                   }

                   if (card.CreditLimit <= request.Amount + card.CurrentBalance)
                   {
                       context.AddFailure("Amount", "La tarjeta no tiene balance suficiente.");
                   }
               });
            });
    }
}
