using Microsoft.EntityFrameworkCore;
using MiniProjects.Data;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels.FeaturedBook;

namespace MiniProjects.Services
{
    public class FeaturedBookService : IFeaturedBookService
    {
        private readonly AppDbContext _context;

        public FeaturedBookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FeaturedBookUIVM>> GetAllAsync()
        {
            return await _context.FeaturedBooks
                .Where(p => p.IsFeatured)
                .Select(p => new FeaturedBookUIVM
                {
                    Image = p.Image,
                    Title = p.Title,
                    Author = p.Author,
                    Price = p.Price
                })
                .ToListAsync();
        }
    }
}
