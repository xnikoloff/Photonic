using Photonic.Services.DTOs.Common;

namespace Photonic.Services.Facades.Common.Interfaces
{
    public interface IUserHandler
    {
        Task<bool> HandleUser(CreateDTO dto);   
    }
}
