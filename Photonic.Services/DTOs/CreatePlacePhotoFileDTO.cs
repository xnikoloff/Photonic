using Microsoft.AspNetCore.Http;
using Photonic.Domain.Entities;

namespace Photonic.Services.DTOs
{
    public class CreatePlacePhotoFileDTO
    {
        public Guid PlaceId { get; set; }

        public PhotoBase? PhotoBase { get; set; }

        public byte[]? FileData { get; set; }

    }
}
