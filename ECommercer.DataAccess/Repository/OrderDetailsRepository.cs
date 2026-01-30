using ECommerce.Models;
using ECommercer.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercer.DataAccess.Repository
{
    public class OrderDetailsRepository: Repository<OrderDetails>, IOrderDetailsRepository
    {
        readonly ApplicationDbContext _context;
        public OrderDetailsRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(OrderDetails orderDetails)
        {
            var objFromDb = _context.OrderDetails.FirstOrDefault(o => o.Id == orderDetails.Id);
            _context.OrderDetails.Update(objFromDb);
            //TODO 
            _context.SaveChanges();
        }
    }
}
