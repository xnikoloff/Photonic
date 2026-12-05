using Microsoft.AspNetCore.Mvc;
using Photonic.Domain.Entities;
using Photonic.Services.DTOs.GiftCard;
using Photonic.Services.Facades.Interfaces;
using Photonic.Services.Interfaces;
using System.Security.Claims;

namespace Photonic.Web.Controllers
{
    [Route("podarachni-vaucheri")]
    public class GiftCardController : Controller
    {
        private readonly IGiftCardFacade _giftCardFacade;
        private readonly IGiftCardService _giftCardService;
        private readonly IPdfService _pdfService;
        private readonly IEmailService _emailService;

        public GiftCardController(IGiftCardFacade giftCardFacade, IGiftCardService giftCardService, IPdfService pdfService, IEmailService emailService)
        {
            _giftCardFacade = giftCardFacade;
            _giftCardService = giftCardService;
            _pdfService = pdfService;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("vaucher")]
        public async Task<IActionResult> GiftCardById(Guid id)
        {
            return View(await _giftCardService.GetById(id));
        }

        [HttpGet("moite-vaucheri")]
        public async Task<IActionResult> MyGiftCards()
        {
            return View(await _giftCardService.GiftCardsByUser(GetUserId()));
        }

        [HttpGet("nov-vaucher")]
        public IActionResult Template()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost("porachka")]
        public async Task<IActionResult> Order(CreateGiftCardDTO dto)
        {
            ModelState.Remove("PhotoShootType");

            if(dto.PhotoShootType == 0)
            {
                ModelState.AddModelError("PhotoShootType", "Въведете тип на фотосесията");
                return View(nameof(Template), dto);
            }

            if(User?.Identity?.IsAuthenticated == true && string.IsNullOrEmpty(dto.PersonEmail))
            {
                ModelState.AddModelError("PersonEmail", "Въведете имейл");
                return View(nameof(Template), dto);
            }

            dto.IdentityUserId = GetUserId();

            //if user is authenticated, use their email
            if (User?.Identity?.IsAuthenticated == true)
            {
                dto.PersonEmail = User?.Identity?.Name;
            }

            GiftCard giftCard = await _giftCardFacade.Create(dto);

            if(giftCard.Id == Guid.Empty)
            {
                return View("Error", "Възникна грешка при създаването на Вашия ваучер. Моля опитайте по-късно.");
            }

            return View(giftCard);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(GiftCard giftCard)
        {
            string html = _giftCardService.GetHtmlTemplate(giftCard);
            byte[]? pdf = _pdfService.GeneratePdfFromHtml(html);

            if (pdf != null)
            {
                return File(pdf, "application/pdf", "ваучер.pdf");
            }

            else
            {
                return View("Error", "Неуспешно създаване на ваучер");
            }
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }
    }
}
