using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;

namespace MiniProjects.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OfferController : Controller
    {
        private readonly IOfferService _offerService;
        public OfferController(IOfferService offerService)
        {
            offerService = _offerService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var offers = await _offerService.GetAllAdminAsync();

            return View(offers);
        }
    }
}
