using Microsoft.AspNetCore.Identity;
using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;
using Photonic.Services.DTOs.Identity;

namespace Photonic.Services.Interfaces
{
    public interface IAdministrationService
    {
        Task<CreateIdentityUserDTO> CreateUser(IdentityUser user);
        Task<string> GetUserEmailByIdAsync(string userId);
        Task<IdentityUser?> GetUserByEmailAsync(string email);
        Task<IEnumerable<WorkingTime>> GetWorkingTime();
        Task<WorkingTime> GetWorkingTimeByType(WorkingTimeType workingTimeType);
        Task<bool> SetWorkingTime(WorkingTime workingTime);
    }
}
