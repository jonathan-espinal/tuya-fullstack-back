using CreditApp.Common.Enums;


namespace CreditApp.Cards.Dtos.Transaction;


public class TransactionResponseDto
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Description { get; set; }
    public TransactionTypeEnum Type { get; set; }
    public string UserId { get; set; } = null!;
    public Guid? PaymentId { get; set; }
}
