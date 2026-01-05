using Microsoft.EntityFrameworkCore;
using MiniProjects.Data;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels.Slider;

namespace MiniProjects.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SliderUIVM>> GetAllAsync()
        {
            var sliders = await _context.Sliders.Select(s => new SliderUIVM
                {
                    Image = s.Image,
                    Title = s.Title,
                    Description = s.Description,
                    Link = "#"
                })
                .ToListAsync();
            return sliders;
        }
        public async Task<IEnumerable<SliderVM>> GetAllAdminAsync()
        {
            IEnumerable<SliderVM> sliders = await _context.Sliders
               .Select(s => new SliderVM
               {
                   Title = s.Title,
                   Description = s.Description,
                   Image = s.Image
               }).ToListAsync();
            return sliders;

        }
    }
}
