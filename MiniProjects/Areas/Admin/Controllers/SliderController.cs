using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;

namespace MiniProjects.Areas.Admin.Controllers
{
        [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderservice;
        public SliderController(ISliderService sliderService)
        {
            _sliderservice = sliderService;
        }
        public async  Task<IActionResult> Index()
        {
            var sliders = await _sliderservice.GetAllAdminAsync();
            return View(sliders);
        }
    }
}
