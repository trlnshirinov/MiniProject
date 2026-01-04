using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;

namespace MiniProjects.ViewComponents
{


    public class FeaturedBookViewComponent : ViewComponent
    {
        private readonly IFeaturedBookService _featuredBookService;

        public FeaturedBookViewComponent(IFeaturedBookService featuredBookService)
        {
            _featuredBookService = featuredBookService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var books = await _featuredBookService.GetAllAsync();
            return View(books);
        }
    }

}
