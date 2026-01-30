using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebEcommerceRazor.Pages.Admin.Productos
{
    [Authorize(Roles = CNT.Admin)]
    public class CrearModel : PageModel
    {
        private readonly IUnitOfWork _dbProduct;
        readonly IWebHostEnvironment _webHostEnvironment;

        public CrearModel(IUnitOfWork dbProduct, IWebHostEnvironment webHostEnvironment)
        {
            _dbProduct = dbProduct;
            _webHostEnvironment = webHostEnvironment;
        }
        [BindProperty]
        public Product product { get; set; } = default!;

        [BindProperty]
        public IFormFile? uploadImage { get; set; }
        const int maxFileSize = 2 * 1024 * 1024; // 2 MB

        public IEnumerable<SelectListItem> categoriesListItem { get; set; }
        public void OnGet()
        {
            categoriesListItem = _dbProduct.Category.GetAll().Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });

            if (!categoriesListItem.Any()) { 
               ModelState.AddModelError(string.Empty, "You need to create a category before creating a product.");
            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if(!ModelState.IsValid)
            {
                return Page();
            }
            //image processing
            if (uploadImage != null)
            {
                var tempUploadImage = await SaveImageAsync(uploadImage);
                if (tempUploadImage == "Error" || tempUploadImage == "")
                {
                    return Page();
                }
                product.ImageUrl = tempUploadImage;
            }
                
            //save product
            product.CreatedDateTime = DateTime.Now;
            _dbProduct.Product.Add(product);
            _dbProduct.Save();
            return RedirectToPage("Index");
        }

        public async Task<string> SaveImageAsync(IFormFile uploadImage)
        {
            string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "assets/images/products");
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + uploadImage.FileName;
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }
            string filePath = Path.Combine(uploadFolder, uniqueFileName);
            if (uploadImage.Length > maxFileSize && uploadImage.Length <= 0)
            {
                ModelState.AddModelError(string.Empty, "The file size exceeds the " + maxFileSize + " MB limit.");
                return "Error";
            }

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            if (!allowedExtensions.Contains(Path.GetExtension(uploadImage.FileName).ToLower()))
            {
                ModelState.AddModelError(string.Empty, "Only image files (.jpg, .jpeg, .png, .gif) are allowed.");
                return "Error";
            }

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await uploadImage.CopyToAsync(fileStream);
            }
            return uniqueFileName;
        }
    }
}
