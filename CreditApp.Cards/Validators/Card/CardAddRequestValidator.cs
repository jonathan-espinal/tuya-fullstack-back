using CreditApp.Cards.Dtos.Card;
using FluentValidation;


namespace CreditApp.Cards.Validators.Card;


public class CardAddRequestValidator : AbstractValidator<CardAddRequestDto>
{
    public CardAddRequestValidator()
    {
        RuleFor(x => x.Brand)
            .NotEmpty()
            .IsInEnum();

        RuleFor(x => x.Type)
            .NotEmpty()
            .IsInEnum();
    }
}
