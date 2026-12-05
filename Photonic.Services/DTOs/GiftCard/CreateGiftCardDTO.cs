using Photonic.Domain.Common;
using Photonic.Domain.Enumerations;
using Photonic.Services.DTOs.Common;
using System.ComponentModel.DataAnnotations;

namespace Photonic.Services.DTOs.GiftCard
{
    public class CreateGiftCardDTO : CreateDTO
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ModelConstraints.GiftCardReceiverMaxLengthErrorMessage)]
        [MaxLength(ModelConstraints.GiftCardReceiverMaxLength)]
        public string? Receiver { get; set; }

        public DateTime CreatedOn { get; set; }
        public string? GiftCardNumber { get; set; }
        public GiftCardStatus Status { get; set; }
    }
}
