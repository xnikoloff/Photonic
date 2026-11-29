using Photonic.Domain.Entities;

namespace Photonic.Services.DTOs.Testimonies
{
    public class CreateTestimonyDTO
    {
        public Testimony? Testimony { get; set; }

        public string? ReCaptchaToken { get; set; }
    }
}
