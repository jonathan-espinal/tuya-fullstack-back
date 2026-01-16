using CreditApp.Auth.Services;
using CreditApp.Cards.Dtos.Card;
using CreditApp.Cards.Services.Card;
using CreditApp.Common;
using Microsoft.EntityFrameworkCore;
using Entities = CreditApp.Common.Entities;


namespace CreditApp.Cards.Repositories.Card;


public class CardRepository : ICardRepository
{
    private readonly ICardPolicies _cardPolicies;
    private readonly AppDbContext _context;


    public CardRepository(ICardPolicies cardPolicies, AppDbContext context)
    {
        _cardPolicies = cardPolicies;
        _context = context;
    }


    async Task<CardResponseDto> ICardRepository.AddAsync(CardAddRequestDto request, string userId)
    {
        // @TODO: Don't call users here, send data by params...
        var user = await _context.Users.FindAsync(userId);

        var limit = _cardPolicies.GetLimit(request.Type);
        var card = new Entities.Card
        {
            CardNumber = _cardPolicies.GetCardNumber(request.Brand),
            HolderName = _cardPolicies.GetHolderName(user!.FirstName, user!.LastName),
            ExpirationDate = _cardPolicies.GetExpirationDate(),
            Brand = request.Brand,
            Type = request.Type,
            CreditLimit = limit,
            CurrentBalance = 0,
            UserId = userId
        };

        _context.Cards.Add(card);
        await _context.SaveChangesAsync();

        return GetResponseDto(card);
    }


    async Task<CardResponseDto> ICardRepository.EditAsync(Guid id, CardEditRequestDto request, string userId)
    {
        var card = await GetCardAsync(id, userId);
        if (card is null)
        {
            throw new KeyNotFoundException($"Tarjeta ({id}) no encontrada.");
        }

        card.Blocked = request.Blocked;

        await _context.SaveChangesAsync();

        return GetResponseDto(card);
    }


    async Task ICardRepository.DeleteAsync(Guid id, string userId)
    {
        var card = await GetCardAsync(id, userId);
        if (card is null)
        {
            throw new KeyNotFoundException($"Tarjeta ({id}) no encontrada.");
        }

        card.Deleted = true;
        await _context.SaveChangesAsync();
    }


    async Task<ICollection<CardResponseDto>> ICardRepository.ListByUserAsync(string userId)
    {
        var list = await _context.Cards.Where(x => x.UserId == userId && !x.Deleted).ToListAsync();
        var listReturn = new List<CardResponseDto>();
        foreach (var card in list)
        {
            listReturn.Add(GetResponseDto(card));
        }

        return listReturn;
    }


    async Task<ICollection<CardResponseDto>> ICardRepository.ListAvailableByUserAsync(string userId)
    {
        var list = await _context.Cards.Where(x => x.UserId == userId && !x.Blocked && !x.Deleted).ToListAsync();
        var listReturn = new List<CardResponseDto>();
        foreach (var card in list)
        {
            listReturn.Add(GetResponseDto(card));
        }

        return listReturn;
    }


    async Task<CardResponseDto?> ICardRepository.GetByUserAsync(Guid id, string userId)
    {
        var card = await _context.Cards.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.Deleted);
        if(card is null)
        {
            return null; 
        }
        return GetResponseDto(card);
    }


    private async Task<Entities.Card?> GetCardAsync(Guid id, string userId)
    {
        return await _context.Cards.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.Deleted);
    }


    private CardResponseDto GetResponseDto(Entities.Card card)
    {
        return new CardResponseDto
        {
            Id = card.Id,
            CardNumber = card.CardNumber,
            HolderName = card.HolderName,
            ExpirationDate = card.ExpirationDate,
            Brand = card.Brand,
            Type = card.Type,
            CreditLimit = card.CreditLimit,
            CurrentBalance = card.CurrentBalance,
            Blocked = card.Blocked
        };
    }
}
