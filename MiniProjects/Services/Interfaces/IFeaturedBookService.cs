using MiniProjects.ViewModels.FeaturedBook;

namespace MiniProjects.Services.Interfaces
{
    public interface IFeaturedBookService
    {
        Task<IEnumerable<FeaturedBookUIVM>> GetAllAsync();
    }
}
