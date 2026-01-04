using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MiniProjects.Services;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels;
using MiniProjects.ViewModels.Brand;

namespace MiniProjects.ViewComponents
{
    public class BrandViewComponent : ViewComponent
    {
        private readonly IBrandService _brandService;
        public BrandViewComponent(IBrandService brandService)
        {
            _brandService = brandService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {

            var brands = await _brandService.GetAllAsync();

            BrandVMVC model = new BrandVMVC
            {
                Brands = brands
            };

            return View(model);
        }
    }
}
