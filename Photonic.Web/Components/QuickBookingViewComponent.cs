using Microsoft.AspNetCore.Mvc;
using Photonic.Services.DTOs.PhotoShoot;

namespace Photonic.Web.Components
{
    public class QuickBookingViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(new CreateRegularPhotoShootDTO());
        }
    }
}
