using Photonic.Domain.Entities;

namespace Photonic.Services.DTOs
{
    public class HomeDTO
    {
        public GalleryPhoto? GalleryPhoto { get; set; }
        public IEnumerable<Article>? DynamicContents { get; set; }
    }
}
