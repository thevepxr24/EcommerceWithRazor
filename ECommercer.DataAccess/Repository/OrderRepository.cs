using ECommerce.Models;
using ECommercer.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommercer.DataAccess.Repository
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context):base(context) 
        {
            _context = context;
        }

        public void Update(Order order)
        {
            var objFromDb = _context.Orders.FirstOrDefault(o=> o.Id == order.Id);
            _context.Orders.Update(objFromDb);
            _context.SaveChanges();
        }
    }
}
