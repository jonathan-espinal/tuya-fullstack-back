using CreditApp.Common.Enums;

namespace CreditApp.Cards.Dtos.Card;


public class CardAddRequestDto
{
    public CardBrandEnum Brand { get; set; }
    public CardTypeEnum Type { get; set; }
}
