using Photonic.Domain.Enumerations;
using Photonic.Infrastructure.Common.EmailTemplates.Account;
using Photonic.Infrastructure.Common.EmailTemplates.GiftCard;
using Photonic.Infrastructure.Common.EmailTemplates.PhotoShoot;
using Photonic.Services.DTOs.GiftCard;
using Photonic.Services.DTOs.PhotoShoot;
using Photonic.Services.Facades.Common.Interfaces;
using Photonic.Services.Interfaces;

namespace Photonic.Services.Facades.Common.Implementations
{
    internal class EmailHandler : IEmailHandler
    {
        private readonly IEmailService _emailService;

        public EmailHandler(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task<bool> HandleGiftCardEmails(CreateGiftCardDTO dto)
        {
            GiftCardEmailTemplateDTO emailDto = new()
            {
                Id = dto.Id,
                Topic = "Нов подаръчен ваучер",
                Price = dto.Price.ToString(),
                PhotoShootType = dto.PhotoShootType,
                EmailTemplate = EmailTemplate.CreateGiftCard,
                GiftCardNumber = dto.GiftCardNumber,
                Recipient = dto.PersonEmail,
            };

            bool isGiftCardEmailSent = await _emailService.Send(emailDto);

            if (!isGiftCardEmailSent)
            {
                return false;
            }

            if (string.IsNullOrEmpty(dto.PersonEmail))
            {
                return await SendUserProfileEmail(dto.Password ?? "", dto.PersonEmail ?? "");
            }

            return true;
        }

        public async Task<bool> HandlePhotoshootEmails(CreatePhotoshootDTO dto, Guid photoshootGuid)
        {
            PhotoShootEmailTemplateDTO emailDto = new()
            {
                Date = dto is CreateRegularPhotoShootDTO ? new DateTime
                (
                    ((CreateRegularPhotoShootDTO)dto).ReservationDate.Year,
                    ((CreateRegularPhotoShootDTO)dto).ReservationDate.Month,
                    ((CreateRegularPhotoShootDTO)dto).ReservationDate.Day,
                    ((CreateRegularPhotoShootDTO)dto).ReservationTime.Hour,
                    ((CreateRegularPhotoShootDTO)dto).ReservationTime.Minute, 0
                ) : null,
                Topic = "Успешна резервация",
                Recipient = dto.PersonEmail,
                Type = dto.PhotoShootType,
                PersonFullName = dto.PersonFirstName + " " + dto.PersonLastName,
                EmailTemplate = EmailTemplate.CreatePhotoShoot,
                Price = dto.Price,
                PhotoShootId = photoshootGuid
            };

            bool isPhotoshootEmailSent = await _emailService.Send(emailDto);

            if (!isPhotoshootEmailSent)
            {
                return false;
            }

            bool isUserProfileEmailSent = await SendUserProfileEmail(dto.Password ?? "", dto.PersonEmail ?? "");

            return isUserProfileEmailSent;
        }

        private async Task<bool> SendUserProfileEmail(string password, string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(password))
            {
                CreateAccountEmailTemplateDTO accountEmailDTO = new()
                {
                    Password = password,
                    EmailTemplate = EmailTemplate.CreateAccount,
                    Topic = "Създадохме вашия профил",
                    Recipient = email
                };

                bool isAccountEmailSent = await _emailService.Send(accountEmailDTO);

                if (!isAccountEmailSent)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
