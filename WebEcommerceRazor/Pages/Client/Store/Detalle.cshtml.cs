using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebEcommerceRazor.Pages.Client.Store
{
    [Authorize]
    public class DetalleModel : PageModel
    {
        readonly IUnitOfWork _unitOfWork;

        public DetalleModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        /*[BindProperty]
        public Product product { get; set; } = default!;
        [BindProperty]
        public int quantity { get; set; } = 1;

        public Category category { get; set; } = default!;*/

        [BindProperty]
        public ShoppyCart ShoppyCart { get; set; }

        public IActionResult OnGet(int id)
        {
            ClaimsIdentity claimsIdentity = (ClaimsIdentity)User.Identity;
            Claim claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            ShoppyCart = new ShoppyCart() {
                Product = _unitOfWork.Product.GetFirstOrDefault(p => p.Id == id, "Category"),
                ProductId = id,
                ApplicationUserId = claim.Value
            };
            if (ShoppyCart.Product == null)
            {
                return NotFound();
            }
            if (ShoppyCart.ApplicationUserId == null)
            {
                return NotFound();
            }
            return Page();
        }

        /*
        public async Task<IActionResult> OnPostAgregarAlCarritoAsync(int id)
        {
            if (id == 0) return NotFound();
            
            ShoppyCart.Product = _unitOfWork.Product.GetFirstOrDefault(p => p.Id == id, "Category");

            if (ShoppyCart.Product == null) return NotFound();

            if (ShoppyCart.Amount < 1 || ShoppyCart.Amount > ShoppyCart.Product.StockQuantity)
            {
                ModelState.AddModelError("quantity", $"Debe ingresar un valor entre 1 y {ShoppyCart.Product.StockQuantity}.");
                return Page();
            }
            TempData["Success"] = $"{ShoppyCart.Amount} unidad(es) de {ShoppyCart.Product.Name} agregadas al carrito.";
            return RedirectToPage("/Client/Index");
        }*/

        public IActionResult OnPost()
        {
            if (ModelState.IsValid) {
               
                if(this.ShoppyCart.Amount < 1)
                {
                    TempData["Error"] = new Exception("La cantidad debe ser mayor a Zero");
                    return Page();
                }

                ShoppyCart shoppyCartFromDb = _unitOfWork.ShoppyCart.GetFirstOrDefault(
                    filter: sc=> sc.ProductId == ShoppyCart.ProductId &&
                    sc.ApplicationUserId == ShoppyCart.ApplicationUserId);

                Product productStock = _unitOfWork.Product.GetFirstOrDefault(p => p.Id == ShoppyCart.ProductId);

                if (productStock.StockQuantity < 1) {
                    TempData["Error"] = $"Lo sentimos no tenemos tu articulo :(";
                    return RedirectToAction("Detalle", new { id = ShoppyCart.ProductId });
                }

                if (productStock.StockQuantity < ShoppyCart.Amount) {
                    TempData["Error"] = $"Debe ingresar un valor entre 1 y {productStock.StockQuantity}";
                    return RedirectToAction("Detalle",  new { id = ShoppyCart.ProductId});
                }

                if (shoppyCartFromDb == null)
                {
                    _unitOfWork.ShoppyCart.Add(this.ShoppyCart);
                    productStock.StockQuantity -= ShoppyCart.Amount;
                    _unitOfWork.Product.Update(productStock);
                    _unitOfWork.Save();
                    TempData["Success"] = $"Se añadieron {this.ShoppyCart.Amount} de {productStock.Name}";
                   
                }
                else
                {
                    _unitOfWork.ShoppyCart.IncrementAmount(shoppyCartFromDb, this.ShoppyCart.Amount);
                    productStock.StockQuantity -= ShoppyCart.Amount;
                    _unitOfWork.Product.Update(productStock);
                    _unitOfWork.Save();
                    TempData["Success"] = $"Se actualizo el carrito de +{shoppyCartFromDb.Amount} de {productStock.Name}";
                }
                //Session handle
                HttpContext.Session.SetInt32(
                        CNT.ShoppyCartSession,
                        _unitOfWork.ShoppyCart.GetAll(sc => sc.ApplicationUserId == ShoppyCart.ApplicationUserId).ToList().Count()
                    );
                return RedirectToPage("/Index");
            }
            return Page();

        }
    }
}
