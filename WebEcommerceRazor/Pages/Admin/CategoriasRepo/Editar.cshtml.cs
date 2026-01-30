using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;

namespace WebEcommerceRazor.Pages.Admin.CategoriasRepo
{
    [Authorize(Roles = CNT.Admin)]
    public class EditarModel : PageModel
    {
        private readonly IUnitOfWork _dbCategory;
        public EditarModel(IUnitOfWork dbCategory)
        {
            _dbCategory = dbCategory;
        }

        [BindProperty]
        public Category category { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            category = _dbCategory.Category.GetFirstOrDefault(c => c.Id == id);
            if (category == null)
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
            try
            {
                _dbCategory.Category.Update(category);
                _dbCategory.Save();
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
            return _dbCategory.Category.GetFirstOrDefault(c => c.Id == id) != null;
        }
    }
}
