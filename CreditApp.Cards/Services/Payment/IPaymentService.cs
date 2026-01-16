using CreditApp.Cards.Dtos.Payment;

namespace CreditApp.Cards.Services.Payment;

public interface IPaymentService
{
    public Task<PaymentResponseDto> PayAsync(PaymentRequestDto request, string userId);
}
