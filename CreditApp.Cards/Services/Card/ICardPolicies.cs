using CreditApp.Auth.Dtos;
using CreditApp.Common.Enums;


namespace CreditApp.Cards.Services.Card;


public interface ICardPolicies
{
    public decimal GetLimit(CardTypeEnum type);
    public string GetCardNumber(CardBrandEnum brand);
    public string GetHolderName(string firstName, string lastName);
    public DateTime GetExpirationDate();
}
