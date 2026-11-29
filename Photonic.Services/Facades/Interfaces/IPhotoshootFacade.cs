using Photonic.Domain.Entities;
using Photonic.Domain.Enumerations;
using Photonic.Services.Common.HelperClasses;
using Photonic.Services.DTOs.PhotoShoot;

namespace Photonic.Services.Facades.Interfaces
{
    public interface IPhotoshootFacade
    {
        Task<bool> ReservePhotoshoot(CreateRegularPhotoShootDTO dto);
        Task<bool> ReserveSmallProductPhotoshoot(CreateSmallProductPhotoshootDTO dto);
        Task<bool> UpdatePhotoshoot(UpdatePhotoShootDTO dto);
        Task<UpdatePhotoShootDTO> GetDataForUpdate(Guid id  );
        Task<Dictionary<DateOnly, IEnumerable<TimeSlot>>> GetPhotoShootsCalendar();
        Task<IEnumerable<SetReservedDateDTO>> GetCalendarWithStatus();
        Task<bool> ChangeStatus(Guid id, PhotoshootStatus status);
        Task<IEnumerable<WorkingTime>> GetWorkingTime();
    }
}
