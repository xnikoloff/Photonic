using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;

namespace Photonic.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<bool> Create(IEnumerable<Category> categories, Guid photoId);
    }
}
