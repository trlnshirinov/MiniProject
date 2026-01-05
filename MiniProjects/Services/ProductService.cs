using System;
using Microsoft.EntityFrameworkCore;
using MiniProjects.Data;
using MiniProjects.Services.Interfaces;
using MiniProjects.ViewModels.Product;

namespace MiniProjects.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ProductUIVM>> GetAllAsync()
        {
            var products = await _context.Products.Include(m => m.ProductImages).Select(p => new ProductUIVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Image = p.ProductImages!.FirstOrDefault(m => m.IsMain).Image,
                Author = p.Author,
                CategoryId = p.CategoryId
            }).ToListAsync();

            return products;

        }
        public async Task<IEnumerable<ProductVM>> GetAllAdminAsync()
        {
            IEnumerable<ProductVM> books = await _context.Products
               .Select(b => new ProductVM
               {
                   Id = b.Id,
                   BookName = b.Name,
                   Author = b.Author,
                   Price = b.Price,
                   Image = b.ProductImages!.FirstOrDefault(m => m.IsMain).Image,
               }).ToListAsync();
            return books;
        }
    }
}
