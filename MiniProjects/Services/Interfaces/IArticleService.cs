using MiniProjects.Models;
using MiniProjects.ViewModels.Articles;

namespace MiniProjects.Services.Interfaces
{
    public interface IArticleService
    {
        Task<IEnumerable<ArticleUIVM>> GetAllAsync();
        Task<IEnumerable<ArticleVM>> GetAllAdminAsync();
    }
}
