using Microsoft.AspNetCore.Identity;
using Photonic.Domain.Common;
using Photonic.Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Photonic.Services.DTOs.Common
{
    public class CreateDTO
    {
        [Display(Name = "Имейл")]
        [MaxLength(ModelConstraints.PersonEmailMaxLength)]
        public string? PersonEmail { get; set; }

        [Display(Name = "Тип на фотосесията")]
        [Required(ErrorMessage = "Тип на фотосесията е задължително поле")]
        public PhotoShootType PhotoShootType { get; set; }

        public string? IdentityUserId { get; set; }

        public IdentityUser? IdentityUser { get; set; }

        public string? Password { get; set; }
        
        public decimal Price { get; set; }

    }
}
