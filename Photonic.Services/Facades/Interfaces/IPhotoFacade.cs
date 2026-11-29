using Photonic.Services.DTOs.Photo;

namespace Photonic.Services.Facades.Interfaces
{
    public interface IPhotoFacade
    {
        Task<bool> Create(CreateGalleryPhotoDTO? dto, string userId);
    }
}
