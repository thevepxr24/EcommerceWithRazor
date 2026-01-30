using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebEcommerceRazor.Pages.Admin.Categorias
{
    [Authorize(Roles = CNT.Admin)]
    public class EliminarModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EliminarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category category { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            category = await _context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
            if(category == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var categoryDelete = await _context.Categories.FirstOrDefaultAsync(c=>c.Id==category.Id);
            if (categoryDelete == null)
            {
                return NotFound();
            }
            _context.Remove(categoryDelete);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
