using MiniProjects.Models;
using MiniProjects.ViewModels.Category;

namespace MiniProjects.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllAsync();
        Task<IEnumerable<CategoryVM>> GetAllAdminAsync();
    }
}
