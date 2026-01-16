using CreditApp.Cards.Dtos.Transaction;
using CreditApp.Cards.Repositories.Transaction;


namespace CreditApp.Cards.Services.Transaction;


public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }


    async Task<TransactionResponseDto> ITransactionService.AddAsync(TransactionRequestDto request, string userId) => await _transactionRepository.AddAsync(request, userId);
    async Task<ICollection<TransactionResponseDto>> ITransactionService.ListByCurrentUserAsync(Guid cardId, string userId) => await _transactionRepository.ListByCurrentUserAsync(cardId, userId);
}
