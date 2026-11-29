using Microsoft.AspNetCore.Identity;
using Photonic.Domain.Enumerations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Photonic.Domain.Entities
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime Date { get; set; }

        public string? Nonce { get; set; }

        public PhotoSize PhotoSize { get; set; }

        [ForeignKey(nameof(Photo))]
        public Guid? PhotoId { get; set; }

        public GalleryPhoto? Photo { get; set; }

        [ForeignKey(nameof(IdentityUser))]
        public string? IdentityUserId { get; set; }

        public IdentityUser? IdentityUser { get; set; }
    }
}
