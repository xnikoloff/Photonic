using Photonic.Domain.Enumerations;

namespace Photonic.Infrastructure.Common.EmailTemplates.PhotoShoot
{
    public class UpdatePhotoshootDataEmailTemplateDTO : EmailTemplateBaseDTO
    {
        public PhotoShootType PhotoShootType { get; set; }
        public string? PhotoshootNumber { get; set; }
        public decimal Price { get; set; }
        public DateTime ReservationDate { get; set; }
    }
}
