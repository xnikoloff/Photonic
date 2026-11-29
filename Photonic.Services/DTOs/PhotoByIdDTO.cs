using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Photonic.Services.DTOs
{
    public class PhotoByIdDTO
    {
        public GalleryPhoto? Photo { get; set; }
        [Display(Name = "Size")]
        public PhotoSize PhotoSize { get; set; }
    }
}
