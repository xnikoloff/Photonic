using Microsoft.AspNetCore.Identity;
using Photonic.Services.DTOs.Common;
using Photonic.Services.DTOs.Identity;
using Photonic.Services.Facades.Common.Interfaces;
using Photonic.Services.Interfaces;

namespace Photonic.Services.Facades.Common.Implementations
{
    internal class UserHandler : IUserHandler
    {
        private readonly IAdministrationService _administrationService;
    
        public UserHandler(IAdministrationService administrationService)
        {
            _administrationService = administrationService;
        }

        public async Task<bool> HandleUser(CreateDTO dto)
        {
            //get user id and email

            if (string.IsNullOrEmpty(dto.IdentityUserId))
            {
                //check if user already exists
                IdentityUser? user = await _administrationService.GetUserByEmailAsync(dto?.PersonEmail ?? "");

                if (user != null)
                {
                    dto?.IdentityUserId = user.Id;
                    return true;
                }

                //else, create new user

                user = new()
                {
                    Email = dto?.PersonEmail,
                    UserName = dto?.PersonEmail
                };

                CreateIdentityUserDTO userDTO = await _administrationService.CreateUser(user);

                if (string.IsNullOrEmpty(userDTO.Password))
                {
                    return false;
                }

                //assign id of newly created user to the photoshoot DTO
                dto?.IdentityUserId = user.Id;

                //assign password of newly created user to the photoshoot DTO
                dto?.Password = userDTO.Password;

                return true;
            }

            return true;
        }
    }
}
