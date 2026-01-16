using CreditApp.Cards.Dtos.Card;


namespace CreditApp.Cards.Services.Card;


public interface ICardService
{
    public Task<CardResponseDto> AddAsync(CardAddRequestDto request, string userId);
    public Task<CardResponseDto> EditAsync(Guid id, CardEditRequestDto request, string userId);
    public Task<CardResponseDto?> GetByUserAsync(Guid id, string userId);
    public Task DeleteAsync(Guid id, string userId);
    public Task<ICollection<CardResponseDto>> ListByUserAsync(string userId);
    public Task<ICollection<CardResponseDto>> ListAvailableByUserAsync(string userId);
}
