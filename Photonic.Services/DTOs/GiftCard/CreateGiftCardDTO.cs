using Photonic.Domain.Enumerations;
using Photonic.Services.DTOs.Common;

namespace Photonic.Services.DTOs.GiftCard
{
    public class CreateGiftCardDTO : CreateDTO
    {
        public Guid Id { get; set; }
        public string? Receiver { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? GiftCardNumber { get; set; }
        public GiftCardStatus Status { get; set; }
    }
}
