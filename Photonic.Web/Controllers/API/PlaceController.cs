using Microsoft.AspNetCore.Mvc;
using Photonic.Domain.Entities;
using Photonic.Services.Interfaces;

namespace Photonic.Web.Controllers.API
{
    public class PlaceController : ControllerBase
    {
        private readonly IPlaceService _placeService;

        public PlaceController(IPlaceService placeService)
        {
            _placeService = placeService;
        }

        [HttpGet]
        [Route("allPopular")]
        public async Task<IEnumerable<Place>> AllPopular() 
        { 
            return await _placeService.AllPopular();
        }

        [HttpGet]
        [Route("popularPlacesByRegion")]
        public async Task<IEnumerable<Place>> PopularPlacesByRegion(int regionId)
        {
            return await _placeService.GetPopularPlacesByRegion(regionId);
        }
    }
}
