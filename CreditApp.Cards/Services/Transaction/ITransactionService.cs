using CreditApp.Cards.Dtos.Transaction;


namespace CreditApp.Cards.Services.Transaction;


public interface ITransactionService
{
    public Task<TransactionResponseDto> AddAsync(TransactionRequestDto request, string userId);
    public Task<ICollection<TransactionResponseDto>> ListByCurrentUserAsync(Guid cardId, string userId);
}
