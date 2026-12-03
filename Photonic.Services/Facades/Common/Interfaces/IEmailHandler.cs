using Photonic.Services.DTOs.GiftCard;
using Photonic.Services.DTOs.PhotoShoot;

namespace Photonic.Services.Facades.Common.Interfaces
{
    public interface IEmailHandler
    {
        Task<bool> HandlePhotoshootEmails(CreatePhotoshootDTO dto, Guid photoshootGuid);
        Task<bool> HandleGiftCardEmails(CreateGiftCardDTO dto);
    }
}
