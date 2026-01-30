using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebEcommerceRazor.Pages.Admin.CategoriasRepo
{
    [Authorize(Roles = CNT.Admin)]
    public class VerModel : PageModel
    {
        private readonly IUnitOfWork _dbCategory;

        public VerModel(IUnitOfWork dbCategory)
        {
            _dbCategory = dbCategory;
        }

        [BindProperty]
        public Category category { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            category = _dbCategory.Category.GetFirstOrDefault(c=>c.Id==id);
            if (category == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync([FromBody] int id)
        {
            //http://localhost:5203/Admin/CategoriasRepo/Ver?id=1
            //fix redirect to Admin/CategoriasRepo
            Eliminar eliminar = new Eliminar(_dbCategory);
            var jsonResult = await eliminar.OnPostAsync(id);
            return new JsonResult(new { success = true, url = Url.Page("Index") });
        }
    }
}
