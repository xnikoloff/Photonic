using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Photonic.Domain.Enumerations;
using Photonic.Infrastructure.Common.EmailTemplates.Inquiry;
using Photonic.Services.Interfaces;

namespace Photonic.Web.Controllers
{
    public class InquiryController : Controller
    {
        private readonly IEmailService _emailService;

        public InquiryController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult SuccessfulInquiry()
        {
            return View("_SuccessfulInquiry");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendInquiry(SendInquiryEmailTemplateDTO dto)
        {
            if (string.IsNullOrEmpty(dto.ReCaptchaToken))
            {
                ModelState.AddModelError(string.Empty, $"Липсва проверка за робот");
                return View("../Home/Contacts", dto);
            }

            if (string.IsNullOrEmpty(dto.Name) || string.IsNullOrEmpty(dto.From) || string.IsNullOrEmpty(dto.Topic) || string.IsNullOrEmpty(dto.Content))
            {
                //remove validation from the parrent class of the DTO
                ModelState.Remove("From");

                ModelState.AddModelError("", "Попълнете всички полета");
                return View("../Home/Contacts", dto);
            }

            dto.EmailTemplate = EmailTemplate.SendInquiry;
            await _emailService.SendInquiry(dto);

            return RedirectToAction(nameof(SuccessfulInquiry));
        }
    }
}
