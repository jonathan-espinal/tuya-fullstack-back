using CreditApp.Cards.Dtos.Card;
using CreditApp.Cards.Dtos.Transaction;
using CreditApp.Common;
using Microsoft.EntityFrameworkCore;
using Entities = CreditApp.Common.Entities;


namespace CreditApp.Cards.Repositories.Transaction;


public class TransactionRepository : ITransactionRepository
{

    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }


    async Task<TransactionResponseDto> ITransactionRepository.AddAsync(TransactionRequestDto request, string userId)
    {
        var transaction = new Entities.Transaction
        {
            CreatedAt = DateTime.UtcNow,
            Amount = request.Amount,
            Description = request.Description,
            Type = request.Type,
            CardId = request.CardId,
            UserId = userId,
            PaymentId = request.PaymentId,
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return GetResponseDto(transaction);
    }


    async Task<ICollection<TransactionResponseDto>> ITransactionRepository.ListByCurrentUserAsync(Guid cardId, string userId)
    {
        var list = await _context.Transactions.Where(x => x.UserId == userId && x.CardId == cardId).ToListAsync();
        var listReturn = new List<TransactionResponseDto>();
        foreach (var transaction in list)
        {
            listReturn.Add(GetResponseDto(transaction));
        }

        return listReturn;
    }


    private TransactionResponseDto GetResponseDto(Entities.Transaction transaction)
    {
        return new TransactionResponseDto
        {
            Id = transaction.Id,
            CreatedAt = transaction.CreatedAt,
            Amount = transaction.Amount,
            Description = transaction.Description,
            Type = transaction.Type,
            CardId = transaction.CardId,
            UserId = transaction.UserId,
            PaymentId = transaction.PaymentId,
        };
    }
}
