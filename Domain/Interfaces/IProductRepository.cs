using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IProductRepository:IRepository<Product>
    {
        Task<Product?> GetProductwithItemsAsync(int id);
    }
}
