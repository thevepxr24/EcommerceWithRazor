using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebEcommerceRazor.Pages.Admin.Productos
{
    [Authorize(Roles = CNT.Admin)]
    public class EditarModel : PageModel
    {
        private readonly IUnitOfWork _unitOfWork;
        readonly IWebHostEnvironment _webHostEnvironment;
        public EditarModel(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }
        [BindProperty]
        public Product product { get; set; }
        [BindProperty]
        public IFormFile? uploadImage { get; set; }
        const int maxFileSize = 2 * 1024 * 1024; // 2 MB
        public IEnumerable<SelectListItem> categoriesListItem { get; set; }

        public IActionResult OnGetAsync(int id)
        {
            product = _unitOfWork.Product.GetFirstOrDefault(p => p.Id == id);
            if (product == null) { 
                return NotFound();
            }

            categoriesListItem = _unitOfWork.Category.GetAll().Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            });

            if (!categoriesListItem.Any())
            {
                ModelState.AddModelError(string.Empty, "You need to create a category before creating a product.");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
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
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "assets/images/products");
                    string oldImage = Path.Combine(uploadFolder,product.ImageUrl);
                    if (System.IO.File.Exists(oldImage))
                    {
                        System.IO.File.Delete(oldImage);
                    }
                }
                product.ImageUrl = tempUploadImage;
            }
            try
            {
                _unitOfWork.Product.Update(product);
                _unitOfWork.Save();
            }
            catch (Exception ex) {
                if (!ProductExist(product.Id)){
                    return NotFound();
                }
                throw ex;
            }
            return RedirectToPage("Index");
        }

        bool ProductExist(int id)
        {
            return _unitOfWork.Product.GetFirstOrDefault(p=>p.Id == id)!=null;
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
