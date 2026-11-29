using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;

namespace Photonic.Services.Interfaces
{
    public interface IGalleryService
    {
        Task<List<GalleryPhoto>> All();
        Task<List<PhotoShootPhoto>> AllByPhotoshootType(PhotoShootType photoShootType);
        Task<List<GalleryPhoto>> AllByCategory(Category category);
        Task<List<GalleryPhoto>> AllByTags(string tag);
        Task<Dictionary<Category, List<GalleryPhoto?>>> BuildCategoriesGallery();
    }
}
