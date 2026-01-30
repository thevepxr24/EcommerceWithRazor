using ECommerce.Models;
using ECommercer.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercer.DataAccess.Repository
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public void Update(Product product)
        {
            var objFromDb = _context.Products.FirstOrDefault(p => p.Id == product.Id);
            if (objFromDb != null)
            {
                objFromDb.Name = product.Name;
                objFromDb.Description = product.Description;
                // only update the ImageUrl if a new image is provided
                if (!string.IsNullOrEmpty(product.ImageUrl)) { 
                    objFromDb.ImageUrl = product.ImageUrl;
                }
                objFromDb.Price = product.Price;
                objFromDb.StockQuantity = product.StockQuantity;
                objFromDb.CategoryId = product.CategoryId;
            }
        }
    }
}
