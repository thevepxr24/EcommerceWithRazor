using ECommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercer.DataAccess.Repository.IRepository
{
    public interface IShoppyCartRepository:IRepository<ShoppyCart>
    {
        public int IncrementAmount(ShoppyCart shoppyCart, int increment);
        public int DecrementAmount(ShoppyCart shoppyCart, int decrement);
    }
}
