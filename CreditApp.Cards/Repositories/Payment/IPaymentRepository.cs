using CreditApp.Cards.Dtos.Payment;
using CreditApp.Cards.Dtos.Transaction;

namespace CreditApp.Cards.Repositories.Payment;

public interface IPaymentRepository
{
    public Task<PaymentResponseDto> PayAsync(Guid id, Guid transactionId, PaymentRequestDto request, string userId);
}
