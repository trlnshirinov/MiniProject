using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MiniProjects.Services.Interfaces;

namespace MiniProjects.Areas.Admin.Controllers
{
        [Area("Admin")]
    public class FeaturedController : Controller
    {
        private readonly IFeaturedBookService _featuredBookService;
        public FeaturedController(IFeaturedBookService featuredBookService)
        {
            _featuredBookService = featuredBookService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var featuredBooks = await _featuredBookService.GetAllAdminAsync();

            return View(featuredBooks);
        }
    }
}
