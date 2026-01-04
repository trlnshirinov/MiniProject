using MiniProjects.ViewModels.BestSelling;
using MiniProjects.ViewModels.Brand;

namespace MiniProjects.Services.Interfaces
{
    public interface IBestSellingService
    {
        Task<IEnumerable<BestSellingUIVM>> GetAllAsync();
    }
}
