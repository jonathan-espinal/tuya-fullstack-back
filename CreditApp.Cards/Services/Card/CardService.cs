using CreditApp.Cards.Dtos.Card;
using CreditApp.Cards.Repositories.Card;


namespace CreditApp.Cards.Services.Card;


public class CardService : ICardService
{
    private readonly ICardRepository _cardRepository;

    public CardService(ICardRepository cardRepository)
    {
        _cardRepository = cardRepository;
    }

    async Task<CardResponseDto> ICardService.AddAsync(CardAddRequestDto request, string userId) => await _cardRepository.AddAsync(request, userId);
    async Task<CardResponseDto> ICardService.EditAsync(Guid id, CardEditRequestDto request, string userId) => await _cardRepository.EditAsync(id, request, userId);
    async Task<CardResponseDto?> ICardService.GetByUserAsync(Guid id, string userId) => await _cardRepository.GetByUserAsync(id, userId);
    async Task ICardService.DeleteAsync(Guid id, string userId) => await _cardRepository.DeleteAsync(id, userId);
    async Task<ICollection<CardResponseDto>> ICardService.ListByUserAsync(string userId) => await _cardRepository.ListByUserAsync(userId);
    async Task<ICollection<CardResponseDto>> ICardService.ListAvailableByUserAsync(string userId) => await _cardRepository.ListAvailableByUserAsync(userId);
}
