using CreditApp.Auth.Dtos;
using CreditApp.Common.Entities;
using CreditApp.Common.Enums;

namespace CreditApp.Cards.Services.Card;

public class CardPolicies : ICardPolicies
{
    decimal ICardPolicies.GetLimit(CardTypeEnum type)
    {
        switch (type)
        {
            case CardTypeEnum.Classic:
                return 1_000_000;
            case CardTypeEnum.Gold:
                return 2_000_000;
            case CardTypeEnum.Platinum:
                return 3_000_000;
            case CardTypeEnum.Black:
            default:
                return 4_000_000;
        }
    }

    public string GetCardNumber(CardBrandEnum brand)
    {
        string prefix = brand switch
        {
            CardBrandEnum.Visa => "4",
            CardBrandEnum.MasterCard => "5",
            CardBrandEnum.AmericanExpress => "3",
            _ => "9"
        };

        var random = new Random();
        string cardNumber = prefix;
        while (cardNumber.Length < 16)
        {
            cardNumber += random.Next(0, 10).ToString();
        }

        return cardNumber;
    }

    public string GetHolderName(string firstName, string lastName)
    {
        return $"{firstName} {lastName}".ToUpper();
    }

    public DateTime GetExpirationDate()
    {
        return DateTime.UtcNow.AddYears(3);
    }
}
