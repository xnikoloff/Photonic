using Microsoft.AspNetCore.Http;
using Photonic.Domain.Common;
using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Photonic.Services.DTOs.Photo
{
    public class CreateGalleryPhotoDTO
    {
        public CreateGalleryPhotoDTO()
        {
            Categories = new HashSet<Category>();
            Gears = new HashSet<Gear>();
        }

        public GalleryPhoto? GalleryPhoto { get; set; }

        [Required(ErrorMessage = ModelConstraints.CategoriesRequiredErrorMessage)]
        public IEnumerable<Category> Categories { get; set; }

        [Required(ErrorMessage = ModelConstraints.TagsRequiredErrorMessage)]
        public string? Tags { get; set; }

        [Display(Name = ModelConstraints.PhotoFormFileDisplayName)]
        [Required(ErrorMessage = "Upload a file")]
        public IFormFile? FormFile { get; set; }

        public IEnumerable<Gear> Gears { get; set; }
    }
}
