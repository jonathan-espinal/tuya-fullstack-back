namespace CreditApp.Cards.Dtos.Payment;


public class PaymentRequestDto
{
    public Guid CardId { get; set; }
    public decimal Amount { get; set; }
}
