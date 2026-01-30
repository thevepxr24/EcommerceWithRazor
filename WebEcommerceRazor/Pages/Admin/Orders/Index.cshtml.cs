using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebEcommerceRazor.Pages.Admin.Orders
{
    [Authorize(Roles = CNT.Admin)]
    public class IndexModel : PageModel
    {
        readonly IUnitOfWork _unitOfWork;
        public IEnumerable<Order> Orders { get; set; }
        public IndexModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void OnGet()
        {
            Orders = _unitOfWork.Order.GetAll(includeProperties: "ApplicationUser");
        }
    }
}
