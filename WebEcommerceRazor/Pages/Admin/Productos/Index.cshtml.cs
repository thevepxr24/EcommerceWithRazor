using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebEcommerceRazor.Pages.Admin.Productos
{
    [Authorize(Roles = CNT.Admin)]
    public class IndexModel : PageModel
    {
        private readonly IUnitOfWork _dbProduct;
        readonly IWebHostEnvironment _webHostEnvironment;
        public IndexModel(IUnitOfWork dbProduct, IWebHostEnvironment webHostEnvironment)
        {
            _dbProduct = dbProduct;
            _webHostEnvironment = webHostEnvironment;
        }
        public IEnumerable<Product> Products { get; set; } = default!;

        public void OnGet()
        {
            Products = _dbProduct.Product.GetAll(filter:null,"Category");
        }

        public async Task<IActionResult> OnPostDeleteAsync([FromBody] int id)
        {
            var productToDelete = _dbProduct.Product.GetFirstOrDefault(p => p.Id == id);
            if (productToDelete == null)
            {
                return new JsonResult(new { success = false, message = "Error al eliminar el producto" });
            }
            DeleteImageIfExists(productToDelete);
            _dbProduct.Product.Remove(productToDelete);
            _dbProduct.Save();
            return new JsonResult(new { success = true, message = "Producto eliminado con exito" });
        }

        void DeleteImageIfExists(Product product)
        {
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "assets/images/products");
                string oldImage = Path.Combine(uploadFolder, product.ImageUrl);
                if (System.IO.File.Exists(oldImage))
                {
                    System.IO.File.Delete(oldImage);
                }
            }
        }

    }
}
