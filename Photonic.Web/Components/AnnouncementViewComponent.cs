using Microsoft.AspNetCore.Mvc;
using Photonic.Services.Interfaces;

namespace Photonic.Web.Components
{
    public class AnnouncementViewComponent : ViewComponent
    {
        private readonly IAnnouncementService _announcementService;

        public AnnouncementViewComponent(IAnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }
         public async Task<IViewComponentResult> InvokeAsync()
        {
            var s = await _announcementService.GetActive();
            return View(s);
        }
    }
}
