using Photonic.Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Photonic.Infrastructure.Common.EmailTemplates.GiftCard
{
    public class GiftCardEmailTemplateDTO : EmailTemplateBaseDTO
    {
        public Guid Id { get; set; }
        
        [Required]
        public PhotoShootType PhotoShootType { get; set; }

        public string? GiftCardNumber { get; set; }

        public string? Price { get; set; }
    }
}
