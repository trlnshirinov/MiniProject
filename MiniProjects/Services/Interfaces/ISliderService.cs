using MiniProjects.ViewModels.Slider;

namespace MiniProjects.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<SliderUIVM>> GetAllAsync();
        Task<IEnumerable<SliderVM>> GetAllAdminAsync();
    }
}
