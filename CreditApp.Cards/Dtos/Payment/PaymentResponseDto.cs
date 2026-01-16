using CreditApp.Common.Enums;


namespace CreditApp.Cards.Dtos.Payment;


public class PaymentResponseDto
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public PaymentStatusEnum Status { get; set; }
    public Guid TransactionId { get; set; }
    public string UserId { get; set; } = null!;
}
