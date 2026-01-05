using MiniProjects.ViewModels.FeaturedBook;

namespace MiniProjects.Services.Interfaces
{
    public interface IFeaturedBookService
    {
        Task<IEnumerable<FeaturedBookVM>> GetAllAdminAsync();
        Task<IEnumerable<FeaturedBookUIVM>> GetAllAsync();
    }
}
