using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repository
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public  async Task<Product?> GetProductwithItemsAsync(int id)
        {
            return await _context.Products
             .Include(x => x.Items)
             .AsNoTracking()
             .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
