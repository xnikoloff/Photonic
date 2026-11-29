using Microsoft.AspNetCore.Identity;
using Photonic.Domain.Common;
using Photonic.Domain.Enumerations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Photonic.Domain.Entities
{
    public class GiftCard
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(ModelConstraints.PersonNameMaxLength)]
        public string? Receiver { get; set; }

        [Required]
        public PhotoShootType PhotoShootType { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? GiftCardNumber { get; set; }

        public GiftCardStatus Status { get; set; }

        public decimal Price { get; set; }

        public DateTime UpdatedOn { get; set; }

        [ForeignKey(nameof(UpdatedBy))]
        public string? UpdatedById { get; set; }

        public IdentityUser? UpdatedBy { get; set; }

        [ForeignKey(nameof(IdentityUser))]
        public string? IdentityUserId { get; set; }

        public IdentityUser? IdentityUser { get; set; }
    }
}
