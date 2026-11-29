using Photonic.Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace Photonic.Domain.Entities
{
    public class WorkingTime
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Начало")]
        public int Start { get; set; }

        [Required]
        [Display(Name = "Край")]
        public int End { get; set; }

        [Required]
        [Display(Name = "Тип")]
        public WorkingTimeType WorkingTimeType { get; set; }
    }
}
