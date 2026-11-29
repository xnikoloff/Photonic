using Photonic.Domain.Entities;

namespace Photonic.Services.Interfaces
{
    public interface IPhotoTagService
    {
        Task<bool> Add(string tags, Guid photoId);
        Task<List<Guid>> GetPhotoIdListByTag(string tagText);
    }
}
