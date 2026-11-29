using Photonic.Domain.Enumerations;

namespace Photonic.Infrastructure.Common.PdfTemplates.GiftCard
{
    public class GiftCardTemplateBaseDTO
    {
        public string? Receiver { get; set; }
        public PhotoShootType? Photoshoot { get; set; }
        public string? ValidUntil { get; set; }
        public string? GiftCardNumber { get; set; }
    }
}
