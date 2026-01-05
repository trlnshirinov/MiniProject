using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;

namespace MiniProjects.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ArticleController : Controller
    {
        private readonly IArticleService _articleService;
        public ArticleController(IArticleService articleService)
        {
            _articleService = articleService;

        }

        public async Task<IActionResult> Index()
        {
            var articles = await _articleService.GetAllAdminAsync();
            return View(articles);
        }
    }
}
