using MiniProjects.ViewModels.Product;

namespace MiniProjects.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductUIVM>> GetAllAsync();
        Task<IEnumerable<ProductVM>> GetAllAdminAsync();
    }
}
