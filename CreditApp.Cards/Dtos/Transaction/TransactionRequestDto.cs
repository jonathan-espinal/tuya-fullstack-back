using CreditApp.Common.Enums;


namespace CreditApp.Cards.Dtos.Transaction;


public class TransactionRequestDto
{
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public TransactionTypeEnum Type { get; set; }
    public Guid CardId { get; set; }
    public Guid? PaymentId { get; set; }
}
