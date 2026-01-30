using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebEcommerceRazor.Pages.Admin.Productos
{
    [Authorize(Roles = CNT.Admin)]
    public class VerModel : PageModel
    {
        readonly IUnitOfWork _unitOfWork;
        readonly IWebHostEnvironment _webHostEnvironment;

        public VerModel(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            this._unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        [BindProperty]
        public Product product { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            product = _unitOfWork.Product.GetFirstOrDefault(p => p.Id == id);
            product.Category = _unitOfWork.Category.GetFirstOrDefault(c => c.Id == product.CategoryId);
            if (product == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync([FromBody] int id)
        {
            var productToDelete = _unitOfWork.Product.GetFirstOrDefault(p => p.Id == id);
            if (productToDelete == null)
            {
                return new JsonResult(new { success = false, message = "Error al eliminar el producto" });
            }
            DeleteImageIfExists(productToDelete);
            _unitOfWork.Product.Remove(productToDelete);
            _unitOfWork.Save();
            return new JsonResult(new { success = true, url = Url.Page("Index")});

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
