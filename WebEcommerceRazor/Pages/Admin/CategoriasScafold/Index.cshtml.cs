using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebEcommerceRazor.Pages.Admin.CategoriasScafold
{
    [Authorize(Roles = CNT.Admin)]
    public class IndexModel : PageModel
    {
        private readonly ECommercer.DataAccess.ApplicationDbContext _context;

        public IndexModel(ECommercer.DataAccess.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Category = await _context.Categories.ToListAsync();
        }
    }
}
