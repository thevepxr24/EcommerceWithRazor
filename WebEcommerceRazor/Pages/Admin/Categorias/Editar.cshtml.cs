using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;

namespace WebEcommerceRazor.Pages.Admin.Categorias
{
    [Authorize(Roles = CNT.Admin)]
    public class EditarModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category category { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            category = await _context.Categories.FindAsync(id);
            if(category == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync() {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.Categories.Attach(category).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch(DBConcurrencyException)
            {
                if (!CategoryExist(category.Id))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToPage("Index");
        }

        public bool CategoryExist(int id)
        {
            return _context.Categories.Find(id) != null;
        }
    }
}
