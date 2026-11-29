using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;
using Photonic.Services.DTOs.GiftCard;

namespace Photonic.Services.Facades.Interfaces
{
    public interface IGiftCardFacade
    {
        Task<GiftCard> Create(CreateGiftCardDTO? dto, string userEmail);
        Task<bool> ChangeStatus(Guid id, GiftCardStatus status, string userId);
    }
}
