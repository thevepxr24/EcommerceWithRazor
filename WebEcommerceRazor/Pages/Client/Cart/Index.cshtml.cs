using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess.Repository;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebEcommerceRazor.Pages.Client.Cart
{
    [Authorize(Roles = CNT.Admin + "," + CNT.Client)]
    public class IndexModel : PageModel
    {
        readonly IUnitOfWork _unitOfWork;
        [BindProperty]
        public IEnumerable<ShoppyCart> ListaCarritoCompra { get; set; }
        public IndexModel(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            TotalAmount = 0;
        }

        public decimal TotalAmount { get; set; }

        public IActionResult OnGet()
        {
            ClaimsIdentity claimsIdentity = (ClaimsIdentity)User.Identity;
            Claim claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null) { 
                return NotFound();
            }
            ListaCarritoCompra = _unitOfWork.ShoppyCart.GetAll(
                filter:u=>u.ApplicationUserId==claim.Value,
                "Product, Product.Category");
            foreach (ShoppyCart item in ListaCarritoCompra) { 
                TotalAmount += item.Amount * item.Product.Price;
            }

            //Session handle
            HttpContext.Session.SetInt32(
                    CNT.ShoppyCartSession,
                    _unitOfWork.ShoppyCart.GetAll(sc => sc.ApplicationUserId == claim.Value).ToList().Count()
                );
            return Page();
        }

        public IActionResult OnPostAdd(int shoppyCartId)
        {
            var updateItem = _unitOfWork.ShoppyCart.GetFirstOrDefault(sc=>sc.Id == shoppyCartId,"Product");
            if (updateItem == null) {
                return NotFound();
            }
            if(updateItem.Product.StockQuantity == 0)
            {
                TempData["Error"] = "Ya no tenemos existencia de tu producto";
                return RedirectToPage("/Client/Cart/Index");
            }
            _unitOfWork.ShoppyCart.IncrementAmount(updateItem, 1);
            updateItem.Product.StockQuantity--;
            _unitOfWork.Product.Update(updateItem.Product);
            _unitOfWork.Save();
            TempData["Success"] = $"Se actualizo el carrito +{updateItem.Amount} de {updateItem.Product.Name}";
            //Session handle
            HttpContext.Session.SetInt32(
                    CNT.ShoppyCartSession,
                    _unitOfWork.ShoppyCart.GetAll(sc => sc.ApplicationUserId == updateItem.ApplicationUserId).ToList().Count()
                );
            return RedirectToPage("/Client/Cart/Index");
        }

        public IActionResult OnPostRest(int shoppyCartId)
        {
            var updateItem = _unitOfWork.ShoppyCart.GetFirstOrDefault(sc => sc.Id == shoppyCartId, "Product");
            if (updateItem == null)
            {
                return NotFound();
            }
            if (updateItem.Amount <= 1) { 
                TempData["Error"] = $"La cantidad de {updateItem.Product.Name} es menor que 1, Si ya no lo quiere pulse el botón de eliminar";
                return RedirectToPage("/Client/Cart/Index");
            }
            _unitOfWork.ShoppyCart.DecrementAmount(updateItem, 1);
            updateItem.Product.StockQuantity++;
            _unitOfWork.Product.Update(updateItem.Product);
            _unitOfWork.Save();
            TempData["Success"] = $"Se actualizo el carrito +{updateItem.Amount} de {updateItem.Product.Name}";
            //Session handle
            HttpContext.Session.SetInt32(
                    CNT.ShoppyCartSession,
                    _unitOfWork.ShoppyCart.GetAll(sc => sc.ApplicationUserId == updateItem.ApplicationUserId).ToList().Count()
                );
            return RedirectToPage("/Client/Cart/Index");
        }

        public IActionResult OnPostDelete(int shoppyCartId) { 
            var deleteItem = _unitOfWork.ShoppyCart.GetFirstOrDefault(sc => sc.Id == shoppyCartId, "Product");
            if (deleteItem == null) {
                return NotFound();
            }
            var ProductResetStock = deleteItem.Product;
            ProductResetStock.StockQuantity += deleteItem.Amount;
            _unitOfWork.ShoppyCart.Remove(deleteItem);
            _unitOfWork.Product.Update(ProductResetStock);
            _unitOfWork.Save();
            TempData["Success"] = $"El producto {deleteItem.Product.Name} fue eliminado del carrito";
            //Session handle
            HttpContext.Session.SetInt32(
                    CNT.ShoppyCartSession,
                    _unitOfWork.ShoppyCart.GetAll(sc => sc.ApplicationUserId == deleteItem.ApplicationUserId).ToList().Count()
                );
            //return RedirectToPage("/Client/Cart/Index");
            return new JsonResult(new { success = true, message = "Producto eliminado correctamente" });
        }
    }
}
