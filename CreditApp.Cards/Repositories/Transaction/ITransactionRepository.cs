using CreditApp.Cards.Dtos.Transaction;

namespace CreditApp.Cards.Repositories.Transaction;

public interface ITransactionRepository
{
    public Task<TransactionResponseDto> AddAsync(TransactionRequestDto request, string userId);
    public Task<ICollection<TransactionResponseDto>> ListByCurrentUserAsync(Guid cardId, string userId);
}
