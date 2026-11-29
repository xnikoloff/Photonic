using Photonic.Infrastructure.Common.EmailTemplates;
using Photonic.Infrastructure.Common.EmailTemplates.Inquiry;

namespace Photonic.Services.Interfaces
{
    public interface IEmailService
    {
        Task<bool> Send(EmailTemplateBaseDTO dto);
        Task SendInquiry(SendInquiryEmailTemplateDTO dto);
    }
}
