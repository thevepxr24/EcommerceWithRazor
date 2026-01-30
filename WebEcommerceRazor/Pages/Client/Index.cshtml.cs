using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebEcommerceRazor.Pages.Client
{
    public class IndexModel : PageModel
    {
        private readonly IUnitOfWork _dbProduct;

        public IndexModel(IUnitOfWork unitOfWork)
        {
            _dbProduct = unitOfWork;
        }
        public IEnumerable<Product> Products { get; set; } = default!;

        public void OnGet()
        {
            Products = _dbProduct.Product.GetAll(filter: null, "Category");
        }
    }
}
