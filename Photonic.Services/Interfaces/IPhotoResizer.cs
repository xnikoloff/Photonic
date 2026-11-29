using Photonic.Domain;
using Photonic.Domain.Enumerations;

namespace Photonic.Services.Interfaces
{
    public interface IPhotoResizer
    {
        byte[] Resize(byte[] fileData, PhotoSize photoSize);   
    } 
}
