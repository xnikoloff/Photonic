using Microsoft.AspNetCore.Mvc;
using Photonic.Domain.Enumerations;
using Photonic.Services.Interfaces;

namespace Photonic.Web.Controllers.API
{
    [Route("[controller]")]
    [ApiController]
    public class CalculationsController : ControllerBase
    {
        private readonly ICalculationsService _calculationsService;
        
        public CalculationsController(ICalculationsService calculationsService)
        {
            _calculationsService = calculationsService;
        }

        [HttpGet]
        [Route("photoshootPrice")]
        public decimal CalculatePhotoshootPrice(PhotoShootType photoShootType, decimal fuelPrice, int numberOfParticipants)
        {
            return _calculationsService.CalculatePhotoshootPrice(photoShootType, fuelPrice, numberOfParticipants);
        }

        [HttpGet]
        [Route("fuelPrice")]
        public decimal CalculateFuelPrice([FromQuery]int regionId)
        {
            return _calculationsService.CalculateFuelPrice(regionId);   
        }
    }
}
