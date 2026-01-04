using Microsoft.EntityFrameworkCore;
using MiniProjects.Models;

namespace MiniProjects.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<FeaturedBook> FeaturedBooks { get; set; }
        public DbSet<BestSelling> BestSellings { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
