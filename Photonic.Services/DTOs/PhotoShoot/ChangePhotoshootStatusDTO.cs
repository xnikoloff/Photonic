using Photonic.Domain.Enumerations;

namespace Photonic.Services.DTOs.PhotoShoot
{
    public class ChangePhotoshootStatusDTO
    {
        public Guid Id { get; set; }
        public string? PersonEmail { get; set; }
    }
}
