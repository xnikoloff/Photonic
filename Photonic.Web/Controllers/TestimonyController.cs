using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Photonic.Domain.Entities;
using Photonic.Services.DTOs.Testimonies;
using Photonic.Services.Interfaces;

namespace Photonic.Web.Controllers
{
    [Route("otzivi")]
    public class TestimonyController : Controller
    {
        private readonly ITestimonyService _testimonyService;

        public TestimonyController(ITestimonyService testimonyService)
        {
            _testimonyService = testimonyService;
        }

        [HttpGet("")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTestimonyDTO dto)
        {
            if (string.IsNullOrEmpty(dto.ReCaptchaToken))
            {
                ModelState.AddModelError(string.Empty, $"Липсва проверка за робот");
                return View(dto);
            }

            if (!ModelState.IsValid) 
            {
                return View(dto);
            }

            await _testimonyService.Create(dto.Testimony ?? new Testimony());
            return RedirectToAction(nameof(SuccessfulTestimony));
        }

        [HttpGet("blagodarim-za-otziva")]
        public IActionResult SuccessfulTestimony()
        {
            return View("_SuccessfulTestimony");
        }
    }
}
