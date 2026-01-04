using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;

namespace MiniProjects.ViewComponents
{
    public class BestSellingViewComponent : ViewComponent
    {
        private readonly IBestSellingService _bestSellingService;
        public BestSellingViewComponent(IBestSellingService bestSellingService)
        {
            _bestSellingService = bestSellingService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var bestSellers = await _bestSellingService.GetAllAsync();
            return View(bestSellers);
        }
    }
}
