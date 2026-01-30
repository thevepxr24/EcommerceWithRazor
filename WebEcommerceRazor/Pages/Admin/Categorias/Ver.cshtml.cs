using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebEcommerceRazor.Pages.Admin.Categorias
{
    [Authorize(Roles = CNT.Admin)]
    public class VerModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public VerModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category category { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
