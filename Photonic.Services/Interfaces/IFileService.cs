using Microsoft.AspNetCore.Http;
using Photonic.Domain.Entities;
using Photonic.Services.DTOs;

namespace Photonic.Services.Interfaces
{
    public interface IFileService
    {
        bool CreatePhotoFile(PhotoBase photo);
        bool CreatePlacePhotoFile(CreatePlacePhotoFileDTO dto);
        Task<bool> CreateIFormFile(IFormFile file, string webRootPath);
    }
}
