using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;

namespace Photonic.Services.DTOs.Photo
{
    public class AllPhotosDTO
    {
        public Guid Id { get; set; }
        public string? PhotoName { get; set; }
        public List<Category>? Categories { get; set; }
        public List<Tag>? Tags { get; set; }
        public string? FileName { get; set; }
        public string? UserId { get; set; }
    }
}
