using Photonic.Domain.Entities;
using Photonic.Services.DTOs;

namespace Photonic.Services.Interfaces
{
    public interface IPhotoService
    {
        Task<PhotoByIdDTO> GetById(Guid id);
        Task<PhotoBase> GetPhotoBaseById(Guid id);
        Task<IEnumerable<Gear>> GetPhotoGears();
        Task<PhotoBase> Create(PhotoBase? photo, string userId);
        Task<bool> Remove(PhotoBase photo);
        Task<bool> Recover(PhotoBase photo);
        Task<bool> Delete(GalleryPhoto photo, string wwwrootPath);
        Task<bool> ChangeDownloadPermissions(Guid id);
    }
}
