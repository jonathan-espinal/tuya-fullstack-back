using CreditApp.Common.Enums;

namespace CreditApp.Cards.Dtos.Card;


public class CardResponseDto
{
    public Guid Id { get; set; }
    public string CardNumber { get; set; } = null!;
    public string HolderName { get; set; } = null!;
    public DateTime ExpirationDate { get; set; }
    public CardBrandEnum Brand { get; set; }
    public CardTypeEnum Type { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal CurrentBalance { get; set; }
    public bool Blocked { get; set; }
}
