using CreditApp.Cards.Dtos.Payment;
using CreditApp.Cards.Services.Transaction;
using CreditApp.Common;
using Microsoft.EntityFrameworkCore;
using Entities = CreditApp.Common.Entities;


namespace CreditApp.Cards.Repositories.Payment;


public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context)
    {
        _context = context;
    }


    async Task<PaymentResponseDto> IPaymentRepository.PayAsync(Guid id, Guid transactionId, PaymentRequestDto request, string userId)
    {
        var payment = new Entities.Payment
        {
            Id = id,
            CreatedAt = DateTime.UtcNow,
            Amount = request.Amount,
            CardId = request.CardId,
            UserId = userId,
            TransactionId = transactionId,
        };

        _context.Payments.Add(payment);

        await _context.Cards
        .Where(c => c.Id == request.CardId)
        .ExecuteUpdateAsync(setters =>
            setters.SetProperty(c => c.CurrentBalance, c => c.CurrentBalance + request.Amount));

        await _context.SaveChangesAsync();
        return GetResponseDto(payment);
    }


    private PaymentResponseDto GetResponseDto(Entities.Payment payment)
    {
        return new PaymentResponseDto
        {
            Id = payment.Id,
            CreatedAt = payment.CreatedAt,
            Amount = payment.Amount,
            CardId = payment.CardId,
            TransactionId = payment.TransactionId,
            UserId= payment.UserId
        };
    }
}
