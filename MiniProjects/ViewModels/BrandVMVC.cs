using MiniProjects.ViewModels.Brand;

namespace MiniProjects.ViewModels
{
    public class BrandVMVC
    {
        public IEnumerable<BrandUIVM> Brands { get; set; } = new List<BrandUIVM>();
    }
}
