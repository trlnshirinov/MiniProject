using Microsoft.AspNetCore.Mvc;
using MiniProjects.Data;
using MiniProjects.Models;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels.Offer;

namespace MiniProjects.ViewComponents
{
    public class OfferViewComponent : ViewComponent
    {
        private readonly IOfferService _offerService;
        public OfferViewComponent(IOfferService offerService)
        {
            _offerService = offerService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<OfferUIVM> offers = await _offerService.GetAllAsync();


            return View(offers);
        }
    }
}
