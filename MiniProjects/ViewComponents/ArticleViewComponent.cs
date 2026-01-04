using Microsoft.AspNetCore.Mvc;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels.Articles;

namespace MiniProjects.ViewComponents
{
    public class ArticleViewComponent  : ViewComponent
    {
        private readonly IArticleService _articleService;
        public ArticleViewComponent(IArticleService articleService)
        {
            _articleService = articleService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            IEnumerable<ArticleUIVM> articles = await _articleService.GetAllAsync();
            return View(articles);
        }
    }
}
