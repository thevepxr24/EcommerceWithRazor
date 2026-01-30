using ECommerce.Models;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace WebEcommerceRazor.Pages.Admin.CategoriasRepo
{
    public class Eliminar
    {
        private readonly IUnitOfWork _dbCategory;

        public Eliminar(IUnitOfWork dbCategory)
        {
            _dbCategory = dbCategory;
        }

        public async Task<IActionResult> OnPostAsync(int id)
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
