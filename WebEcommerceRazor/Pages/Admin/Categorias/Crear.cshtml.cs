using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ECommercer.DataAccess;
using ECommerce.Models;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using ECommerce.Utility;

namespace WebEcommerceRazor.Pages.Admin.Categorias
{
    [Authorize(Roles = CNT.Admin)]
    public class CrearModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CrearModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category category { get; set; }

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
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["success"] = "Categoria creada con exito";
            return RedirectToPage("Index");
        }

        public bool CategoryExists(string name)
        {
            return _context.Categories.Any(c => c.Name == name);
        }

    }
}
