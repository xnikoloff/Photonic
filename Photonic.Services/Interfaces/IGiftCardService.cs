using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;
using Photonic.Services.DTOs.GiftCard;

namespace Photonic.Services.Interfaces
{
    public interface IGiftCardService
    {
        Task<IEnumerable<GiftCard>> GetAll();
        Task<IEnumerable<MyGiftCardDTO>> GiftCardsByUser(string userId);
        Task<GiftCard> GetById(Guid id);
        Task<GiftCard> Create(CreateGiftCardDTO dto);
        Task<bool> ChangeStatus(Guid id, GiftCardStatus status, string userId);
        string GetHtmlTemplate(GiftCard giftCard);
    }
}
