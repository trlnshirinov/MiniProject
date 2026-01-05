using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;

namespace MiniProjects.Areas.Admin.Controllers
{
        [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAdminAsync();
            return View(products);
        }
    }
}
