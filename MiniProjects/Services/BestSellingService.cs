using Microsoft.EntityFrameworkCore;
using MiniProjects.Data;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels.BestSelling;

namespace MiniProjects.Services
{
    public class BestSellingService : IBestSellingService
    {
        private readonly AppDbContext _context;
        public BestSellingService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<BestSellingUIVM>> GetAllAsync()
        {
            return await _context.BestSellings.Select(bs => new BestSellingUIVM
            {
                Image = bs.Image,
                Title = bs.Title,
                Description = bs.Description,
                Author = bs.Author,
                Price = bs.Price
            }).ToListAsync();
            }
    }
}