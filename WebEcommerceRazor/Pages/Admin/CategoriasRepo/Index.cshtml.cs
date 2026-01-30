using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using ECommercer.DataAccess.Repository;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace WebEcommerceRazor.Pages.Admin.CategoriasRepo
{
    [Authorize(Roles = CNT.Admin)]
    public class IndexModel : PageModel
    {
        private readonly IUnitOfWork _dbCategory;

        public IndexModel(IUnitOfWork dbCategory)
        {
            _dbCategory = dbCategory;
        }

        public IEnumerable<Category> Categories { get; set; } = default!;
        public void OnGet()
        {
            Categories = _dbCategory.Category.GetAll();
        }

        
        public async Task<IActionResult> OnPostAsync([FromBody] int id)
        {

            var categoryToDelete = _dbCategory.Category.GetFirstOrDefault(c => c.Id == id);
            if (categoryToDelete == null)
            {
                return new JsonResult(new { success = false, message = "Error al eliminar la categoria" });
            }
            _dbCategory.Category.Remove(categoryToDelete);
            _dbCategory.Save();
            return new JsonResult(new { success = true, message = "Categoria eliminada con exito" });
        }
        
    }
}
