using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels;
using MiniProjects.ViewModels.Slider;

namespace MiniProjects.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        private readonly ISliderService _sliderService;
        public SliderViewComponent(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }


        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sliders = await _sliderService.GetAllAsync();
            //IEnumerable<SliderUIVM> sliders = await _sliderService.GetAllAsync();

            SliderVMVC model = new SliderVMVC
            {
                Sliders = sliders
            };

            return View(model);
        }
    }
}
