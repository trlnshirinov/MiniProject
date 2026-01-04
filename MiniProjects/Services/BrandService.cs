using Microsoft.EntityFrameworkCore;
using MiniProjects.Data;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels.Brand;

namespace MiniProjects.Services
{
    public class BrandService : IBrandService
    {
        private readonly AppDbContext _context;
        public BrandService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BrandUIVM>> GetAllAsync()
        {
            return await _context.Brands
        .Select(b => new BrandUIVM
        {
            Image = b.Image
        })
        .ToListAsync();
        }
    }
}
