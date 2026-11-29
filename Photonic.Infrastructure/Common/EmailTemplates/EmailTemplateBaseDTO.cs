using Photonic.Domain.Enumerations;

namespace Photonic.Infrastructure.Common.EmailTemplates
{
    public class EmailTemplateBaseDTO
    {
        public string? From { get; set; }
        public string? Recipient { get; set; }
        public string? Topic { get; set; }
        public EmailTemplate EmailTemplate { get; set; }
        public Guid PhotoShootId { get; set; }
    }
}
