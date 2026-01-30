using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebEcommerceRazor.Pages.Admin.CategoriasRepo
{
    [Authorize(Roles = CNT.Admin)]
    public class CrearModel : PageModel
    {
        private readonly IUnitOfWork _dbCategory;
        public CrearModel(IUnitOfWork dbCategory)
        {
            _dbCategory = dbCategory;
        }

        [BindProperty]
        public Category category { get; set; } = default!;

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if(CategoryExists(category.Name))
            {
                ModelState.AddModelError("category.Name", "La categoria ya existe");
                TempData["error"] = "La categoria ya existe";
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }
            category.CreatedDateTime = DateTime.Now;
            _dbCategory.Category.Add(category);
            _dbCategory.Save();

            TempData["success"] = "Categoria creada con exito";
            return RedirectToPage("Index");
        }

        public bool CategoryExists(string name)
        {
            return _dbCategory.Category.NameExists(name);
        }

    }
}
