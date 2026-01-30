using ECommerce.Models;
using ECommercer.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercer.DataAccess.Repository
{
    public class ShoppyCartRepository: Repository<ShoppyCart>, IShoppyCartRepository
    {
        private readonly ApplicationDbContext _context;
        public ShoppyCartRepository(ApplicationDbContext context):base(context)
        {
            _context = context;
        }

        public int DecrementAmount(ShoppyCart shoppyCart, int decrement)
        {
            shoppyCart.Amount -= decrement;
            _context.SaveChanges();
            return shoppyCart.Amount;
        }

        public int IncrementAmount(ShoppyCart shoppyCart, int increment)
        {
            shoppyCart.Amount += increment;
            _context.SaveChanges();
            return shoppyCart.Amount;
        }
    }
}
