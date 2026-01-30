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
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Category> Categories { get; set; } = default!;
        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.OrderBy(c=>c.DisplayOrder).ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync([FromBody] int id)
        {

            var categoryDelete = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (categoryDelete == null)
            {
                return NotFound();
            }
            _context.Remove(categoryDelete);
            await _context.SaveChangesAsync();
            return new JsonResult(new { success = true, message = "Categoria eliminada con exito" });
        }
    }
}
