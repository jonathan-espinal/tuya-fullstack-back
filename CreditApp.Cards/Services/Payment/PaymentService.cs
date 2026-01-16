using CreditApp.Cards.Dtos.Payment;
using CreditApp.Cards.Dtos.Transaction;
using CreditApp.Cards.Infrastructure;
using CreditApp.Cards.Repositories.Payment;
using CreditApp.Cards.Services.Transaction;


namespace CreditApp.Cards.Services.Payment;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly ITransactionService _transactionService;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(IPaymentRepository paymentRepository, ITransactionService transactionService, IUnitOfWork unitOfWork)
    {
        _paymentRepository = paymentRepository;
        _transactionService = transactionService;
        _unitOfWork = unitOfWork;
    }

    async Task<PaymentResponseDto> IPaymentService.PayAsync(PaymentRequestDto request, string userId)
    {
        using var tx = await _unitOfWork.BeginTransactionAsync();
        try
        {
            var paymentId = Guid.NewGuid();

            var transactionDto = new TransactionRequestDto
            {
                Amount = request.Amount,
                CardId = request.CardId,
                Description = $"Pago tarjeta ({DateTime.UtcNow.Year}/{DateTime.UtcNow.Month}/{DateTime.UtcNow.Day})",
                PaymentId = paymentId,
            };

            var transactionResponseDto = await _transactionService.AddAsync(transactionDto, userId);

            var response = await _paymentRepository.PayAsync(paymentId, transactionResponseDto.Id, request, userId);

            await tx.CommitAsync();
            return response;
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            throw new Exception("Error realizando el pago.", ex);
        }
    }
}
