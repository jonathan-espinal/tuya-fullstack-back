using CreditApp.Common;
using Microsoft.EntityFrameworkCore.Storage;

namespace CreditApp.Cards.Infrastructure;


public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    
    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    Task<IDbContextTransaction> IUnitOfWork.BeginTransactionAsync() => _context.Database.BeginTransactionAsync();
    Task<int> IUnitOfWork.SaveChangesAsync() => _context.SaveChangesAsync();
}
