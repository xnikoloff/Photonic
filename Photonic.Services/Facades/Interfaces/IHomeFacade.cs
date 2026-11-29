using Photonic.Services.DTOs.HomePage;

namespace Photonic.Services.Facades.Interfaces
{
    public interface IHomeFacade
    {
        Task<HomePageDTO> GetHomeData();
    }
}
