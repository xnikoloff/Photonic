using Photonic.Domain.Enumerations;
using Photonic.Infrastructure.Common.EmailTemplates.GiftCard;
using Photonic.Services.DTOs.GiftCard;
using Photonic.Services.Facades.Common.Interfaces;
using Photonic.Services.Facades.Interfaces;
using Photonic.Services.Interfaces;

namespace Photonic.Services.Facades.Implementations
{
    public class GiftCardFacade : IGiftCardFacade
    {
        private readonly IGiftCardService _giftCardService;
        private readonly ICalculationsService _calculationsService;
        private readonly IEmailService _emailService;
        private readonly IUserHandler _userService;
        private readonly IEmailHandler _emailHandler;

        public GiftCardFacade(IGiftCardService giftCardService, ICalculationsService calculationsService, IEmailService emailService, 
            IAdministrationService administrationService, IUserHandler userService, IEmailHandler emailHandler)
        {
            _giftCardService = giftCardService;
            _calculationsService = calculationsService;
            _emailService = emailService;
            _userService = userService;
            _emailHandler = emailHandler;
        }
        //TEST THE USER AND EMAIL HANDLERS WITH BOTH GITFTCARD AND PHOTOSHOOTS!!!!!
        public async Task<Domain.Entities.GiftCard> Create(CreateGiftCardDTO? dto)
        {
            if(dto is null)
            {
                return new Domain.Entities.GiftCard();
            }

            await _userService.HandleUser(dto);

            dto!.Price = _calculationsService.CalculatePhotoshootPrice(dto.PhotoShootType, 0, 0);
            Domain.Entities.GiftCard giftCard = await _giftCardService.Create(dto);

            

            bool areEmailsHandled = await _emailHandler.HandleGiftCardEmails(dto);

            if (!areEmailsHandled)
            {
                return new Domain.Entities.GiftCard();
            }

            return giftCard;
        }

        public async Task<bool> ChangeStatus(Guid id, GiftCardStatus status, string userId)
        {
            bool isChangeSuccessful = await _giftCardService.ChangeStatus(id, status, userId);

            if (!isChangeSuccessful)
            {
                return false;
            }

            Domain.Entities.GiftCard giftCard = await _giftCardService.GetById(id);

            GiftCardEmailTemplateDTO emailDto = new()
            {
                Id = id,
                Topic = "Активиран подаръчен ваучер",
                Price = giftCard.Price.ToString(),
                PhotoShootType = giftCard.PhotoShootType,
                EmailTemplate = EmailTemplate.ActivateGiftCard,
                GiftCardNumber = giftCard.GiftCardNumber,
                Recipient = giftCard?.IdentityUser?.Email,
            };

            bool isEmailSent = await _emailService.Send(emailDto);

            if (!isEmailSent)
            {
                return false;
            }

            return true;
        }
    }
}
