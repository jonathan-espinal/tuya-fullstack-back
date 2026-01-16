using Microsoft.EntityFrameworkCore.Storage;


namespace CreditApp.Cards.Infrastructure;


public interface IUnitOfWork
{
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task<int> SaveChangesAsync();
}
