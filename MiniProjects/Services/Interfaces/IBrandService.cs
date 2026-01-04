using MiniProjects.ViewModels.Brand;

namespace MiniProjects.Services.Interfaces
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandUIVM>> GetAllAsync();
    }
}
